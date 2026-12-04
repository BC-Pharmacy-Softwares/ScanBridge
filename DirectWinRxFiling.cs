using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;

namespace ScanBridge;

internal sealed record FilingIntent(string Root, string Server, string Database, string Month);
internal sealed record FilingLink(string Key, string? Type = null, long Rx = 0, string Location = "");
internal sealed record FilingDocument(int[] Pages, string RelativePath, FilingLink[] Links);

internal static class DirectWinRxFiling
{
    public static FilingDocument[] Plan(Batch batch, Review review, FilingIntent intent)
    {
        if (!DateTime.TryParseExact(intent.Month, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new InvalidOperationException("The filing month is invalid.");
        if (review.Documents.Length == 0)
            throw new InvalidOperationException("This batch has no documents to file.");

        return review.Documents.Select((document, index) =>
        {
            var links = new List<FilingLink>();
            foreach (var patient in document.PatientLinks)
            {
                if (patient.Type != "RCPT")
                    throw new InvalidOperationException("Direct patient filing supports RCPT. Use manual filing for other document types.");
                links.Add(new FilingLink(patient.Phn, patient.Type));
            }

            var rxDestinations = document.IsPatientDocumentOnly ? "" : document.Destinations;
            foreach (var line in rxDestinations.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = line.Split(',', StringSplitOptions.TrimEntries);
                if (parts.Length != 2 || parts[0].Length != 1 || !char.IsAsciiLetter(parts[0][0]) ||
                    parts[1].Length is < 1 or > 15 || !parts[1].All(char.IsAsciiDigit) ||
                    !long.TryParse(parts[1], out var rx) || rx <= 0)
                    throw new InvalidOperationException("Use a single location letter and digits only for each Reviewed Rx link.");

                var location = parts[0].ToUpperInvariant();
                var exactLabel = document.OtherLabels.FirstOrDefault(label =>
                    label.Length > 2 && label[0] == 'R' && label.EndsWith(location, StringComparison.Ordinal) &&
                    label[1..^1].All(char.IsAsciiDigit) && long.TryParse(label[1..^1], out var value) && value == rx);
                links.Add(new FilingLink(exactLabel ?? $"R{parts[1]}{location}", null, rx, location));
            }
            if (links.Count == 0)
                throw new InvalidOperationException("Every document needs a reviewed prescription or RCPT patient link.");
            if (links.Where(link => link.Type is not null).Select(link => link.Key).Distinct().Skip(1).Any())
                throw new InvalidOperationException("Only one patient PHN may be assigned to a document.");
            if (document.Pages.Length == 0 || document.Pages.Any(page => page < 1 || page > review.Pages.Length) ||
                document.Pages.Distinct().Count() != document.Pages.Length)
                throw new InvalidOperationException("The reviewed page group is invalid.");

            var fingerprint = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(
                $"{batch.Hash}:{string.Join(",", document.Pages)}:{string.Join(",", links.Select(link => $"{link.Type}:{link.Key}").Order(StringComparer.Ordinal))}")));
            var filename = $"ScanBridge_{fingerprint[..24]}_P{index + 1:D3}.pdf";
            return new FilingDocument(document.Pages, Path.Combine("BatchScan", intent.Month, filename), links.Distinct().ToArray());
        }).ToArray();
    }

    public static async Task PreflightAsync(WinRxSqlSettings profile, FilingDocument[] documents, CancellationToken cancellation)
    {
        using var db = new SqlConnection(profile.BuildConnection().ConnectionString);
        await db.OpenAsync(cancellation);
        await ValidateTargets(db, null, documents, cancellation);
    }

    public static async Task FileAsync(QueueStore store, Batch batch, FilingIntent intent, FilingDocument[] documents,
        WinRxSqlSettings profile, CancellationToken cancellation)
    {
        using var db = new SqlConnection(profile.BuildConnection().ConnectionString);
        await db.OpenAsync(cancellation);
        using var transaction = db.BeginTransaction(IsolationLevel.Serializable);
        await ValidateTargets(db, transaction, documents, cancellation);

        foreach (var document in documents)
            foreach (var link in document.Links)
                await Register(db, transaction, document.RelativePath, link, cancellation);

        // SQL writes remain invisible until every referenced PDF is present.
        foreach (var document in documents)
        {
            cancellation.ThrowIfCancellationRequested();
            StorePdf(store, batch.Hash, intent.Root, document);
        }

        await transaction.CommitAsync(cancellation);
        foreach (var document in documents)
        {
            foreach (var link in document.Links)
            {
                if (await ReadLinkCount(db, null, document.RelativePath, link, cancellation) != 1)
                    throw new InvalidOperationException("WinRx read-back did not return one attachment for every reviewed destination.");
            }
            VerifyPdf(store.PrepareFilingPdf(batch.Hash, document), Path.Combine(intent.Root, document.RelativePath));
        }
    }

    internal static void StorePdf(QueueStore store, string hash, string root, FilingDocument document)
    {
        var prepared = store.PrepareFilingPdf(hash, document);
        var destination = Path.Combine(root, document.RelativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        if (!File.Exists(destination))
        {
            var temporary = destination + "." + Guid.NewGuid().ToString("N") + ".partial";
            try
            {
                using (var source = File.OpenRead(prepared))
                using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    source.CopyTo(output);
                    output.Flush(flushToDisk: true);
                }
                File.Move(temporary, destination);
            }
            finally { File.Delete(temporary); }
        }

        VerifyPdf(prepared, destination);
    }

    private static void VerifyPdf(string prepared, string destination)
    {
        using var expected = File.OpenRead(prepared);
        using var actual = File.OpenRead(destination);
        if (!SHA256.HashData(expected).AsSpan().SequenceEqual(SHA256.HashData(actual)))
            throw new IOException("A different file already exists at the intended WinRx path.");
    }

    private static async Task ValidateTargets(SqlConnection db, SqlTransaction? transaction, FilingDocument[] documents,
        CancellationToken cancellation)
    {
        var links = documents.SelectMany(document => document.Links).Distinct().ToArray();
        var hasRxBranch = links.Any(link => link.Type is null) &&
            await Scalar(db, transaction, "SELECT CASE WHEN COL_LENGTH('dbo.RX','RXBR') IS NULL THEN 0 ELSE 1 END", cancellation) == 1;
        foreach (var link in links)
            await ValidateTarget(db, transaction, link, hasRxBranch, cancellation);
    }

    private static async Task ValidateTarget(SqlConnection db, SqlTransaction? transaction, FilingLink link,
        bool hasRxBranch, CancellationToken cancellation)
    {
        if (link.Type is not null)
        {
            if (await Scalar(db, transaction, "SELECT COUNT_BIG(*) FROM dbo.PATIENT WHERE PANUM = @key",
                cancellation, Text("@key", link.Key)) != 1)
                throw new InvalidOperationException("WinRx did not return exactly one patient for an RCPT link.");
            return;
        }

        if (hasRxBranch && await Scalar(db, transaction,
            "SELECT COUNT_BIG(*) FROM dbo.RX WHERE RXNUM = @rx AND RXBR = @location",
            cancellation, new SqlParameter("@rx", SqlDbType.Float) { Value = (double)link.Rx },
            Text("@location", link.Location)) == 1)
            return;
        var unique = await Scalar(db, transaction, "SELECT COUNT_BIG(*) FROM dbo.RX WHERE RXNUM = @rx",
            cancellation, new SqlParameter("@rx", SqlDbType.Float) { Value = (double)link.Rx }) == 1 &&
            await Scalar(db, transaction, "SELECT COUNT_BIG(*) FROM dbo.SCANS WHERE SCBAR = @key AND SCTYPE = 'PRESCRIPTION'",
                cancellation, Text("@key", link.Key)) > 0;
        if (!unique)
            throw new InvalidOperationException($"WinRx could not verify Rx {link.Rx} at location {link.Location}.");
    }

    private static async Task Register(SqlConnection db, SqlTransaction transaction, string path, FilingLink link,
        CancellationToken cancellation)
    {
        var existing = await ReadLinkCount(db, transaction, path, link, cancellation);
        if (existing > 1)
            throw new InvalidOperationException("WinRx already has multiple matching attachment records. Check the document before continuing.");
        if (existing == 1)
            return;

        var query = link.Type is null ? """
            INSERT INTO dbo.SCANS (SCBAR, SCFILE, SCDATE, SCBATCHNUM, SCTYPE, SCSOURCE, SCSOURCEFILE, SCFLAG, SCORDER)
            SELECT @key, @path, GETDATE(), 0, 'PRESCRIPTION', 'ScanBridge', @source, NULL, ISNULL(MAX(SCORDER), -1) + 1
            FROM dbo.SCANS WITH (UPDLOCK, HOLDLOCK)
            WHERE SCBAR = @key AND SCTYPE = 'PRESCRIPTION'
            """ : """
            INSERT INTO dbo.DOCUMENTS (DTNUM, DTNAME, DTTYPE, DTDATE, DTSOURCE, DTSOURCEFILE, DTFLAG, DTNOTE)
            VALUES (@key, @path, @type, GETDATE(), 'ScanBridge', @source, '', '')
            """;
        using var command = new SqlCommand(query, db, transaction) { CommandTimeout = 12 };
        command.Parameters.AddRange([Text("@key", link.Key), Text("@path", path), Text("@type", link.Type ?? ""),
            Text("@source", Path.GetFileName(path))]);
        await command.ExecuteNonQueryAsync(cancellation);
    }

    private static Task<long> ReadLinkCount(SqlConnection db, SqlTransaction? transaction, string path, FilingLink link,
        CancellationToken cancellation)
    {
        var query = link.Type is null
            ? "SELECT COUNT_BIG(*) FROM dbo.SCANS WHERE SCBAR = @key AND SCFILE = @path AND SCTYPE = 'PRESCRIPTION'"
            : "SELECT COUNT_BIG(*) FROM dbo.DOCUMENTS WHERE DTNUM = @key AND DTNAME = @path AND DTTYPE = @type";
        return Scalar(db, transaction, query, cancellation, Text("@key", link.Key), Text("@path", path), Text("@type", link.Type ?? ""));
    }

    private static SqlParameter Text(string name, string value) => new(name, SqlDbType.VarChar, 255) { Value = value };

    private static async Task<long> Scalar(SqlConnection db, SqlTransaction? transaction, string query,
        CancellationToken cancellation, params SqlParameter[] parameters)
    {
        using var command = new SqlCommand(query, db, transaction) { CommandTimeout = 12 };
        command.Parameters.AddRange(parameters);
        return Convert.ToInt64(await command.ExecuteScalarAsync(cancellation), CultureInfo.InvariantCulture);
    }
}

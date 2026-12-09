using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Data.Sqlite;
using Microsoft.Win32.SafeHandles;

namespace ScanBridge;

internal enum Layout { Simplex, Duplex, FirstAndLast, Manual }

internal sealed record Page(int Number, string[] Barcodes, string? Exclusion = null);
internal sealed record PrescriptionLabel(string Location, string Number, long Rx)
{
    public static PrescriptionLabel? Parse(string label)
    {
        if (label.Length is < 3 or > 17 || label[0] != 'R' || !char.IsAsciiLetterUpper(label[^1]))
            return null;
        var number = label[1..^1];
        return number.All(char.IsAsciiDigit) && long.TryParse(number, out var rx) && rx > 0
            ? new PrescriptionLabel(label[^1].ToString(), number, rx)
            : null;
    }

    public string Destination => $"{Location}, {Number}";
}

internal sealed record PatientDocumentLink(string Type, string Phn)
{
    public static PatientDocumentLink? Parse(string label)
    {
        var payload = Document.LabelPayload(label);
        if (payload.Length != 14 || !payload[..4].All(char.IsAsciiLetterUpper) ||
            !payload[4..].All(char.IsAsciiDigit))
            return null;
        return new PatientDocumentLink(payload[..4], payload[4..]);
    }
}

internal sealed record Document(int[] Pages, string[] ProposedLabels, string Destinations = "")
{
    public static string LabelPayload(string label) =>
        IsBoundary(label, "FP-") || IsBoundary(label, "LP-") ? label[3..] : label;

    public static bool IsBoundary(string label, string prefix) =>
        label.Length > prefix.Length && label.StartsWith(prefix, StringComparison.Ordinal);

    [JsonIgnore]
    public string[] LabelPayloads => ProposedLabels.Select(LabelPayload).Distinct().ToArray();

    [JsonIgnore]
    public PatientDocumentLink[] PatientLinks =>
        LabelPayloads.Select(PatientDocumentLink.Parse).OfType<PatientDocumentLink>().ToArray();

    [JsonIgnore]
    public string[] OtherLabels => LabelPayloads.Where(label => PatientDocumentLink.Parse(label) is null).ToArray();

    [JsonIgnore]
    public bool IsPatientDocumentOnly => PatientLinks.Length > 0 && OtherLabels.Length == 0;

    public string[] SuggestedRxDestinations()
    {
        var labels = OtherLabels.Select(PrescriptionLabel.Parse).ToArray();
        return labels.Any(label => label is null) ? [] :
            labels.Select(label => label!.Destination).Distinct(StringComparer.Ordinal).ToArray();
    }
}
internal sealed record Review(Page[] Pages, Document[] Documents, string[] Issues, FilingIntent? Filing = null)
{
    public const string UnpairedDuplexPage = "The duplex batch has an unpaired final page.";

    public static Review Group(Page[] pages, Layout layout)
    {
        var documents = new List<Document>();
        var issues = new List<string>();
        var group = new List<Page>();
        var active = pages.Where(page => page.Exclusion is null).ToArray();
        var hasBoundaryMarkers = layout == Layout.FirstAndLast && active.Any(page => page.Barcodes
            .Any(label => Document.IsBoundary(label, "FP-") || Document.IsBoundary(label, "LP-")));
        string? openingLabel = null;

        void Finish()
        {
            if (group.Count == 0)
                return;

            var labels = group.SelectMany(page => page.Barcodes).Distinct().ToArray();
            var numbers = group.Select(page => page.Number).ToArray();
            var document = new Document(numbers, labels);
            documents.Add(document);
            if (labels.Length == 0)
                issues.Add($"Pages {string.Join(", ", numbers)} have no readable label.");
            if (document.LabelPayloads.Length > 1)
                issues.Add($"Pages {string.Join(", ", numbers)} have multiple labels. Confirm the intended links.");
            group.Clear();
        }

        // Preserve physical page boundaries when staff exclude pages.
        foreach (var page in pages)
        {
            if (hasBoundaryMarkers)
            {
                if (page.Exclusion is not null)
                    continue;
                var first = page.Barcodes.Where(label => Document.IsBoundary(label, "FP-"))
                    .Select(Document.LabelPayload).Distinct().ToArray();
                var last = page.Barcodes.Where(label => Document.IsBoundary(label, "LP-"))
                    .Select(Document.LabelPayload).Distinct().ToArray();
                if (first.Length > 0)
                {
                    if (group.Count > 0)
                    {
                        issues.Add($"Pages {group[0].Number}–{group[^1].Number} lack a matching first/last label pair.");
                        Finish();
                    }
                    openingLabel = first.Length == 1 ? first[0] : null;
                }

                group.Add(page);
                if (last.Length > 0)
                {
                    if (openingLabel is null || last.Length != 1 || last[0] != openingLabel)
                        issues.Add($"Pages {group[0].Number}–{page.Number} lack a matching first/last label pair.");
                    Finish();
                    openingLabel = null;
                }
                else if (openingLabel is null && first.Length == 0)
                {
                    issues.Add($"Page {page.Number} is outside a matching first/last label pair.");
                    Finish();
                }
                continue;
            }

            if (page.Exclusion is null)
                group.Add(page);

            switch (layout)
            {
                case Layout.Simplex:
                    Finish();
                    break;
                case Layout.Duplex when page.Number % 2 == 0:
                    Finish();
                    break;
                case Layout.FirstAndLast when page.Barcodes.Length > 0 && page.Exclusion is null && group.Count > 1:
                    if (group[0].Barcodes.Length == 0 ||
                        !group[0].Barcodes.Intersect(page.Barcodes).Any())
                    {
                        issues.Add($"Pages {group[0].Number}–{page.Number} lack matching boundary labels. Review the grouping.");
                    }
                    Finish();
                    break;
            }
        }

        if (layout is Layout.Duplex && pages.Length % 2 != 0)
            issues.Add(UnpairedDuplexPage);
        if (layout is Layout.FirstAndLast && group.Count > 0)
            issues.Add("The final group lacks a closing label. Confirm its page boundaries.");
        if (layout is Layout.Manual && active.Length > 0)
            issues.Add("Review the proposed page order and split documents as needed.");
        Finish();
        return new Review(pages, documents.ToArray(), issues.ToArray());
    }
}

internal sealed record Batch(long Id, string Name, string Hash, string State, string? Error, Review? Review, int Revision)
{
    public string? AttentionReason => State switch
    {
        "Scan failed" => "Scan failed",
        "Needs review" => Review?.Issues.FirstOrDefault() ?? "Review proposed links",
        QueueStore.HandoffPending => "Check the WinRxBatchScan log before resending",
        QueueStore.HandoffSubmitted => "Open the attachments in WinRx to confirm filing",
        QueueStore.DirectPending => "Retry direct filing or check the WinRx attachment records",
        QueueStore.DirectFiled => "Open the attachments in WinRx to confirm filing",
        _ => null
    };
}
internal sealed record AuditEntry(long Id, long BatchId, DateTimeOffset Time, string Actor, string Action);

internal sealed class QueueStore
{
    public const string HandoffPending = "Submission needs verification";
    public const string HandoffSubmitted = "Submitted to WinRxBatchScan";
    public const string HandoffConfirmed = "Filing confirmed by staff";
    public const string DirectPending = "Direct filing needs verification";
    public const string DirectFiled = "Direct filing read back";
    public const string Archived = "Archived";
    private readonly string originals;
    private readonly string prepared;
    private readonly string connectionString;
    public string Incoming { get; }

    public QueueStore(string root)
    {
        Incoming = Directory.CreateDirectory(Path.Combine(root, "Incoming")).FullName;
        originals = Directory.CreateDirectory(Path.Combine(root, "Originals")).FullName;
        prepared = Directory.CreateDirectory(Path.Combine(root, "Prepared")).FullName;
        connectionString = new SqliteConnectionStringBuilder { DataSource = Path.Combine(root, "queue.db") }.ToString();

        using var db = Open();
        Execute(db, null, """
            CREATE TABLE IF NOT EXISTS batches (
                id INTEGER PRIMARY KEY,
                name TEXT NOT NULL,
                hash TEXT NOT NULL UNIQUE,
                state TEXT NOT NULL DEFAULT 'Queued',
                error TEXT,
                review TEXT,
                revision INTEGER NOT NULL DEFAULT 0
            );
            CREATE TABLE IF NOT EXISTS audit (
                id INTEGER PRIMARY KEY,
                batch INTEGER NOT NULL,
                time TEXT NOT NULL,
                actor TEXT NOT NULL,
                action TEXT NOT NULL,
                FOREIGN KEY(batch) REFERENCES batches(id)
            );
            """);
    }

    private SqliteConnection Open()
    {
        var db = new SqliteConnection(connectionString);
        db.Open();
        return db;
    }

    private static SqliteCommand Command(SqliteConnection db, SqliteTransaction? transaction,
        string sql, params (string Key, object? Value)[] values)
    {
        var command = db.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        foreach (var (key, value) in values)
            command.Parameters.AddWithValue(key, value ?? DBNull.Value);
        return command;
    }

    private static int Execute(SqliteConnection db, SqliteTransaction? transaction,
        string sql, params (string Key, object? Value)[] values)
    {
        using var command = Command(db, transaction, sql, values);
        return command.ExecuteNonQuery();
    }

    public string Original(string hash) => Path.Combine(originals, hash + ".pdf");

    public string PrepareFilingPdf(string hash, FilingDocument document)
    {
        var path = Path.Combine(prepared, Path.GetFileName(document.RelativePath));
        if (!File.Exists(path))
            PdfScanner.Export(Original(hash), document.Pages, path);
        return path;
    }

    public static bool IsFreshScanName(string name) =>
        !System.Text.RegularExpressions.Regex.IsMatch(name, @"^\d{7,}_.+_P\d{3,}\.pdf$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.CultureInvariant);

    public string SubmitToBatchScan(Batch batch, ScanSettings settings)
    {
        if (batch.State is not ("Needs review" or "Reviewed") || batch.Review is null)
            throw new InvalidOperationException("Only a scanned batch that has never been submitted can be sent.");
        if (!IsFreshScanName(batch.Name))
            throw new InvalidOperationException("This filename matches a WinRxBatchScan output. Submit the fresh scanner PDF to avoid filing it twice.");
        if (History(batch.Id).Any(entry => entry.Action.StartsWith("Corrected labels on page ", StringComparison.Ordinal) ||
            entry.Action.StartsWith("Excluded page ", StringComparison.Ordinal) ||
            entry.Action.StartsWith("Restored page ", StringComparison.Ordinal) ||
            entry.Action == "Saved manual page grouping" ||
            entry.Action.StartsWith("Edited proposed links for pages ", StringComparison.Ordinal)))
            throw new InvalidOperationException("This batch has manual corrections. Use the exported PDF for manual filing or import the corrected scanner PDF with the correct printed barcodes.");

        var folder = settings.ValidateBatchScanIncoming();
        var name = $"ScanBridge_{batch.Hash[..24]}.pdf";
        var destination = Path.Combine(folder, name);
        var temporary = Path.Combine(folder, $".{name}.{Guid.NewGuid():N}.partial");
        try
        {
            using (var input = File.OpenRead(Original(batch.Hash)))
            using (var output = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                input.CopyTo(output);
                output.Flush(flushToDisk: true);
            }

            // Persist the submission intent before exposing a PDF to the watcher.
            // If this process stops during the move, staff must verify the vendor log.
            Save(batch, HandoffPending, batch.Review, $"Prepared live handoff for {name}");
            try { File.Move(temporary, destination); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                RecordEvent(batch.Id, $"Live submission could not be confirmed for {name}: {error.Message}");
                throw;
            }
            Save(batch with { Revision = batch.Revision + 1 }, HandoffSubmitted, batch.Review,
                $"Submitted {name} to WinRxBatchScan");
            return name;
        }
        finally { File.Delete(temporary); }
    }

    public string Import(string path)
    {
        // Allow other readers, but refuse access while a scanner still has the file open for writing.
        using var source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        var hash = Convert.ToHexString(SHA256.HashData(source));
        var original = Original(hash);
        if (!File.Exists(original))
        {
            var staging = original + ".partial";
            source.Position = 0;
            using (var copy = File.Create(staging))
            {
                source.CopyTo(copy);
                copy.Flush(flushToDisk: true);
            }
            File.Move(staging, original);
        }

        using var db = Open();
        using var transaction = db.BeginTransaction();
        using var insert = Command(db, transaction, """
            INSERT INTO batches(name, hash) VALUES ($name, $hash)
            ON CONFLICT(hash) DO NOTHING RETURNING id
            """, ("$name", Path.GetFileName(path)), ("$hash", hash));
        if (insert.ExecuteScalar() is long id)
            Record(db, transaction, id, "Archived original and queued batch");
        transaction.Commit();
        return hash;
    }

    public bool TryRemoveProcessedSource(string path, string hash)
    {
        using var archived = File.OpenRead(Original(hash));
        if (Convert.ToHexString(SHA256.HashData(archived)) != hash)
            throw new IOException("Archived copy failed verification. The Incoming file was kept.");

        // Verify and mark the same open file for deletion, so a replacement at
        // this path cannot be removed by a stale result from an earlier scan.
        const uint readAndDelete = 0x80010000;
        const uint openExisting = 3;
        const int fileDispositionInfo = 4;
        using var handle = CreateFile(path, readAndDelete, 0, IntPtr.Zero, openExisting, 0, IntPtr.Zero);
        if (handle.IsInvalid)
        {
            var error = Marshal.GetLastPInvokeError();
            if (error is 2 or 3)
                return false;
            throw new IOException("Could not open the Incoming file for removal.", new System.ComponentModel.Win32Exception(error));
        }

        using var source = new FileStream(handle, FileAccess.Read);
        if (Convert.ToHexString(SHA256.HashData(source)) != hash)
            return false;

        byte deleteFile = 1;
        if (!SetFileInformationByHandle(handle, fileDispositionInfo, ref deleteFile, sizeof(byte)))
            throw new IOException("Could not remove the processed Incoming file.",
                new System.ComponentModel.Win32Exception(Marshal.GetLastPInvokeError()));
        return true;
    }

    [DllImport("kernel32.dll", EntryPoint = "CreateFileW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern SafeFileHandle CreateFile(string name, uint access, uint shareMode, IntPtr security,
        uint creationDisposition, uint flags, IntPtr template);

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetFileInformationByHandle(SafeFileHandle file, int fileInformationClass,
        ref byte information, uint bufferSize);

    public List<Batch> Batches()
    {
        using var db = Open();
        using var command = Command(db, null,
            "SELECT id, name, hash, state, error, review, revision FROM batches ORDER BY id DESC");
        using var reader = command.ExecuteReader();
        var result = new List<Batch>();
        while (reader.Read())
        {
            result.Add(new Batch(reader.GetInt64(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), reader.IsDBNull(4) ? null : reader.GetString(4),
                reader.IsDBNull(5) ? null : JsonSerializer.Deserialize<Review>(reader.GetString(5)),
                reader.GetInt32(6)));
        }
        return result;
    }

    public void Save(Batch batch, string state, Review? review, string action, string? error = null)
    {
        using var db = Open();
        using var transaction = db.BeginTransaction();
        var changed = Execute(db, transaction, """
            UPDATE batches SET state = $state, review = $review, error = $error, revision = revision + 1
            WHERE id = $id AND revision = $revision
            """, ("$state", state), ("$review", review is null ? null : JsonSerializer.Serialize(review)),
            ("$error", error), ("$id", batch.Id), ("$revision", batch.Revision));
        if (changed != 1)
            throw new InvalidOperationException("This batch changed. Reload it before making another edit.");

        Record(db, transaction, batch.Id, action);
        transaction.Commit();
    }

    public void DeleteBatch(Batch batch)
    {
        using var db = Open();
        using var transaction = db.BeginTransaction();
        Execute(db, transaction, "DELETE FROM audit WHERE batch = $id", ("$id", batch.Id));
        Execute(db, transaction, "DELETE FROM batches WHERE id = $id", ("$id", batch.Id));
        transaction.Commit();
    }

    public void RecordEvent(long batchId, string action)
    {
        using var db = Open();
        Record(db, null, batchId, action);
    }

    private static void Record(SqliteConnection db, SqliteTransaction? transaction, long id, string action)
    {
        Execute(db, transaction, "INSERT INTO audit(batch,time,actor,action) VALUES($id,$time,$actor,$action)",
            ("$id", id), ("$time", DateTimeOffset.UtcNow.ToString("O")),
            ("$actor", Environment.UserName), ("$action", action));
    }

    public List<AuditEntry> History(long id)
    {
        using var db = Open();
        using var command = Command(db, null, "SELECT id, batch, time, actor, action FROM audit WHERE batch=$id ORDER BY id",
            ("$id", id));
        return ReadAudit(command);
    }

    public List<AuditEntry> ReadAuditLog(string search, long? beforeId, int limit)
    {
        search = search.Trim();
        var batchText = search.StartsWith('#') ? search[1..] : search;
        var batchId = long.TryParse(batchText, out var batch) && batch > 0 ? batch : (long?)null;
        using var db = Open();
        using var command = Command(db, null, """
            SELECT id, batch, time, actor, action
            FROM audit
            WHERE id < $before
              AND ($search = '' OR batch = $batch OR instr(lower(actor), lower($search)) > 0
                   OR instr(lower(action), lower($search)) > 0)
            ORDER BY id DESC
            LIMIT $limit
            """, ("$before", beforeId ?? long.MaxValue), ("$search", search), ("$batch", batchId), ("$limit", limit));
        return ReadAudit(command);
    }

    private static List<AuditEntry> ReadAudit(SqliteCommand command)
    {
        using var reader = command.ExecuteReader();
        var result = new List<AuditEntry>();
        while (reader.Read())
            result.Add(new AuditEntry(reader.GetInt64(0), reader.GetInt64(1),
                DateTimeOffset.Parse(reader.GetString(2)).ToLocalTime(), reader.GetString(3), reader.GetString(4)));
        return result;
    }
}

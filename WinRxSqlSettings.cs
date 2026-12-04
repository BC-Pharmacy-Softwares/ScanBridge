using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace ScanBridge;

internal sealed record WinRxSqlSettings(string Server, string Database, string Username, string Password,
    string? CertificateHostName = null, string? ServerCertificatePath = null, bool TrustServerCertificate = false)
{
    internal SqlConnectionStringBuilder BuildConnection()
    {
        if (new[] { Server, Database, Username, Password }.Any(string.IsNullOrWhiteSpace))
            throw new InvalidOperationException("Enter the SQL Server, database, username, and password.");

        var connection = new SqlConnectionStringBuilder
        {
            DataSource = Server.Trim(),
            InitialCatalog = Database.Trim(),
            UserID = Username.Trim(),
            Password = Password,
            Encrypt = SqlConnectionEncryptOption.Mandatory,
            TrustServerCertificate = TrustServerCertificate,
            PersistSecurityInfo = false,
            Pooling = false,
            ConnectRetryCount = 0,
            ConnectTimeout = 6,
            ApplicationName = "ScanBridge"
        };
        if (TrustServerCertificate)
            return connection;

        if (!string.IsNullOrWhiteSpace(ServerCertificatePath))
        {
            if (!Path.IsPathFullyQualified(ServerCertificatePath))
                throw new InvalidOperationException("Choose the full path to the SQL Server certificate file.");
            try
            {
                using var certificate = X509CertificateLoader.LoadCertificateFromFile(ServerCertificatePath);
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or CryptographicException)
            {
                throw new InvalidOperationException("The SQL Server certificate file could not be read. Choose a valid CER, DER, or PEM certificate.", error);
            }
            connection.ServerCertificate = ServerCertificatePath;
        }
        else if (!string.IsNullOrWhiteSpace(CertificateHostName))
        {
            connection.HostNameInCertificate = CertificateHostName.Trim();
        }
        return connection;
    }

    public async Task TestAsync(CancellationToken cancellationToken)
    {
        using var connection = new SqlConnection(BuildConnection().ConnectionString);
        await connection.OpenAsync(cancellationToken);
        using var command = new SqlCommand("SELECT 1", connection) { CommandTimeout = 5 };
        if (await command.ExecuteScalarAsync(cancellationToken) is not 1)
            throw new InvalidOperationException("SQL Server returned an unexpected response.");
    }

    public async Task<string[]> CheckPrescriptionsAsync(string[] labels, CancellationToken cancellationToken)
    {
        using var connection = new SqlConnection(BuildConnection().ConnectionString);
        await connection.OpenAsync(cancellationToken);
        using var command = new SqlCommand(
            "SELECT COUNT_BIG(*) FROM dbo.RX WHERE RXNUM = @rx", connection) { CommandTimeout = 5 };
        var number = command.Parameters.Add("@rx", System.Data.SqlDbType.Float);
        var results = new List<string>();
        foreach (var label in labels)
        {
            var middle = label.Length > 2 ? label[1..^1] : "";
            if (!label.StartsWith('R') || !label.EndsWith('A') || middle.Length is < 1 or > 15 ||
                !middle.All(char.IsAsciiDigit) || !long.TryParse(middle, out var rx) || rx == 0)
            {
                results.Add($"{label} — format needs staff review");
                continue;
            }

            number.Value = (double)rx;
            var count = (long)(await command.ExecuteScalarAsync(cancellationToken)
                ?? throw new InvalidOperationException("WinRx returned no lookup result."));
            var outcome = count switch
            {
                0 => "no matching prescription",
                1 => "one Rx number match; confirm location",
                _ => $"multiple matching records ({count}); review required"
            };
            results.Add($"{label} → Rx {rx} — {outcome}");
        }
        return results.ToArray();
    }

    public static WinRxSqlSettings? Load(string path)
    {
        byte[] encrypted;
        try { encrypted = File.ReadAllBytes(path); }
        catch (FileNotFoundException) { return null; }

        var cleartext = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);
        try
        {
            return JsonSerializer.Deserialize<WinRxSqlSettings>(cleartext)
                ?? throw new InvalidDataException("The saved SQL settings are empty.");
        }
        finally { CryptographicOperations.ZeroMemory(cleartext); }
    }

    public void Save(string path)
    {
        var cleartext = JsonSerializer.SerializeToUtf8Bytes(this);
        byte[] encrypted;
        try { encrypted = ProtectedData.Protect(cleartext, null, DataProtectionScope.CurrentUser); }
        finally { CryptographicOperations.ZeroMemory(cleartext); }

        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllBytes(temporary, encrypted);
            File.Move(temporary, path, overwrite: true);
        }
        finally { File.Delete(temporary); }
    }
}

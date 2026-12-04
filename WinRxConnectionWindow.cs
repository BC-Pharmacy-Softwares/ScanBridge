using Microsoft.Data.SqlClient;

namespace ScanBridge;

internal sealed class WinRxConnectionWindow : Form
{
    private readonly TextBox server = new() { PlaceholderText = @"SERVER-PC\SQLEXPRESS", Dock = DockStyle.Fill };
    private readonly TextBox database = new() { Text = "winrxdata", Dock = DockStyle.Fill };
    private readonly TextBox username = new() { Dock = DockStyle.Fill };
    private readonly TextBox password = new() { UseSystemPasswordChar = true, Dock = DockStyle.Fill };
    private readonly TextBox certificateHost = new() { PlaceholderText = "Optional DNS name on the server certificate", Dock = DockStyle.Fill };
    private readonly TextBox certificatePath = new() { PlaceholderText = "Optional .cer, .der, or .pem file", Dock = DockStyle.Fill };
    private readonly Button browse = new() { Text = "Browse…", AutoSize = true };
    private readonly CheckBox trustServerCertificate = new()
    {
        Text = "Trust server certificate (Pharmacy POS compatibility)",
        AutoSize = true
    };
    private readonly Label status = new() { AutoSize = true, MaximumSize = new Size(520, 0) };
    private readonly Button test = new() { Text = "Test connection", AutoSize = true };
    private readonly Button save = new() { Text = "Save & connect", UseMnemonic = false, AutoSize = true };
    private readonly string settingsPath;
    private bool busy;

    public WinRxConnectionWindow(string dataDirectory)
    {
        settingsPath = Path.Combine(dataDirectory, "winrx-sql.dat");
        Text = "WinRx SQL connection";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(685, 475);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        ShowInTaskbar = false;

        var table = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18),
            ColumnCount = 3, RowCount = 11 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (var row = 0; row < 11; row++)
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        AddWide(new Label
        {
            Text = "Connect directly to your WinRx SQL Server. Testing checks database access.",
            AutoSize = true,
            Margin = new Padding(3, 3, 3, 15)
        }, 0);
        AddField("SQL Server", server, 1);
        AddField("Database", database, 2);
        AddField("Username", username, 3);
        AddField("Password", password, 4);
        AddField("Certificate DNS name", certificateHost, 5);
        AddField("Server certificate file", certificatePath, 6, span: 1);
        table.Controls.Add(browse, 2, 6);
        browse.Click += (_, _) =>
        {
            using var dialog = new OpenFileDialog { Filter = "Certificates (*.cer;*.der;*.pem)|*.cer;*.der;*.pem|All files|*.*" };
            if (dialog.ShowDialog(this) == DialogResult.OK)
                certificatePath.Text = dialog.FileName;
        };
        AddWide(trustServerCertificate, 7);
        AddWide(new Label
        {
            Text = "Compatibility mode encrypts the connection and skips server identity verification. Use it only for a WinRx server you know and trust.",
            AutoSize = true, MaximumSize = new Size(625, 0), Margin = new Padding(3, 4, 3, 8)
        }, 8);

        var controls = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 8) };
        var close = new Button { Text = "Close", DialogResult = DialogResult.Cancel, AutoSize = true };
        controls.Controls.AddRange([test, save, close]);
        AddWide(controls, 9);
        AddWide(status, 10);
        Controls.Add(table);
        CancelButton = close;
        test.Click += async (_, _) => await Connect(saveOnSuccess: false);
        save.Click += async (_, _) => await Connect(saveOnSuccess: true);
        FormClosing += (_, args) => args.Cancel = busy;

        status.Text = "Enter the connection details to test access.";
        try
        {
            if (WinRxSqlSettings.Load(settingsPath) is { } saved)
            {
                server.Text = saved.Server;
                database.Text = saved.Database;
                username.Text = saved.Username;
                password.Text = saved.Password;
                certificateHost.Text = saved.CertificateHostName ?? "";
                certificatePath.Text = saved.ServerCertificatePath ?? "";
                trustServerCertificate.Checked = saved.TrustServerCertificate;
                status.Text = "Saved settings loaded. Test the connection to verify access.";
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
            or System.Security.Cryptography.CryptographicException or System.Text.Json.JsonException)
        {
            status.Text = "Saved settings could not be opened. Enter the connection details again.";
        }

        foreach (var field in new[] { server, database, username, password, certificateHost, certificatePath })
            field.TextChanged += (_, _) => status.Text = "Settings edited. Test the connection or save and connect.";
        certificatePath.TextChanged += (_, _) => UpdateCertificateControls();
        trustServerCertificate.CheckedChanged += (_, _) =>
        {
            UpdateCertificateControls();
            status.Text = "Certificate settings edited. Test the connection or save and connect.";
        };
        UpdateCertificateControls();

        void AddWide(Control control, int row)
        {
            table.Controls.Add(control, 0, row);
            table.SetColumnSpan(control, 3);
        }

        void AddField(string label, TextBox field, int row, int span = 2)
        {
            table.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            field.AccessibleName = label;
            field.Margin = new Padding(3, 4, 3, 6);
            table.Controls.Add(field, 1, row);
            table.SetColumnSpan(field, span);
        }
    }

    private void UpdateCertificateControls()
    {
        var validate = !trustServerCertificate.Checked;
        certificatePath.Enabled = validate;
        certificateHost.Enabled = validate && string.IsNullOrWhiteSpace(certificatePath.Text);
        browse.Enabled = validate && !busy;
        trustServerCertificate.Enabled = !busy;
    }

    private async Task Connect(bool saveOnSuccess)
    {
        busy = true;
        test.Enabled = save.Enabled = false;
        UpdateCertificateControls();
        server.ReadOnly = database.ReadOnly = username.ReadOnly = password.ReadOnly =
            certificateHost.ReadOnly = certificatePath.ReadOnly = true;
        status.Text = "Connecting to SQL Server…";
        var settings = new WinRxSqlSettings(server.Text.Trim(), database.Text.Trim(), username.Text.Trim(), password.Text,
            certificateHost.Text.Trim(), certificatePath.Text.Trim(), trustServerCertificate.Checked);
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            await settings.TestAsync(timeout.Token);
            if (saveOnSuccess)
                settings.Save(settingsPath);
            status.Text = saveOnSuccess ? "Connected successfully. Settings saved for this Windows user."
                : "Connection test passed.";
        }
        catch (SqlException error)
        {
            status.Text = error.Number switch
            {
                18456 => "SQL Server rejected the login. Check the username, password, and SQL authentication settings.",
                4060 => "The database could not be opened. Check its name and the login’s database permissions.",
                -2146893019 or -2146893022 => "SQL Server certificate validation failed. Use the certificate settings or select Pharmacy POS compatibility for your trusted WinRx server.",
                -2 => "The connection timed out. Check the server address and network access.",
                _ => $"SQL Server connection failed (error {error.Number}). Check the server address, network access, and TLS certificate."
            };
        }
        catch (OperationCanceledException) { status.Text = "The connection test timed out."; }
        catch (InvalidOperationException error) { status.Text = error.Message; }
        catch (ArgumentException) { status.Text = "One of the SQL connection settings is invalid."; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException
            or System.Security.Cryptography.CryptographicException)
        {
            status.Text = "Connected successfully, but Windows could not save the protected settings.";
        }
        finally
        {
            server.ReadOnly = database.ReadOnly = username.ReadOnly = password.ReadOnly =
                certificateHost.ReadOnly = certificatePath.ReadOnly = false;
            busy = false;
            test.Enabled = save.Enabled = true;
            UpdateCertificateControls();
        }
    }
}

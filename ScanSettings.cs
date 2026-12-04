using System.Text.Json;
using System.Text.Json.Serialization;

namespace ScanBridge;

internal sealed record ScanSettings(string Incoming, string ReviewFolder, string? PdfStorage,
    Layout Layout, int PollSeconds, bool OmitBlankBacks, string? BatchScanIncoming = null, bool? UseBatchScan = null,
    bool DirectWinRxFiling = false)
{
    [JsonIgnore]
    public bool BatchScanFilingEnabled => UseBatchScan ?? !string.IsNullOrWhiteSpace(BatchScanIncoming);

    public string ValidateBatchScanIncoming(bool requireAvailable = true)
    {
        if (!BatchScanFilingEnabled)
            throw new InvalidOperationException("Choose Send through WinRxBatchScan under Settings → Filing method.");
        if (string.IsNullOrWhiteSpace(BatchScanIncoming) || !Path.IsPathFullyQualified(BatchScanIncoming))
            throw new InvalidOperationException("Set the WinRxBatchScan input folder under Settings → Filing method.");
        var destination = Path.TrimEndingDirectorySeparator(Path.GetFullPath(BatchScanIncoming));
        if (requireAvailable && !Directory.Exists(destination))
            throw new DirectoryNotFoundException("The configured WinRxBatchScan Incoming folder is unavailable.");
        foreach (var other in new[] { Incoming, ReviewFolder, PdfStorage }.OfType<string>().Where(path => !string.IsNullOrWhiteSpace(path)))
        {
            if (ContainsFolder(other, destination) || ContainsFolder(destination, other))
                throw new InvalidOperationException("Choose a separate WinRxBatchScan Incoming folder outside intake, manual review, and PDF Storage.");
        }
        return destination;
    }

    public void ValidatePdfStorageSeparation()
    {
        if (string.IsNullOrWhiteSpace(PdfStorage))
            return;
        foreach (var path in new[] { Incoming, ReviewFolder })
            if (ContainsFolder(path, PdfStorage) || ContainsFolder(PdfStorage, path))
                throw new InvalidOperationException("Set PDF Storage to a folder separate from batch scan input and manual review.");
    }

    public string GetBatchScanStorage()
    {
        if (string.IsNullOrWhiteSpace(PdfStorage))
            throw new InvalidOperationException("Set PDF Storage to the WinRx PDF root in Settings.");
        return Path.Combine(NormalizeStorageRoot(PdfStorage), "BatchScan");
    }

    internal static string NormalizeStorageRoot(string path)
    {
        var folder = Path.TrimEndingDirectorySeparator(path);
        return string.Equals(Path.GetFileName(folder), "BatchScan", StringComparison.OrdinalIgnoreCase)
            ? Path.GetDirectoryName(folder)! : folder;
    }

    private static bool ContainsFolder(string parent, string child)
    {
        var relative = Path.GetRelativePath(parent, child);
        return !Path.IsPathRooted(relative) && relative != ".." &&
            !relative.StartsWith($"..{Path.DirectorySeparatorChar}", StringComparison.Ordinal);
    }

    public static ScanSettings Load(string path, string incoming)
    {
        if (!File.Exists(path))
            return new ScanSettings(incoming, Path.Combine(Path.GetDirectoryName(incoming)!, "Review"), "", Layout.Simplex, 3, true);
        using var saved = JsonDocument.Parse(File.ReadAllText(path));
        var settings = saved.RootElement.Deserialize<ScanSettings>()
            ?? throw new InvalidDataException("The ScanBridge settings file is empty.");
        if (settings.PdfStorage is null && saved.RootElement.TryGetProperty("WinRxPdfFolder", out var legacy))
        {
            var root = legacy.ValueKind == JsonValueKind.String ? legacy.GetString() : null;
            if (!string.IsNullOrWhiteSpace(root) && Path.IsPathFullyQualified(root))
            {
                return settings with { PdfStorage = NormalizeStorageRoot(root) };
            }
        }
        return settings;
    }

    public void Save(string path)
    {
        var temporary = path + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(this));
            File.Move(temporary, path, overwrite: true);
        }
        finally { File.Delete(temporary); }
    }
}

internal sealed class SettingsWindow : Form
{
    public ScanSettings Settings { get; private set; }

    public SettingsWindow(ScanSettings settings, string settingsPath, string dataDirectory)
    {
        Settings = settings;
        Text = "ScanBridge Settings";
        Font = new Font("Segoe UI", 10);
        ClientSize = new Size(870, 590);
        MinimumSize = new Size(760, 500);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = false;
        ShowInTaskbar = false;

        var panel = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(18, 12, 18, 0),
            ColumnCount = 3, RowCount = 17 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 183));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (var row = 0; row < panel.RowCount; row++)
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        AddHeading("Scan folders", 0);
        var incoming = FolderField("Batch scan input folder", settings.Incoming, 1);
        AddHelp("Your scanner drops new PDFs here. ScanBridge watches this folder.", 2);
        var review = FolderField("Manual review folder", settings.ReviewFolder, 3);
        AddHelp("ScanBridge saves PDFs here when you click Export proposed PDF.", 4);
        var pdfStorage = FolderField("PDF Storage", settings.PdfStorage ?? "", 5);
        AddHelp(@"Optional archive location, for example D:\WinRX\pdf. Open PDF Storage takes you to its BatchScan month folders.", 6);

        AddHeading("WinRx filing", 7);
        var filing = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        filing.Items.AddRange(["Review and export only", "Send through WinRxBatchScan", "File directly in WinRx"]);
        filing.SelectedIndex = settings.DirectWinRxFiling ? 2 : settings.BatchScanFilingEnabled ? 1 : 0;
        AddField("Filing method", filing, 8);
        var filingHelp = AddHelp("", 9);
        var batchScan = FolderField("WinRxBatchScan input", settings.BatchScanIncoming ?? "", 10);
        var batchScanHelp = AddHelp("Use the Batch Scan Input Folder shown in WinRxBatchScan. Keep that app running to process submissions.", 11);
        var filingFields = Enumerable.Range(0, 3).Select(column => panel.GetControlFromPosition(column, 10)!).ToArray();
        filing.SelectedIndexChanged += (_, _) => UpdateFilingFields();
        UpdateFilingFields();

        AddHeading("Scan options", 12);
        var mode = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        mode.Items.AddRange(["Simplex", "Duplex", "First / last labels", "Manual"]);
        mode.SelectedIndex = (int)settings.Layout;
        AddField("Default scan layout", mode, 13);
        var seconds = new NumericUpDown { Minimum = 2, Maximum = 300, Value = settings.PollSeconds, Width = 100 };
        AddField("Check for PDFs (seconds)", seconds, 14);
        var blank = new CheckBox { Text = "Omit blank duplex backs from proposed PDFs", Checked = settings.OmitBlankBacks, AutoSize = true };
        panel.Controls.Add(blank, 1, 15);
        var sql = new Button { Text = "WinRx SQL connection…", AutoSize = true };
        sql.Click += (_, _) =>
        {
            using var dialog = new WinRxConnectionWindow(dataDirectory);
            dialog.ShowDialog(this);
        };
        var checkFiling = new Button { Text = "Check direct filing…", AutoSize = true };
        checkFiling.Click += async (_, _) =>
        {
            checkFiling.Enabled = false;
            try
            {
                var profile = WinRxSqlSettings.Load(Path.Combine(dataDirectory, "winrx-sql.dat"))
                    ?? throw new InvalidOperationException("Save a WinRx SQL connection first.");
                var root = string.IsNullOrWhiteSpace(pdfStorage.Text) ? null :
                    ScanSettings.NormalizeStorageRoot(FullFolder(pdfStorage.Text));
                var storage = root is null ? "PDF Storage: choose the WinRx PDF root." :
                    Directory.Exists(root) ? $@"PDF Storage: reachable. Filed PDFs go under {root}\BatchScan\YYYY-MM." :
                    $"PDF Storage: folder unavailable ({root}).";
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                var results = await DirectWinRxFiling.CheckSetupAsync(profile, timeout.Token);
                if (!IsDisposed)
                    MessageBox.Show(this, string.Join(Environment.NewLine + Environment.NewLine, results.Prepend(storage)),
                        "Direct filing check");
            }
            catch (Exception error)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, error.Message, "Direct filing check");
            }
            finally { if (!IsDisposed) checkFiling.Enabled = true; }
        };
        var connectionActions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Margin = Padding.Empty };
        connectionActions.Controls.AddRange([sql, checkFiling]);
        AddField("WinRx connection", connectionActions, 16);
        var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        body.Controls.Add(panel);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(12, 4, 12, 7) };
        var save = new Button { Text = "Save settings", AutoSize = true };
        var cancel = new Button { Text = "Close", AutoSize = true, DialogResult = DialogResult.Cancel };
        buttons.Controls.AddRange([save, cancel]);
        Controls.Add(body);
        Controls.Add(buttons);
        AcceptButton = save;
        CancelButton = cancel;
        save.Click += (_, _) =>
        {
            try
            {
                var inputPath = FullFolder(incoming.Text);
                var reviewPath = FullFolder(review.Text);
                var storagePath = string.IsNullOrWhiteSpace(pdfStorage.Text) ? "" :
                    ScanSettings.NormalizeStorageRoot(FullFolder(pdfStorage.Text));
                if (!Directory.Exists(inputPath))
                    throw new DirectoryNotFoundException("Choose an existing batch scan input folder.");
                if (string.Equals(inputPath, reviewPath, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Choose a manual review folder outside the input folder.");
                var sendToWinRx = filing.SelectedIndex == 1;
                var destination = sendToWinRx && !string.IsNullOrWhiteSpace(batchScan.Text)
                    ? FullFolder(batchScan.Text) : settings.BatchScanIncoming;
                if (sendToWinRx && string.IsNullOrWhiteSpace(batchScan.Text))
                    throw new InvalidOperationException("Choose the input folder watched by WinRxBatchScan.");
                var updated = new ScanSettings(inputPath, reviewPath, storagePath, (Layout)mode.SelectedIndex,
                    (int)seconds.Value, blank.Checked, destination, sendToWinRx, filing.SelectedIndex == 2);
                updated.ValidatePdfStorageSeparation();
                if (updated.DirectWinRxFiling && string.IsNullOrEmpty(storagePath))
                    throw new InvalidOperationException("Set PDF Storage to the WinRx PDF root before selecting direct filing.");
                if (sendToWinRx)
                    updated.ValidateBatchScanIncoming(requireAvailable: false);
                updated.Save(settingsPath);
                Settings = updated;
                DialogResult = DialogResult.OK;
            }
            catch (Exception error) { MessageBox.Show(this, error.Message, Text); }
        };

        void UpdateFilingFields()
        {
            var enabled = filing.SelectedIndex == 1;
            foreach (var field in filingFields)
                field.Visible = enabled;
            batchScanHelp.Visible = enabled;
            filingHelp.Text = filing.SelectedIndex switch
            {
                2 => "Review the links, then choose File reviewed batch in WinRx. Uses PDF Storage and the saved WinRx SQL connection.",
                1 => "Choose Send to WinRxBatchScan on a batch when it is ready for filing.",
                _ => "ScanBridge reads barcodes and exports PDFs for review. Filing is off."
            };
        }

        void AddHeading(string text, int row)
        {
            var label = new Label { Text = text, AutoSize = true, Font = new Font("Segoe UI Semibold", 12),
                Margin = new Padding(3, 9, 3, 3) };
            panel.Controls.Add(label, 0, row);
            panel.SetColumnSpan(label, 3);
        }

        Label AddHelp(string text, int row)
        {
            var label = new Label { Text = text, AutoSize = true, ForeColor = SystemColors.GrayText,
                MaximumSize = new Size(560, 0), Margin = new Padding(3, 0, 3, 4) };
            panel.Controls.Add(label, 1, row);
            panel.SetColumnSpan(label, 2);
            return label;
        }

        void AddField(string name, Control field, int row)
        {
            panel.Controls.Add(new Label { Text = name, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
            field.AccessibleName = name;
            panel.Controls.Add(field, 1, row);
        }

        TextBox FolderField(string name, string value, int row)
        {
            var field = new TextBox { Text = value, Dock = DockStyle.Fill };
            AddField(name, field, row);
            var browse = new Button { Text = "Browse…", AutoSize = true };
            browse.Click += (_, _) =>
            {
                using var folder = new FolderBrowserDialog { SelectedPath = field.Text };
                if (folder.ShowDialog(this) == DialogResult.OK)
                    field.Text = folder.SelectedPath;
            };
            panel.Controls.Add(browse, 2, row);
            return field;
        }
    }

    private static string FullFolder(string value)
    {
        value = value.Trim();
        if (!Path.IsPathFullyQualified(value))
            throw new InvalidOperationException("Enter a full Windows folder path.");
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(value));
    }
}

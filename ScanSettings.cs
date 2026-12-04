using System.Text.Json;

namespace ScanBridge;

internal sealed record ScanSettings(string Incoming, string ReviewFolder, string? PdfStorage,
    Layout Layout, int PollSeconds, bool OmitBlankBacks, string? BatchScanIncoming = null)
{
    public string ValidateBatchScanIncoming(bool requireAvailable = true)
    {
        if (string.IsNullOrWhiteSpace(BatchScanIncoming) || !Path.IsPathFullyQualified(BatchScanIncoming))
            throw new InvalidOperationException("Set the WinRxBatchScan Incoming folder in Settings → Advanced.");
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
        ClientSize = new Size(800, 455);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = false;
        ShowInTaskbar = false;

        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 3, RowCount = 11 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (var row = 0; row < 11; row++)
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var incoming = FolderField("Batch scan input folder", settings.Incoming, 0);
        var review = FolderField("Manual review folder", settings.ReviewFolder, 1);
        var pdfStorage = FolderField("PDF Storage", settings.PdfStorage ?? "", 2);
        var mode = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        mode.Items.AddRange(["Simplex", "Duplex", "First / last labels", "Manual"]);
        mode.SelectedIndex = (int)settings.Layout;
        AddField("Default scan layout", mode, 3);
        var seconds = new NumericUpDown { Minimum = 2, Maximum = 300, Value = settings.PollSeconds, Width = 100 };
        AddField("Check for PDFs (seconds)", seconds, 4);
        var blank = new CheckBox { Text = "Omit blank duplex backs from proposed PDFs", Checked = settings.OmitBlankBacks, AutoSize = true };
        panel.Controls.Add(blank, 1, 5);
        var sql = new Button { Text = "WinRx SQL connection…", AutoSize = true };
        sql.Click += (_, _) =>
        {
            using var dialog = new WinRxConnectionWindow(dataDirectory);
            dialog.ShowDialog(this);
        };
        AddField("Database", sql, 6);
        var advanced = new Button { Text = "Show advanced settings", AutoSize = true };
        panel.Controls.Add(advanced, 1, 7);
        var batchScan = FolderField("WinRxBatchScan Incoming", settings.BatchScanIncoming ?? "", 8);
        var advancedFields = Enumerable.Range(0, 3).Select(column => panel.GetControlFromPosition(column, 8)!).ToArray();
        var showAdvanced = false;
        foreach (var field in advancedFields)
            field.Visible = false;
        advanced.Click += (_, _) =>
        {
            showAdvanced = !showAdvanced;
            foreach (var field in advancedFields)
                field.Visible = showAdvanced;
            advanced.Text = showAdvanced ? "Hide advanced settings" : "Show advanced settings";
        };
        var note = new Label { Text = @"PDF Storage is the WinRx PDF root, for example D:\WinRX\pdf. Filed scans are under BatchScan\YYYY-MM.",
            AutoSize = true, Margin = new Padding(3, 9, 3, 9) };
        panel.Controls.Add(note, 0, 9);
        panel.SetColumnSpan(note, 3);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
        var save = new Button { Text = "Save settings", AutoSize = true };
        var cancel = new Button { Text = "Close", AutoSize = true, DialogResult = DialogResult.Cancel };
        buttons.Controls.AddRange([save, cancel]);
        panel.Controls.Add(buttons, 0, 10);
        panel.SetColumnSpan(buttons, 3);
        Controls.Add(panel);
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
                var updated = new ScanSettings(inputPath, reviewPath, storagePath, (Layout)mode.SelectedIndex,
                    (int)seconds.Value, blank.Checked, string.IsNullOrWhiteSpace(batchScan.Text) ? null : FullFolder(batchScan.Text));
                updated.ValidatePdfStorageSeparation();
                if (updated.BatchScanIncoming is not null)
                    updated.ValidateBatchScanIncoming(requireAvailable: false);
                updated.Save(settingsPath);
                Settings = updated;
                DialogResult = DialogResult.OK;
            }
            catch (Exception error) { MessageBox.Show(this, error.Message, Text); }
        };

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

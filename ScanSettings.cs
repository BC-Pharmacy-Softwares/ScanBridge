using System.Text.Json;

namespace ScanBridge;

internal sealed record ScanSettings(string Incoming, string ReviewFolder, string WinRxPdfFolder,
    Layout Layout, int PollSeconds, bool OmitBlankBacks, string? BatchScanIncoming = null)
{
    public string ValidateBatchScanIncoming()
    {
        if (string.IsNullOrWhiteSpace(BatchScanIncoming) || !Path.IsPathFullyQualified(BatchScanIncoming))
            throw new InvalidOperationException("Set the WinRxBatchScan Incoming folder in Settings.");
        var destination = Path.TrimEndingDirectorySeparator(Path.GetFullPath(BatchScanIncoming));
        if (!Directory.Exists(destination))
            throw new DirectoryNotFoundException("The configured WinRxBatchScan Incoming folder is unavailable.");
        foreach (var other in new[] { Incoming, ReviewFolder, WinRxPdfFolder }.Where(path => !string.IsNullOrWhiteSpace(path)))
        {
            if (ContainsFolder(other, destination) || ContainsFolder(destination, other))
                throw new InvalidOperationException("Choose a separate WinRxBatchScan Incoming folder outside the intake, review and WinRx PDF folders.");
        }
        return destination;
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
        return JsonSerializer.Deserialize<ScanSettings>(File.ReadAllText(path))
            ?? throw new InvalidDataException("The ScanBridge settings file is empty.");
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
        ClientSize = new Size(800, 400);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = false;
        ShowInTaskbar = false;

        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 3, RowCount = 10 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        for (var row = 0; row < 10; row++)
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var incoming = FolderField("Batch scan input folder", settings.Incoming, 0);
        var review = FolderField("Review export folder", settings.ReviewFolder, 1);
        var winRx = FolderField("WinRx PDF folder", settings.WinRxPdfFolder, 2);
        var batchScan = FolderField("WinRxBatchScan Incoming", settings.BatchScanIncoming ?? "", 3);
        var mode = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
        mode.Items.AddRange(["Simplex", "Duplex", "First / last labels", "Manual"]);
        mode.SelectedIndex = (int)settings.Layout;
        AddField("Default scan layout", mode, 4);
        var seconds = new NumericUpDown { Minimum = 2, Maximum = 300, Value = settings.PollSeconds, Width = 100 };
        AddField("Check for PDFs (seconds)", seconds, 5);
        var blank = new CheckBox { Text = "Omit blank duplex backs from proposed PDFs", Checked = settings.OmitBlankBacks, AutoSize = true };
        panel.Controls.Add(blank, 1, 6);
        var sql = new Button { Text = "WinRx SQL connection…", AutoSize = true };
        sql.Click += (_, _) =>
        {
            using var dialog = new WinRxConnectionWindow(dataDirectory);
            dialog.ShowDialog(this);
        };
        AddField("Database", sql, 7);
        var note = new Label { Text = "Live submission uses the WinRxBatchScan Incoming folder. Preview exports use the review folder.",
            AutoSize = true, Margin = new Padding(3, 9, 3, 9) };
        panel.Controls.Add(note, 0, 8);
        panel.SetColumnSpan(note, 3);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, FlowDirection = FlowDirection.RightToLeft };
        var save = new Button { Text = "Save settings", AutoSize = true };
        var cancel = new Button { Text = "Close", AutoSize = true, DialogResult = DialogResult.Cancel };
        buttons.Controls.AddRange([save, cancel]);
        panel.Controls.Add(buttons, 0, 9);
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
                var winRxPath = string.IsNullOrWhiteSpace(winRx.Text) ? "" : FullFolder(winRx.Text);
                if (!Directory.Exists(inputPath))
                    throw new DirectoryNotFoundException("Choose an existing batch scan input folder.");
                if (string.Equals(inputPath, reviewPath, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Choose a review export folder outside the input folder.");
                var updated = new ScanSettings(inputPath, reviewPath, winRxPath, (Layout)mode.SelectedIndex,
                    (int)seconds.Value, blank.Checked, string.IsNullOrWhiteSpace(batchScan.Text) ? null : FullFolder(batchScan.Text));
                if (updated.BatchScanIncoming is not null)
                    updated.ValidateBatchScanIncoming();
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

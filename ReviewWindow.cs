namespace ScanBridge;

internal sealed class ReviewWindow : Form
{
    private const string PharmAidWebsite = "https://www.pharmaid.ca/";
    private static readonly string AppName = $"ScanBridge {typeof(ReviewWindow).Assembly.GetName().Version!.ToString(3)}";
    private static readonly Color Aubergine = Color.FromArgb(30, 22, 37);
    private static readonly Color RichPlum = Color.FromArgb(73, 35, 79);
    private static readonly Color OffWhite = Color.FromArgb(245, 240, 247);
    private readonly QueueStore store;
    private readonly string dataDirectory;
    private readonly string settingsPath;
    private ScanSettings settings;
    private readonly System.Windows.Forms.Timer timer = new() { Interval = 2500 };
    private readonly ListBox batches = new() { Dock = DockStyle.Fill, HorizontalScrollbar = true };
    private readonly ComboBox queueFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 150,
        AccessibleName = "Batch queue filter" };
    private readonly Label queueCount = new() { AutoSize = true, Margin = new Padding(8, 6, 0, 0) };
    private readonly ListBox pages = new() { Dock = DockStyle.Fill };
    private readonly ListBox documents = new() { Dock = DockStyle.Fill };
    private readonly ListBox audit = new() { Dock = DockStyle.Fill };
    private readonly PictureBox preview = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom,
        BackColor = OffWhite };
    private readonly Label status = new() { AutoSize = true, Padding = new Padding(8) };
    private readonly Label modeHeading = new()
    {
        AutoSize = true, Anchor = AnchorStyles.Left, Font = new Font("Segoe UI Semibold", 22),
        ForeColor = Aubergine, Margin = new Padding(8, 0, 0, 0)
    };
    private readonly TextBox details = new() { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill, ScrollBars = ScrollBars.Vertical };
    private readonly ComboBox layout = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
    private readonly Dictionary<string, (long Size, DateTime Modified)> seen = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, ((long Size, DateTime Modified) Signature, string Hash)> imported =
        new(StringComparer.OrdinalIgnoreCase);
    private HashSet<string> incomingHashes = new(StringComparer.Ordinal);
    private int incomingFileCount;
    private readonly List<Button> actions = [];
    private readonly Button submitButton;
    private readonly Button directFilingButton;
    private readonly Button confirmFilingButton;
    private readonly Button archiveButton;
    private readonly Button deleteButton;
    private bool busy;
    private bool refreshRequested;
    private bool exitRequested;
    private FormWindowState restoreState = FormWindowState.Normal;
    private long previewRevision;

    private sealed record BatchChoice(Batch Batch, bool ShowAttention)
    {
        public override string ToString() => ShowAttention
            ? $"#{Batch.Id}  {Batch.AttentionReason}  ·  {Batch.Name}"
            : $"#{Batch.Id}  {Batch.Name}  ·  {Batch.State}";
    }

    private sealed record PageChoice(Page Page)
    {
        public override string ToString() => $"Page {Page.Number}  ·  " + (Page.Exclusion is not null
            ? $"Excluded: {Page.Exclusion}" : Page.Barcodes.Length == 0 ? "No label" : string.Join(", ", Page.Barcodes));
    }

    private sealed record DocumentChoice(Document Document)
    {
        public override string ToString()
        {
            var links = Document.PatientLinks
                .Select(link => $"{link.Type} → patient PHN ending {link.Phn[^4..]}").ToList();
            if (Document.Destinations.Length > 0 && !Document.IsPatientDocumentOnly)
                links.Add(Document.Destinations.ReplaceLineEndings(", "));
            else
                links.AddRange(Document.OtherLabels);
            return $"Pages {string.Join(", ", Document.Pages)}  ·  " +
                (links.Count == 0 ? "No proposed link" : string.Join(", ", links));
        }
    }

    private Batch? Selected => (batches.SelectedItem as BatchChoice)?.Batch;

    public ReviewWindow(QueueStore store)
    {
        this.store = store;
        dataDirectory = Path.GetDirectoryName(store.Incoming)!;
        settingsPath = Path.Combine(dataDirectory, "scan-settings.json");
        settings = ScanSettings.Load(settingsPath, store.Incoming);
        timer.Interval = settings.PollSeconds * 1000;
        UpdateFilingMode();
        Font = new Font("Segoe UI", 10);
        Size = new Size(1250, 820);
        MinimumSize = new Size(1000, 670);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = OffWhite;
        using (var iconStream = OpenBrandAsset("ScanBridge.PharmAidIcon"))
        using (var embeddedIcon = new Icon(iconStream))
            Icon = (Icon)embeddedIcon.Clone();
        var windowIcon = Icon;

        var heading = CreateHeader();
        var toolbar = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(5) };
        layout.Items.AddRange(["Simplex", "Duplex", "First / last labels", "Manual"]);
        layout.SelectedIndex = (int)settings.Layout;
        toolbar.Controls.Add(new Label { Text = "Scan layout", AutoSize = true, Margin = new Padding(4, 8, 4, 0) });
        toolbar.Controls.Add(layout);
        toolbar.Controls.Add(Button("Import PDFs", Import));
        toolbar.Controls.Add(Button("Open Incoming folder", () => Run(() =>
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(settings.Incoming) { UseShellExecute = true });
        })));
        toolbar.Controls.Add(Button("Refresh", async () => await RefreshQueue()));
        toolbar.Controls.Add(ReviewButton("Retry failed scan", Retry));
        archiveButton = Button("Archive batch", ArchiveBatch);
        toolbar.Controls.Add(archiveButton);
        deleteButton = Button("Delete batch", DeleteBatch);
        toolbar.Controls.Add(deleteButton);
        toolbar.Controls.Add(Button("Audit log…", () => Run(() =>
        {
            using var window = new AuditWindow(store);
            window.ShowDialog(this);
        })));
        toolbar.Controls.Add(Button("Open PDF Storage", () => Run(() =>
        {
            var batchScan = settings.GetBatchScanStorage();
            if (!Directory.Exists(batchScan))
                throw new DirectoryNotFoundException($"The filed PDF folder is unavailable: {batchScan}");
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(batchScan) { UseShellExecute = true });
        })));
        toolbar.Controls.Add(Button("Settings…", () => Run(OpenSettings)));

        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 32));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 27));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 22));
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 19));
        left.Controls.Add(Section("Batch queue", CreateBatchQueue()), 0, 0);
        left.Controls.Add(Section("Scanned pages", pages), 0, 1);
        left.Controls.Add(Section("Proposed documents", documents), 0, 2);
        left.Controls.Add(Section("Review notes", details), 0, 3);

        var reviewActions = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Fill, MaximumSize = new Size(610, 0) };
        reviewActions.Controls.Add(ReviewButton("Correct labels", Correct));
        reviewActions.Controls.Add(ReviewButton("Exclude / restore", Exclude));
        reviewActions.Controls.Add(ReviewButton("Regroup pages", Regroup));
        reviewActions.Controls.Add(ReviewButton("Edit proposed links", EditLinks));
        reviewActions.Controls.Add(ReviewButton("Mark reviewed", MarkReviewed));
        reviewActions.Controls.Add(ReviewButton("Export proposed PDF", ExportDocument));
        reviewActions.Controls.Add(ReviewButton("Check Rx in WinRx", async () => await CheckPrescriptions()));
        submitButton = Button("Send to WinRxBatchScan…", async () => await SubmitBatch());
        directFilingButton = Button("File in WinRx", async () => await FileDirect());
        confirmFilingButton = Button("Confirm WinRx filing…", () => Run(ConfirmWinRxFiling));
        reviewActions.Controls.Add(submitButton);
        reviewActions.Controls.Add(directFilingButton);
        reviewActions.Controls.Add(confirmFilingButton);

        var right = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 80));
        right.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        right.Controls.Add(reviewActions, 0, 0);
        right.Controls.Add(preview, 0, 1);
        right.Controls.Add(Section("Audit history", audit), 0, 2);

        var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66));
        content.Controls.Add(left, 0, 0);
        content.Controls.Add(right, 1, 0);

        var shell = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(12) };
        shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        shell.Controls.Add(heading, 0, 0);
        shell.Controls.Add(toolbar, 0, 1);
        shell.Controls.Add(content, 0, 2);
        shell.Controls.Add(status, 0, 3);
        Controls.Add(shell);

        batches.SelectedIndexChanged += (_, _) => ShowBatch();
        pages.SelectedIndexChanged += async (_, _) => await ShowPage();
        timer.Tick += async (_, _) => await ProcessQueue();

        var trayMenu = new ContextMenuStrip();
        trayMenu.Items.Add("Open ScanBridge", null, (_, _) => RestoreFromTray());
        trayMenu.Items.Add("Exit ScanBridge", null, (_, _) => RequestExit());
        var trayIcon = new NotifyIcon { Icon = windowIcon, Text = AppName, ContextMenuStrip = trayMenu };
        trayIcon.MouseDoubleClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
                RestoreFromTray();
        };
        Shown += async (_, _) =>
        {
            trayIcon.Visible = true;
            await ProcessQueue();
        };
        Resize += (_, _) =>
        {
            if (WindowState == FormWindowState.Minimized)
                Hide();
            else
                restoreState = WindowState;
        };
        FormClosing += (_, e) =>
        {
            if (e.CloseReason == CloseReason.UserClosing && !exitRequested)
            {
                e.Cancel = true;
                Hide();
            }
        };
        Disposed += (_, _) =>
        {
            timer.Dispose();
            preview.Image?.Dispose();
            trayIcon.Dispose();
            trayMenu.Dispose();
            windowIcon.Dispose();
        };
        status.Text = $"Watching {settings.Incoming}";
        Reload();
        ShowBatch();
        timer.Start();
    }

    private void RestoreFromTray()
    {
        if (exitRequested)
            return;
        Show();
        WindowState = restoreState;
        Activate();
    }

    private Control CreateBatchQueue()
    {
        queueFilter.Items.AddRange(["All batches", "Needs attention", "In Incoming", "Archived"]);
        queueFilter.SelectedIndex = 0;
        queueFilter.SelectedIndexChanged += (_, _) => Reload();
        var filters = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, WrapContents = false };
        filters.Controls.AddRange([queueFilter, queueCount]);
        var queue = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        queue.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        queue.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        queue.Controls.Add(filters, 0, 0);
        queue.Controls.Add(batches, 0, 1);
        return queue;
    }

    private void RequestExit()
    {
        exitRequested = true;
        timer.Stop();
        if (busy)
        {
            status.Text = "ScanBridge will exit after the current import or scan finishes.";
            return;
        }
        Close();
    }

    private void OpenSettings()
    {
        if (busy)
        {
            status.Text = "Wait for the current scan to finish before changing settings.";
            return;
        }

        timer.Stop();
        try
        {
            using var dialog = new SettingsWindow(settings with { Layout = (Layout)layout.SelectedIndex },
                settingsPath, dataDirectory);
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;
            if (!string.Equals(settings.Incoming, dialog.Settings.Incoming, StringComparison.OrdinalIgnoreCase))
            {
                seen.Clear();
                imported.Clear();
                incomingHashes.Clear();
                incomingFileCount = 0;
            }
            settings = dialog.Settings;
            UpdateFilingMode();
            layout.SelectedIndex = (int)settings.Layout;
            timer.Interval = settings.PollSeconds * 1000;
            status.Text = $"Watching {settings.Incoming}";
            Reload();
            ShowBatch();
        }
        finally
        {
            if (!exitRequested && !IsDisposed)
                timer.Start();
        }
    }

    private void UpdateFilingMode()
    {
        var mode = settings.DirectWinRxFiling || settings.BatchScanFilingEnabled ? "WinRx filing" : "Scan review";
        Text = $"{AppName} — {mode}";
        modeHeading.Text = $"ScanBridge  /  {mode}";
    }

    private Control CreateHeader()
    {
        var attribution = new Label { Text = "Powered by PharmAid", AutoSize = true, ForeColor = Aubergine };
        var website = new LinkLabel
        {
            Text = "www.pharmaid.ca",
            AutoSize = true,
            LinkColor = RichPlum,
            ActiveLinkColor = Aubergine,
            AccessibleName = "Visit the PharmAid website"
        };
        website.LinkClicked += (_, _) => Run(() =>
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(PharmAidWebsite)
            {
                UseShellExecute = true
            }));
        var credits = new FlowLayoutPanel
        {
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Margin = new Padding(8, 0, 8, 0)
        };
        credits.Controls.AddRange([attribution, website]);

        using var logoStream = OpenBrandAsset("ScanBridge.PharmAidLogo");
        using var embeddedLogo = Image.FromStream(logoStream);
        var logoImage = new Bitmap(embeddedLogo);
        var logo = new PictureBox
        {
            Image = logoImage,
            Size = new Size(165, 53),
            SizeMode = PictureBoxSizeMode.Zoom,
            Anchor = AnchorStyles.Right,
            AccessibleName = "PharmAid logo",
            Margin = new Padding(0, 3, 8, 3)
        };
        logo.Disposed += (_, _) => logoImage.Dispose();

        var header = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.Controls.Add(modeHeading, 0, 0);
        header.Controls.Add(credits, 1, 0);
        header.Controls.Add(logo, 2, 0);
        return header;
    }

    private static Stream OpenBrandAsset(string name) =>
        typeof(ReviewWindow).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Missing application resource {name}.");

    private static GroupBox Section(string name, Control control)
    {
        var box = new GroupBox { Text = name, Dock = DockStyle.Fill, Padding = new Padding(8) };
        box.Controls.Add(control);
        return box;
    }

    private static Button Button(string label, Action click)
    {
        var button = new Button { Text = label, AutoSize = true, Padding = new Padding(4, 1, 4, 1) };
        button.Click += (_, _) => click();
        return button;
    }

    private Button ReviewButton(string label, Action click)
    {
        var button = Button(label, () => Run(click));
        actions.Add(button);
        return button;
    }

    private void Run(Action action)
    {
        try { action(); }
        catch (Exception error) { MessageBox.Show(this, error.Message, "ScanBridge"); }
    }

    private async void Import()
    {
        if (busy || exitRequested)
            return;
        using var dialog = new OpenFileDialog { Filter = "PDF documents|*.pdf", Multiselect = true };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        await ProcessQueue(dialog.FileNames);
    }

    private async Task RefreshQueue()
    {
        if (exitRequested)
            return;
        if (busy)
        {
            refreshRequested = true;
            status.Text = "Refresh will run after the current operation finishes.";
            return;
        }
        await ProcessQueue(refresh: true);
    }

    private async Task ProcessQueue(string[]? manual = null, bool refresh = false)
    {
        if (busy || exitRequested)
            return;
        busy = true;
        var scanLayout = (Layout)layout.SelectedIndex;
        var currentSettings = settings;
        var failures = new List<string>();
        try
        {
            var result = await Task.Run(async () =>
            {
                var paths = manual ?? IncomingFiles();
                foreach (var path in paths)
                {
                    try
                    {
                        var hash = store.Import(path);
                        if (manual is null)
                            imported[path] = (seen[path], hash);
                    }
                    catch (IOException error) when (manual is null &&
                        (error.HResult & 0xffff) is 32 or 33) { }
                    catch (Exception error) { failures.Add($"{Path.GetFileName(path)}: {error.Message}"); }
                }

                var all = store.Batches();
                var processed = false;
                var readBatches = all.Where(batch => batch.Review is not null).ToDictionary(batch => batch.Hash, batch => batch.Id);
                foreach (var batch in all.Where(batch => batch.State == "Queued").Reverse())
                {
                    Review review;
                    try { review = PdfScanner.Scan(store.Original(batch.Hash), scanLayout, currentSettings.OmitBlankBacks); }
                    catch (Exception error)
                    {
                        store.Save(batch, "Scan failed", null, $"Scan failed: {error.Message}", error.Message);
                        processed = true;
                        continue;
                    }

                    var blankBacks = review.Pages.Count(page => page.Exclusion == PdfScanner.BlankBackReason);
                    var action = $"Scanned using {scanLayout} layout";
                    if (blankBacks > 0)
                        action += $"; omitted {blankBacks} blank duplex backs";
                    store.Save(batch, "Needs review", review, action);
                    readBatches[batch.Hash] = batch.Id;
                    processed = true;
                    if (currentSettings.DirectWinRxFiling)
                        await TryAutoFileAsync(store, batch with { State = "Needs review", Review = review, Revision = batch.Revision + 1 }, currentSettings, dataDirectory);
                }

                var removed = 0;
                if (manual is null)
                {
                    foreach (var (path, source) in imported.ToArray())
                    {
                        if (!seen.TryGetValue(path, out var signature) || signature != source.Signature ||
                            !readBatches.TryGetValue(source.Hash, out var batchId))
                            continue;
                        try
                        {
                            var cleared = store.TryRemoveProcessedSource(path, source.Hash);
                            imported.Remove(path);
                            seen.Remove(path);
                            if (cleared)
                            {
                                removed++;
                                store.RecordEvent(batchId, "Removed the source from Incoming after verifying the archived copy");
                            }
                        }
                        catch (Exception error) { failures.Add($"{Path.GetFileName(path)}: {error.Message}"); }
                    }
                }

                var present = imported.Where(entry => seen.GetValueOrDefault(entry.Key) == entry.Value.Signature)
                    .Select(entry => entry.Value.Hash).ToHashSet(StringComparer.Ordinal);
                return (Changed: paths.Length > 0 || processed || removed > 0, Count: seen.Count, Present: present, Removed: removed);
            });
            var incomingChanged = incomingFileCount != result.Count || !incomingHashes.SetEquals(result.Present);
            incomingFileCount = result.Count;
            incomingHashes = result.Present;
            if (result.Changed || incomingChanged || refresh)
                Reload();
            if (refresh || result.Removed > 0)
                ShowBatchAudit(Selected?.Id);
            if (failures.Count > 0)
                status.Text = string.Join("  •  ", failures);
            else if (result.Changed && manual is not null)
                status.Text = "Import complete. Select a batch to review its results.";
            else if (refresh || result.Removed > 0)
                status.Text = $"Incoming: {incomingFileCount} PDF(s). Cleared after scanning: {result.Removed}.";
        }
        catch (Exception error)
        {
            status.Text = error.Message;
        }
        finally
        {
            FinishWork();
        }
    }

    private void FinishWork()
    {
        busy = false;
        if (IsDisposed)
            return;
        if (exitRequested)
            Close();
        else if (refreshRequested)
        {
            refreshRequested = false;
            BeginInvoke(new Action(async () => await RefreshQueue()));
        }
    }

    private string[] IncomingFiles()
    {
        var files = Directory.EnumerateFiles(settings.Incoming, "*.pdf").ToArray();
        var present = new HashSet<string>(files, StringComparer.OrdinalIgnoreCase);
        foreach (var path in seen.Keys.Where(path => !present.Contains(path)).ToArray())
        {
            seen.Remove(path);
            imported.Remove(path);
        }
        var ready = new List<string>();
        foreach (var path in files)
        {
            var file = new FileInfo(path);
            if (!file.Exists)
                continue;
            var signature = (file.Length, file.LastWriteTimeUtc);
            if (seen.TryGetValue(path, out var previous) && previous == signature &&
                (!imported.TryGetValue(path, out var copied) || copied.Signature != signature))
                ready.Add(path);
            seen[path] = signature;
        }
        return ready.ToArray();
    }

    private void Reload(long? id = null)
    {
        id ??= Selected?.Id;
        var all = store.Batches();
        var attention = all.Where(batch => batch.AttentionReason is not null).ToList();
        var filterAttention = queueFilter.SelectedIndex == 1;
        var filterIncoming = queueFilter.SelectedIndex == 2;
        var filterArchived = queueFilter.SelectedIndex == 3;
        var visible = filterAttention ? attention : filterIncoming
            ? all.Where(batch => incomingHashes.Contains(batch.Hash)).ToList()
            : filterArchived ? all.Where(batch => batch.State == QueueStore.Archived).ToList()
            : all.Where(batch => batch.State != QueueStore.Archived).ToList();
        queueCount.Text = filterAttention ? $"{attention.Count} of {all.Count}" :
            filterIncoming ? $"{incomingFileCount} PDF(s) in folder" :
            filterArchived ? $"{visible.Count} archived" : $"{attention.Count} need attention";
        if (batches.Items.Cast<BatchChoice>().Select(item => (item.Batch.Id, item.Batch.Revision, item.ShowAttention))
            .SequenceEqual(visible.Select(batch => (batch.Id, batch.Revision, filterAttention))))
            return;
        batches.DataSource = visible.Select(batch => new BatchChoice(batch, filterAttention)).ToList();
        var match = visible.FindIndex(batch => batch.Id == id);
        if (match >= 0)
            batches.SelectedIndex = match;
        ShowBatch();
    }

    private void ShowBatch()
    {
        var batch = Selected;
        var review = batch?.Review;
        pages.DataSource = review?.Pages.Select(page => new PageChoice(page)).ToList();
        documents.DataSource = review?.Documents.Select(document => new DocumentChoice(document)).ToList();
        ShowBatchAudit(batch?.Id);
        details.Text = batch?.State switch
        {
            QueueStore.HandoffPending or QueueStore.HandoffSubmitted or QueueStore.DirectPending or QueueStore.DirectFiled =>
                batch.Error ?? batch.AttentionReason,
            _ => batch?.Error ?? (review is null ? "" : review.Issues.Length == 0
                ? "No automatic grouping issues. Confirm the pages and proposed links."
                : string.Join(Environment.NewLine, review.Issues))
        };
        actions[0].Enabled = batch?.State == "Scan failed";
        var editable = batch?.State is "Needs review" or "Reviewed";
        foreach (var button in actions.Skip(1).Take(5))
            button.Enabled = editable && review is not null;
        foreach (var button in actions.Skip(6))
            button.Enabled = review is not null;
        submitButton.Enabled = editable && review is not null && settings.BatchScanFilingEnabled;
        submitButton.Visible = settings.BatchScanFilingEnabled;
        directFilingButton.Visible = settings.DirectWinRxFiling;
        directFilingButton.Enabled = settings.DirectWinRxFiling && batch?.State is "Needs review" or "Reviewed" or QueueStore.DirectPending;
        confirmFilingButton.Enabled = batch?.State is QueueStore.HandoffPending or QueueStore.HandoffSubmitted or QueueStore.DirectFiled;
        var canManage = batch is not null && !busy;
        archiveButton.Enabled = canManage && batch!.State != QueueStore.Archived;
        deleteButton.Enabled = canManage;
        if (review is null)
            ClearPreview();
    }

    private void ShowBatchAudit(long? id)
    {
        audit.DataSource = id is null ? null : store.History(id.Value)
            .Select(entry => $"{entry.Time:g}  {entry.Actor} • {entry.Action}").ToList();
    }

    private async Task SubmitBatch()
    {
        if (busy || exitRequested || Selected is not { } batch)
            return;
        busy = true;
        try
        {
            if (!QueueStore.IsFreshScanName(batch.Name))
                throw new InvalidOperationException("Choose the fresh scanner PDF. This filename matches a WinRxBatchScan output.");
            if (batch.Review?.Documents.Any(document => document.ProposedLabels.Length > 0) != true)
                throw new InvalidOperationException("Choose a batch with at least one readable barcode.");
            var folder = settings.ValidateBatchScanIncoming();
            if (MessageBox.Show(this,
                $"Send the original scanner PDF to this live WinRxBatchScan folder?\n\n{folder}\n\n" +
                "WinRxBatchScan processes the original pages using its own scan mode and duplicate setting. " +
                "Use Append to retain existing attachments. An odd-page PDF sent in duplex mode goes to OddPagesDuplexBatchFiles.",
                "Send to WinRxBatchScan", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                return;

            if (exitRequested)
                return;
            status.Text = "Submitting PDF to WinRxBatchScan…";
            var currentSettings = settings;
            var name = await Task.Run(() => store.SubmitToBatchScan(batch, currentSettings));
            if (!IsDisposed)
                status.Text = $"Submitted {name}. Check WinRxBatchScan and open the resulting attachment in WinRx.";
        }
        catch (Exception error)
        {
            if (!IsDisposed)
                status.Text = error.Message;
        }
        finally
        {
            if (!IsDisposed && !exitRequested)
                Reload(batch.Id);
            FinishWork();
        }
    }

    private void ConfirmWinRxFiling()
    {
        if (Selected is not { State: QueueStore.HandoffPending or QueueStore.HandoffSubmitted or QueueStore.DirectFiled } batch)
            return;
        if (MessageBox.Show(this,
            "Mark this batch as filed only after every expected attachment opens in WinRx under its intended patient or prescription.",
            "Confirm WinRx filing", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
            return;
        Save(batch, batch.Review!, "Staff confirmed the attachments open in WinRx", QueueStore.HandoffConfirmed);
        status.Text = "WinRx filing confirmed by staff.";
    }

    private async Task FileDirect()
    {
        if (busy || exitRequested || !settings.DirectWinRxFiling ||
            Selected is not { State: "Needs review" or "Reviewed" or QueueStore.DirectPending, Review: { } review } batch)
            return;

        busy = true;
        Batch? pending = null;
        try
        {
            if (batch.State == "Needs review")
            {
                if (review.Issues.Contains(Review.UnpairedDuplexPage) ||
                    review.Issues.Any(issue => issue.Contains("matching first/last label pair", StringComparison.Ordinal) ||
                        issue.Contains("lack matching boundary labels", StringComparison.Ordinal) ||
                        issue.Contains("final group lacks a closing label", StringComparison.Ordinal)))
                    throw new InvalidOperationException("Review and correct the page grouping before filing.");
                var docs = review.Documents.Select(document => document.IsPatientDocumentOnly || document.Destinations.Length > 0
                    ? document : document with { Destinations = string.Join(Environment.NewLine, document.SuggestedRxDestinations()) }).ToArray();
                var missing = docs.FirstOrDefault(document => !document.IsPatientDocumentOnly && document.Destinations.Length == 0);
                if (missing is not null)
                    throw new InvalidOperationException($"Pages {string.Join(", ", missing.Pages)} have no readable barcode. Use Edit proposed links to enter the Rx number manually.");
                if (review.Documents.Any(document => document.PatientLinks.Select(link => link.Phn).Distinct().Skip(1).Any()))
                    throw new InvalidOperationException("A proposed document has multiple patient PHNs. Use Edit proposed links to correct before filing.");
                review = UpdateReview(review, review.Pages, docs);
                store.Save(batch, "Reviewed", review, "Confirmed proposed links");
                batch = batch with { State = "Reviewed", Review = review, Revision = batch.Revision + 1 };
            }

            var profile = WinRxSqlSettings.Load(Path.Combine(dataDirectory, "winrx-sql.dat"))
                ?? throw new InvalidOperationException("Save a working WinRx SQL connection in Settings first.");
            if (string.IsNullOrWhiteSpace(settings.PdfStorage))
                throw new InvalidOperationException("Set PDF Storage to your WinRx PDF root in Settings.");
            settings.ValidatePdfStorageSeparation();
            var root = ScanSettings.NormalizeStorageRoot(Path.GetFullPath(settings.PdfStorage));
            if (!Directory.Exists(root))
                throw new DirectoryNotFoundException("The configured PDF Storage root is unavailable.");

            var intent = review.Filing ?? new FilingIntent(root, profile.Server.Trim(), profile.Database.Trim(),
                DateTime.Now.ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture));
            if (!string.Equals(intent.Root, root, StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(intent.Server, profile.Server.Trim(), StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(intent.Database, profile.Database.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Restore the original PDF Storage and SQL destination before retrying this batch.");

            var documents = DirectWinRxFiling.Plan(batch, review, intent);
            var existingFileWarning = QueueStore.IsFreshScanName(batch.Name) ? "" :
                "\n\nThis filename resembles a WinRx export. Check the intended attachments are missing before continuing.";
            if (MessageBox.Show(this, $"File {documents.Length} reviewed PDF(s) in WinRx for " +
                $"{documents.Sum(document => document.Links.Length)} destination(s)?\n\n" +
                $"PDF storage: {root}\nDatabase: {intent.Server} / {intent.Database}{existingFileWarning}",
                "File reviewed batch in WinRx", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK ||
                exitRequested)
                return;

            review = review with { Filing = intent };
            using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(3));
            if (batch.State == "Reviewed")
            {
                status.Text = "Verifying reviewed destinations in WinRx…";
                await DirectWinRxFiling.PreflightAsync(profile, documents, timeout.Token);
                if (exitRequested)
                    return;
                store.Save(batch, QueueStore.DirectPending, review, "Started direct WinRx filing");
                pending = batch with { State = QueueStore.DirectPending, Review = review, Revision = batch.Revision + 1 };
            }
            else
            {
                pending = batch;
                store.RecordEvent(batch.Id, "Retried direct WinRx filing");
            }
            status.Text = "Filing reviewed PDFs and verifying WinRx links…";
            await Task.Run(() => DirectWinRxFiling.FileAsync(store, batch, intent, documents, profile, timeout.Token));
            store.Save(pending, QueueStore.DirectFiled, review,
                $"Read back {documents.Sum(document => document.Links.Length)} WinRx attachment link(s) and their PDFs");
            var filed = pending with { State = QueueStore.DirectFiled, Revision = pending.Revision + 1 };
            store.Save(filed, QueueStore.HandoffConfirmed, review, "WinRx filing confirmed");
            if (!IsDisposed)
                status.Text = "Filed and confirmed in WinRx.";
        }
        catch (Exception error)
        {
            var message = error.Message;
            if (pending is not null)
            {
                try { store.Save(pending, QueueStore.DirectPending, review, "Direct WinRx filing needs verification", message); }
                catch (Exception auditError) { message += $" Audit update failed: {auditError.Message}"; }
            }
            if (!IsDisposed)
                status.Text = message;
        }
        finally
        {
            if (!IsDisposed && !exitRequested)
                Reload(batch.Id);
            FinishWork();
        }
    }

    private void ClearPreview()
    {
        previewRevision++;
        var old = preview.Image;
        preview.Image = null;
        old?.Dispose();
    }

    private async Task ShowPage()
    {
        ClearPreview();
        if (Selected is not { } batch || pages.SelectedItem is not PageChoice choice)
            return;
        var revision = previewRevision;
        try
        {
            var rendered = await Task.Run(() => PdfScanner.Preview(store.Original(batch.Hash), choice.Page.Number));
            if (revision != previewRevision || IsDisposed || Disposing)
                rendered.Dispose();
            else
                preview.Image = rendered;
        }
        catch (Exception error)
        {
            if (revision == previewRevision)
                status.Text = $"Preview failed: {error.Message}";
        }
    }

    private void Retry()
    {
        if (Selected is not { State: "Scan failed" } batch)
            return;
        store.Save(batch, "Queued", null, "Queued a scan retry");
        Reload(batch.Id);
    }

    private void ArchiveBatch()
    {
        if (Selected is not { } batch || batch.State == QueueStore.Archived)
            return;
        store.Save(batch, QueueStore.Archived, batch.Review, "Archived by staff");
        Reload(null);
    }

    private void DeleteBatch()
    {
        if (Selected is not { } batch)
            return;
        if (MessageBox.Show(this, $"Remove \"{batch.Name}\" from the queue?\n\nThis only removes it from ScanBridge. The original PDF is not deleted.",
            "Delete batch", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
            return;
        store.DeleteBatch(batch);
        Reload(null);
    }

    private void Save(Batch batch, Review review, string action, string state = "Needs review")
    {
        store.Save(batch, state, review, action);
        Reload(batch.Id);
    }

    private static Document BuildDocument(int[] numbers, Page[] source, Document? existing = null)
    {
        var labels = numbers.SelectMany(number => source[number - 1].Barcodes).Distinct().ToArray();
        var preserveLinks = existing is not null && numbers.SequenceEqual(existing.Pages) &&
            new HashSet<string>(labels, StringComparer.Ordinal).SetEquals(existing.ProposedLabels);
        return new Document(numbers, labels, preserveLinks ? existing!.Destinations : "");
    }

    private void Correct()
    {
        if (Selected is not { Review: { } review } batch || pages.SelectedItem is not PageChoice choice)
            return;
        var page = choice.Page;
        var value = Prompt("Correct labels", "Enter one barcode label per line.", string.Join(Environment.NewLine, page.Barcodes));
        if (value is null)
            return;
        var updated = review.Pages.Select(item => item.Number == page.Number ? item with { Barcodes = Lines(value) } : item).ToArray();
        var docs = review.Documents.Select(document => BuildDocument(document.Pages, updated, document)).ToArray();
        Save(batch, UpdateReview(review, updated, docs), $"Corrected labels on page {page.Number}");
    }

    private void Exclude()
    {
        if (Selected is not { Review: { } review } batch || pages.SelectedItem is not PageChoice choice)
            return;
        var page = choice.Page;
        var reason = page.Exclusion is null ? Prompt("Exclude page", "Record the reason for excluding this page.", "") : null;
        if (page.Exclusion is null && string.IsNullOrWhiteSpace(reason))
            return;
        var updated = review.Pages.Select(item => item.Number == page.Number ? item with { Exclusion = reason?.Trim() } : item).ToArray();
        var docs = new List<Document>();
        foreach (var document in review.Documents)
        {
            var numbers = document.Pages.Where(number => number != page.Number).ToArray();
            if (numbers.Length > 0)
                docs.Add(BuildDocument(numbers, updated, document));
        }
        if (page.Exclusion is not null)
            docs.Add(BuildDocument([page.Number], updated));
        Save(batch, UpdateReview(review, updated, docs.ToArray()),
            reason is null ? $"Restored page {page.Number}" : $"Excluded page {page.Number}: {reason.Trim()}");
    }

    private void Regroup()
    {
        if (Selected is not { Review: { } review } batch)
            return;
        var value = Prompt("Regroup pages", "Enter one document per line. Use commas between page numbers in scan order.",
            string.Join(Environment.NewLine, review.Documents.Select(document => string.Join(", ", document.Pages))));
        if (value is null)
            return;
        var groups = Lines(value, distinct: false).Select(line => line.Split(',').Select(token =>
            int.TryParse(token, out var number) ? number : 0).ToArray()).ToArray();
        var expected = review.Pages.Where(page => page.Exclusion is null).Select(page => page.Number);
        if (!groups.SelectMany(group => group).Order().SequenceEqual(expected))
            throw new InvalidOperationException("Include each active page exactly once. Leave excluded pages out.");

        var docs = groups.Select(numbers => BuildDocument(numbers, review.Pages,
            review.Documents.FirstOrDefault(document => document.Pages.SequenceEqual(numbers)))).ToArray();
        Save(batch, UpdateReview(review, review.Pages, docs, regrouped: true), "Saved manual page grouping");
    }

    private void EditLinks()
    {
        if (Selected is not { Review: { } review } batch || documents.SelectedItem is not DocumentChoice choice)
            return;
        var document = choice.Document;
        if (document.IsPatientDocumentOnly)
        {
            status.Text = "This is a patient document. Use Correct labels to edit its document type or PHN.";
            return;
        }
        var value = Prompt("Edit proposed links",
            "Use one link per line, for example A, 12345. Check the location and Rx number against the scan.",
            document.Destinations.Length > 0 ? document.Destinations :
                string.Join(Environment.NewLine, document.SuggestedRxDestinations()));
        if (value is null)
            return;
        var links = Lines(value).Select(line => line.Split(',', StringSplitOptions.TrimEntries)).ToArray();
        if (links.Any(link => link.Length != 2 || link[0].Length != 1 ||
            PrescriptionLabel.Parse($"R{link[1]}{link[0].ToUpperInvariant()}") is null))
            throw new InvalidOperationException("Enter one location letter and Rx number per line, for example A, 12345.");
        var edited = document with { Destinations = string.Join(Environment.NewLine,
            links.Select(link => $"{link[0].ToUpperInvariant()}, {link[1]}").Distinct(StringComparer.Ordinal)) };
        var docs = review.Documents.Select(item => ReferenceEquals(item, document) ? edited : item).ToArray();
        Save(batch, UpdateReview(review, review.Pages, docs), $"Edited proposed links for pages {string.Join(", ", document.Pages)}");
    }

    private static Review UpdateReview(Review review, Page[] source, Document[] docs, bool regrouped = false)
    {
        var issues = regrouped ? new List<string>() : review.Issues.Where(issue =>
            !issue.EndsWith("have no readable label.") && !issue.EndsWith("have multiple labels. Confirm the intended links.")).ToList();
        foreach (var document in docs)
        {
            var numbers = string.Join(", ", document.Pages);
            if (document.ProposedLabels.Length == 0 && document.Destinations.Length == 0)
                issues.Add($"Pages {numbers} have no readable label.");
            if (document.LabelPayloads.Length > 1 && document.Destinations.Length == 0)
                issues.Add($"Pages {numbers} have multiple labels. Confirm the intended links.");
        }
        return new Review(source, docs, issues.ToArray());
    }

    private void MarkReviewed()
    {
        if (Selected is not { Review: { } review, State: "Needs review" } batch)
            return;
        if (review.Issues.Contains(Review.UnpairedDuplexPage))
            throw new InvalidOperationException("The duplex batch has an unpaired final page. Rescan the complete batch or use Regroup pages to confirm which pages belong in each document.");
        if (review.Issues.Any(issue => issue.Contains("matching first/last label pair", StringComparison.Ordinal) ||
            issue.Contains("lack matching boundary labels", StringComparison.Ordinal) ||
            issue.Contains("final group lacks a closing label", StringComparison.Ordinal)))
            throw new InvalidOperationException("Review the first/last page boundaries and save the corrected page grouping before marking the batch reviewed.");
        var docs = review.Documents.Select(document => document.IsPatientDocumentOnly || document.Destinations.Length > 0
            ? document : document with { Destinations = string.Join(Environment.NewLine, document.SuggestedRxDestinations()) }).ToArray();
        var missing = docs.FirstOrDefault(document => !document.IsPatientDocumentOnly && document.Destinations.Length == 0);
        if (missing is not null)
            throw new InvalidOperationException($"Select pages {string.Join(", ", missing.Pages)} in Proposed documents and click Edit proposed links. Enter the location letter and Rx number, for example A, 12345.");
        if (review.Documents.Any(document => document.PatientLinks.Select(link => link.Phn).Distinct().Skip(1).Any()))
            throw new InvalidOperationException("A proposed document has multiple patient PHNs. Confirm the correct label and page grouping first.");
        var summary = docs.Select(document =>
        {
            var destinations = document.PatientLinks.Select(link => $"{link.Type} patient PHN ending {link.Phn[^4..]}").ToList();
            if (!document.IsPatientDocumentOnly)
                destinations.AddRange(Lines(document.Destinations).Select(line => $"Rx link {line}"));
            return $"Pages {string.Join(", ", document.Pages)}: {string.Join("  |  ", destinations)}";
        });
        if (docs.Length > 0 && Prompt("Confirm proposed links",
            "Check each location, Rx number, or patient barcode against the original scan before confirming.",
            string.Join(Environment.NewLine, summary), readOnly: true) is null)
            return;
        Save(batch, UpdateReview(review, review.Pages, docs), "Confirmed proposed links and marked batch reviewed", "Reviewed");
    }

    private void ExportDocument()
    {
        if (Selected is not { } batch || documents.SelectedItem is not DocumentChoice { Document: var document })
            return;

        var folder = Path.GetFullPath(settings.ReviewFolder);
        settings.ValidatePdfStorageSeparation();
        Directory.CreateDirectory(folder);
        var filename = $"ScanBridge_{batch.Id:D7}_R{batch.Revision}_P{document.Pages[0]:D3}.pdf";
        var path = Path.Combine(folder, filename);
        if (File.Exists(path))
        {
            status.Text = $"Already exported to {path}";
            return;
        }
        PdfScanner.Export(store.Original(batch.Hash), document.Pages, path);
        store.RecordEvent(batch.Id, $"Exported proposed PDF {filename} (pages {string.Join(", ", document.Pages)})");
        ShowBatchAudit(batch.Id);
        status.Text = $"Exported {path}";
    }

    private async Task CheckPrescriptions()
    {
        if (documents.SelectedItem is not DocumentChoice { Document: var document })
            return;
        var labels = document.OtherLabels;
        if (labels.Length == 0)
        {
            status.Text = document.IsPatientDocumentOnly
                ? "This barcode links to a patient document. Confirm the PHN during review."
                : "Select a document with a prescription barcode.";
            return;
        }

        status.Text = "Checking prescription numbers in WinRx…";
        try
        {
            var profile = WinRxSqlSettings.Load(Path.Combine(dataDirectory, "winrx-sql.dat"));
            if (profile is null)
            {
                status.Text = "Save a connection in Settings → WinRx SQL connection first.";
                return;
            }
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
            var results = await profile.CheckPrescriptionsAsync(labels, timeout.Token);
            if (!IsDisposed)
            {
                status.Text = "Read-only WinRx check complete.";
                MessageBox.Show(this, string.Join(Environment.NewLine, results), "WinRx prescription check");
            }
        }
        catch (Exception error)
        {
            if (!IsDisposed)
            {
                status.Text = error is Microsoft.Data.SqlClient.SqlException sql
                    ? $"WinRx lookup failed (SQL error {sql.Number}). Check the connection and read permissions for dbo.RX."
                    : "WinRx lookup could not complete. Check the saved connection settings.";
            }
        }
    }

    private static Review? TryBuildAutoReview(Review review)
    {
        if (review.Issues.Length > 0)
            return null;
        var docs = new Document[review.Documents.Length];
        for (var i = 0; i < review.Documents.Length; i++)
        {
            var document = review.Documents[i];
            if (document.PatientLinks.Select(link => link.Phn).Distinct().Skip(1).Any())
                return null;
            if (!document.IsPatientDocumentOnly && document.Destinations.Length == 0)
            {
                var suggested = document.SuggestedRxDestinations();
                if (suggested.Length == 0)
                    return null;
                document = document with { Destinations = string.Join(Environment.NewLine, suggested) };
            }
            docs[i] = document;
        }
        return review with { Documents = docs };
    }

    private static async Task TryAutoFileAsync(QueueStore store, Batch batch, ScanSettings settings, string dataDirectory)
    {
        var autoReview = TryBuildAutoReview(batch.Review!);
        if (autoReview is null)
            return;
        var profile = WinRxSqlSettings.Load(Path.Combine(dataDirectory, "winrx-sql.dat"));
        if (profile is null || string.IsNullOrWhiteSpace(settings.PdfStorage))
            return;
        var root = ScanSettings.NormalizeStorageRoot(Path.GetFullPath(settings.PdfStorage));
        if (!Directory.Exists(root))
            return;
        var intent = new FilingIntent(root, profile.Server.Trim(), profile.Database.Trim(),
            DateTime.Now.ToString("yyyy-MM", System.Globalization.CultureInfo.InvariantCulture));
        FilingDocument[] documents;
        try { documents = DirectWinRxFiling.Plan(batch, autoReview, intent); }
        catch { return; }
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        Batch? pending = null;
        try
        {
            await DirectWinRxFiling.PreflightAsync(profile, documents, timeout.Token);
            var reviewWithIntent = autoReview with { Filing = intent };
            store.Save(batch, QueueStore.DirectPending, reviewWithIntent, "Auto-filing started");
            pending = batch with { State = QueueStore.DirectPending, Review = reviewWithIntent, Revision = batch.Revision + 1 };
            await DirectWinRxFiling.FileAsync(store, pending, intent, documents, profile, timeout.Token);
            store.Save(pending, QueueStore.DirectFiled, reviewWithIntent,
                $"Auto-filed {documents.Sum(d => d.Links.Length)} WinRx attachment(s)");
            var filed = pending with { State = QueueStore.DirectFiled, Revision = pending.Revision + 1 };
            store.Save(filed, QueueStore.HandoffConfirmed, reviewWithIntent, "WinRx filing confirmed");
        }
        catch (Exception error)
        {
            if (pending is not null)
                try { store.Save(pending, QueueStore.DirectPending, pending.Review!, "Auto-filing needs verification", error.Message); }
                catch { }
        }
    }

    private static string[] Lines(string value, bool distinct = true)
    {
        var lines = value.ReplaceLineEndings("\n").Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        return distinct ? lines.Distinct().ToArray() : lines;
    }

    private string? Prompt(string title, string instruction, string initial, bool readOnly = false)
    {
        using var dialog = new Form { Text = title, StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(545, 320), MinimizeBox = false, MaximizeBox = false, Font = Font };
        var text = new TextBox { Text = initial, Multiline = true, ReadOnly = readOnly,
            ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };
        var label = new Label { Text = instruction, Height = 48, Dock = DockStyle.Top };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, FlowDirection = FlowDirection.RightToLeft };
        var save = new Button { Text = readOnly ? "Confirm" : "Save", DialogResult = DialogResult.OK, AutoSize = true };
        var cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel, AutoSize = true };
        buttons.Controls.AddRange([save, cancel]);
        dialog.Controls.Add(text);
        dialog.Controls.Add(label);
        dialog.Controls.Add(buttons);
        dialog.AcceptButton = save;
        dialog.CancelButton = cancel;
        dialog.ActiveControl = text;
        return dialog.ShowDialog(this) == DialogResult.OK ? text.Text : null;
    }
}

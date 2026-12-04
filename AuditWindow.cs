namespace ScanBridge;

internal sealed class AuditWindow : Form
{
    private const int PageSize = 200;
    private readonly QueueStore store;
    private readonly TextBox search = new() { PlaceholderText = "Search by batch number, Windows user, or event", Width = 380 };
    private readonly Label status = new() { AutoSize = true, Padding = new Padding(4) };
    private readonly Button older = new() { Text = "Older entries", AutoSize = true };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AllowUserToResizeRows = false,
        RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells,
        BackgroundColor = SystemColors.Window
    };
    private long? olderCursor;
    private string activeSearch = "";

    public AuditWindow(QueueStore store)
    {
        this.store = store;
        Text = "ScanBridge Audit Log";
        Font = new Font("Segoe UI", 10);
        Size = new Size(1050, 650);
        MinimumSize = new Size(760, 400);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;

        var find = new Button { Text = "Search", AutoSize = true };
        find.Click += (_, _) => RefreshPage();
        var latest = new Button { Text = "Refresh latest", AutoSize = true };
        latest.Click += (_, _) => RefreshPage();
        older.Click += (_, _) => LoadPage(olderCursor);

        var toolbar = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        search.AccessibleName = "Search audit log";
        toolbar.Controls.AddRange([search, find, latest, older]);

        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date and time", Width = 190 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Batch", Width = 68 });
        grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Windows user", Width = 140 });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Event", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
        });

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(12) };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        layout.Controls.Add(status, 0, 2);
        Controls.Add(layout);
        AcceptButton = find;
        RefreshPage();
    }

    private void RefreshPage()
    {
        activeSearch = search.Text.Trim();
        LoadPage(null);
    }

    private void LoadPage(long? beforeId)
    {
        try
        {
            var events = store.ReadAuditLog(activeSearch, beforeId, PageSize + 1);
            grid.Rows.Clear();
            foreach (var entry in events.Take(PageSize))
                grid.Rows.Add(entry.Time.ToString("yyyy-MM-dd HH:mm:ss"), $"#{entry.BatchId}", entry.Actor, entry.Action);
            olderCursor = events.Count > PageSize ? events[PageSize - 1].Id : null;
            older.Enabled = olderCursor.HasValue;
            status.Text = grid.Rows.Count == 0 ? "No matching audit events." :
                $"Showing {grid.Rows.Count} event(s). Times are local to this computer.";
        }
        catch (Exception error)
        {
            status.Text = $"Could not read the audit log: {error.Message}";
        }
    }
}

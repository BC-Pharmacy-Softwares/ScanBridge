namespace ScanBridge;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var instance = new Mutex(true, @"Local\ScanBridge.Preview", out var first);
        if (!first)
        {
            MessageBox.Show("ScanBridge is already open in this Windows session.", "ScanBridge");
            return;
        }

        try
        {
            var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ScanBridge");
            Application.Run(new ReviewWindow(new QueueStore(root)));
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "ScanBridge", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

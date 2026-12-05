using System;
using System.Windows.Forms;

namespace WinRxBatchScan;

internal sealed class Program
{
	private Program()
	{
	}

	[STAThread]
	internal static void Main()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(false);
		Application.Run((Form)(object)new MainForm());
	}
}

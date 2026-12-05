using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using Microsoft.VisualBasic.CompilerServices;
using WinRxBatchScan.My;

namespace WinRxBatchScan;

[StandardModule]
internal sealed class CheckForUpdates
{
	private static XmlDocument monitor = new XmlDocument();

	private static WebClient myWebClient = new WebClient();

	public static async Task UpdateWinRx()
	{
		if (File.Exists("\\winrx\\WinRxBatchScanInstall.exe"))
		{
			File.Delete("\\winrx\\WinRxBatchScanInstall.exe");
		}
		Task latestXML = GetLatestXML();
		if (await Task.WhenAny(new Task[1] { latestXML }) == latestXML)
		{
			if (IsNewUpdateAvailable())
			{
				subs.isUpdateAvailable = true;
				((Control)MyProject.Forms.MainForm.lblUpdate).Visible = true;
				((ButtonBase)MyProject.Forms.MainForm.btnUpdate).Text = "Check For Updates";
				((Control)MyProject.Forms.MainForm.btnUpdate).Enabled = true;
			}
			else
			{
				subs.isUpdateAvailable = false;
				MyProject.Forms.MainForm.lblUpdate.Text = "WinRxBatchScan is up to date (v1.6.12)";
			}
		}
		((Control)MyProject.Forms.MainForm.btnUpdate).Enabled = true;
	}

	private static async Task GetLatestXML()
	{
		string uriString = "https://helpcomputersoftware.com/files/UpdateMonitor.xml";
		string fileName = "\\winrx\\UpdateMonitor.xml";
		await myWebClient.DownloadFileTaskAsync(new Uri(uriString), fileName);
	}

	private static bool IsNewUpdateAvailable()
	{
		monitor.Load("\\winrx\\UpdateMonitor.xml");
		string innerText = monitor.SelectSingleNode("//currentWinRxBatchScanVersion/major").InnerText;
		int.TryParse(innerText, out var result);
		innerText = monitor.SelectSingleNode("//currentWinRxBatchScanVersion/minor").InnerText;
		int.TryParse(innerText, out var result2);
		innerText = monitor.SelectSingleNode("//currentWinRxBatchScanVersion/build").InnerText;
		int.TryParse(innerText, out var result3);
		MyProject.Forms.MainForm.lblUpdate.Text = "Update available at \rhelpcomputersoftware.com \rversion " + result + "." + result2 + "." + result3;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(executingAssembly.Location);
		int fileMajorPart = versionInfo.FileMajorPart;
		int fileMinorPart = versionInfo.FileMinorPart;
		int fileBuildPart = versionInfo.FileBuildPart;
		return result != fileMajorPart || result2 != fileMinorPart || result3 != fileBuildPart;
	}

	private static async Task DownloadNewVersionFiles()
	{
		string innerText = monitor.SelectSingleNode("//winRxBatchScanInstall").InnerText;
		await myWebClient.DownloadFileTaskAsync(new Uri(innerText), "\\winrx\\WinRxBatchScanInstall.exe");
	}
}

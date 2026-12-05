using System;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using LogicNP.CryptoLicensing;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WinRxBatchScan.My;

namespace WinRxBatchScan;

[StandardModule]
internal sealed class CheckOnlineKeycode
{
	private static XmlDocument monitor = new XmlDocument();

	private static WebClient myWebClient = new WebClient();

	private static string storeID = "";

	public static async Task<bool> CheckForKeycode()
	{
		subs.dt.Clear();
		subs.Adapter1 = new SqlDataAdapter("SELECT * FROM BRANCH", subs.cn);
		((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
		if (subs.dt.Rows.Count > 0)
		{
			storeID = Conversions.ToString(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(subs.dt.Rows[0]["BRSTOREID"], null, "Substring", new object[1] { Operators.SubtractObject(NewLateBinding.LateGet(subs.dt.Rows[0]["BRSTOREID"], null, "Length", new object[0], null, null, null), 3) }, null, null, null)));
		}
		if (File.Exists("\\winrx\\tmpids"))
		{
			File.Delete("\\winrx\\tmpids");
		}
		bool result = false;
		Task keycodes = GetKeycodes();
		Task task = await Task.WhenAny(new Task[1] { keycodes });
		if ((task == keycodes) & (task.Status != TaskStatus.Faulted))
		{
			StreamReader streamReader = new StreamReader("\\winrx\\tmpids");
			string text = streamReader.ReadLine();
			bool result2 = default;
			if (text == null)
			{
				return result2;
			}
			string text2 = default;
			if (File.Exists("\\winrx\\WinRxBatchScan.licx"))
			{
				StreamReader streamReader2 = new StreamReader("\\winrx\\WinRxBatchScan.licx");
				text2 = streamReader2.ReadLine();
				streamReader2.Close();
			}
			if (Operators.CompareString(text2, text, TextCompare: false) != 0)
			{
				string validationKey = "AMAAMACMpZ3lndBuneViCJOzYifMYXR4QNdyQ/nNOMh3AGSFYflAsPgaOsbsZf7mUYsAH/sDAAEAAQ==";
				string path = "\\winrx\\WinRxBatchScan.licx";
				if (File.Exists(path))
				{
					StreamReader streamReader3 = new StreamReader(path);
					text2 = streamReader3.ReadLine();
					streamReader3.Close();
				}
				else
				{
					File.AppendAllText(path, "");
				}
				CryptoLicense cryptoLicense = new CryptoLicense(text2, validationKey);
				CryptoLicense cryptoLicense2 = new CryptoLicense(text, validationKey);
				if ((DateTime.Compare(cryptoLicense2.DateExpires, cryptoLicense.DateExpires) > 0) | (cryptoLicense.Status != LicenseStatus.Valid))
				{
					StreamWriter streamWriter = new StreamWriter(path);
					streamWriter.Write(text);
					streamWriter.Close();
					result = true;
					((Control)MyProject.Forms.MainForm.lblLic).ForeColor = Color.Black;
					MyProject.Forms.MainForm.lblLic.Text = "License expires: " + Strings.Format(cryptoLicense2.DateExpires, "MMM-dd-yyyy");
					((Control)MyProject.Forms.MainForm.lblMsg).Visible = true;
					MyProject.Forms.MainForm.lblMsg.Text = "Keycode Updated Successfully. Valid until: " + Strings.Format(cryptoLicense2.DateExpires, "MMM-dd-yyyy");
					MyProject.Forms.MainForm.EnableControls();
					subs.ShowInterface();
				}
			}
			streamReader.Close();
			if (File.Exists("\\winrx\\tmpids"))
			{
				File.Delete("\\winrx\\tmpids");
			}
		}
		return result;
	}

	private static async Task GetKeycodes()
	{
		string uriString = "https://helpcomputersoftware.com/files/IDs/" + storeID + ".txt";
		string fileName = "\\winrx\\tmpids";
		await myWebClient.DownloadFileTaskAsync(new Uri(uriString), fileName);
	}
}

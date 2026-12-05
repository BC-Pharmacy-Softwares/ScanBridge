using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Vintasoft.Barcode;
using WinRxBatchScan.My;

namespace WinRxBatchScan;

[StandardModule]
public sealed class subs
{
	public static SqlConnection cn = new SqlConnection();

	public static SqlCommand cmd = new SqlCommand();

	public static SqlDataReader reader;

	public static SqlDataAdapter da = new SqlDataAdapter();

	public static SqlCommandBuilder builder = new SqlCommandBuilder();

	public static SqlDataAdapter Adapter1;

	public static DataSet ds = new DataSet();

	public static DataTable dt = new DataTable();

	public static string pathLog;

	public static string pathReview;

	public static string pathWork;

	public static string pathBatchFiles;

	public static string pathPDF;

	public static string pathIncoming;

	public static string pathBadBatchFiles;

	public static string pathMulti;

	public static string lastFile;

	public static string pathOddPagesDuplexBatchFiles;

	public static int multiPageNum;

	public static bool workFileError = false;

	public static string workFileErrorMsg = "";

	public static string viewType = "";

	public static bool multiPage = false;

	public static bool firstPage = false;

	public static bool lastPage = false;

	public static double blankPageSensitivity = 1.0;

	public static int pageViewMode = 1;

	public static string datePathPDF;

	public static string pdfOverwrite = "True";

	public static bool scanExists = false;

	public static string _formText = "WinRxBatchScan v1.6.12";

	public static BarcodeReader _reader = new BarcodeReader();

	public static SelectImageFrameForm _selectImageFrameForm = new SelectImageFrameForm();

	public static SelectPdfPageForm _selectPdfPageForm = new SelectPdfPageForm();

	public static Stream _imageStream;

	public static Image _image;

	public static bool isUpdateAvailable = false;

	public static bool clearBadFolder = false;

	public static bool duplexMode = false;

	public static bool duplexMode2 = false;

	public static bool hasRxBarcode = false;

	public static string backPageFileName = "";

	public static string frontPageFileName = "";

	public static bool frontPage = false;

	public static bool frontPageHasBarcode = false;

	public static bool backPageHasBarcode = false;

	public static int pageNum = 0;

	public static int pageCount = 0;

	public static string sessionID;

	public static string pathDuplex = "";

	public static bool twoPageDoc = false;

	static subs()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Expected Obj, but got Unknown
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
	}

	public static void WinRxConnect()
	{
		string path = "\\winrx\\cfgServer";
		StreamReader streamReader = new StreamReader(path);
		string expression = streamReader.ReadLine();
		streamReader.Close();
		expression = Strings.Replace(expression, "?", "+");
		int num = Strings.InStr(expression, "+");
		string text;
		if (num == 0)
		{
			text = "WinRx";
		}
		else
		{
			text = expression.Substring(num);
			expression = Interaction.IIf(num == Strings.Len(expression), "WinRx", expression.Substring(0, checked(Strings.Len(expression) - Strings.Len(text) - 1))).ToString();
		}
		string text2 = "dexter";
		path = "\\winrx\\sqlpwd";
		if (File.Exists(path))
		{
			StreamReader streamReader2 = new StreamReader(path);
			text2 = streamReader2.ReadLine();
			streamReader2.Close();
		}
		if (Operators.CompareString(text2, "", TextCompare: false) == 0)
		{
			text2 = "Dexter11";
		}
		if (cn.State == ConnectionState.Open)
		{
			cn.Close();
		}
		cn.ConnectionString = "Server=" + expression + ";Database=" + text + ";User ID=ari;Password=" + text2 + ";Trusted_Connection=False;ConnectRetryCount=3;ConnectRetryInterval=2;";
		cn.Open();
		cmd.Connection = cn;
	}

	public static string GetFileName(string attachmentfilepath)
	{
		string result = "";
		string[] array = attachmentfilepath.Split(new char[1] { '\\' });
		string[] array2 = array;
		foreach (string text in array2)
		{
			result = text;
		}
		return result;
	}

	public static string DblQ(string inp)
	{
		if (Information.IsDBNull(inp))
		{
			return "";
		}
		return Strings.Replace(inp, "'", "''");
	}

	public static object ShowInterface()
	{
		((Form)MyProject.Forms.MainForm).ShowInTaskbar = true;
		((Control)MyProject.Forms.MainForm).Show();
		((Form)MyProject.Forms.MainForm).WindowState = (FormWindowState)0;
		MyProject.Forms.MainForm.NotifyIcon1.Visible = false;
		object result = default;
		return result;
	}

	public static void UpdateAppActivity()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		try
		{
			string text = Application.ProductVersion;
			if (text.Length > 10)
			{
				text = text.Substring(0, 10);
			}
			SqlCommand val = new SqlCommand("UPDATE AppActivityCheck SET AAC_LastSeen = GETDATE(), AAC_AppVersion = @VER WHERE AAC_AppName = 'WinRxBatchScan' AND AAC_ComputerName = @PC; IF @@ROWCOUNT = 0 INSERT INTO AppActivityCheck (AAC_AppName, AAC_AppVersion, AAC_ComputerName, AAC_LastSeen) VALUES ('WinRxBatchScan', @VER, @PC, GETDATE())", cn);
			val.Parameters.AddWithValue("@VER", (object)text);
			val.Parameters.AddWithValue("@PC", (object)Environment.MachineName);
			val.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}

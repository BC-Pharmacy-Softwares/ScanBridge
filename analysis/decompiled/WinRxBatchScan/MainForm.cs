using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using LogicNP.CryptoLicensing;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using Syncfusion.Pdf.Parsing;
using Syncfusion.Windows.Forms.PdfViewer;
using Vintasoft.Barcode;
using Vintasoft.Barcode.BarcodeInfo;
using Vintasoft.Barcode.SymbologySubsets.AAMVA;
using Vintasoft.Imaging;
using Vintasoft.Imaging.ImageProcessing.Info;
using Vintasoft.Imaging.Pdf;
using WinRxBatchScan.My;

namespace WinRxBatchScan;

public class MainForm : Form
{
	private IContainer components;

	private OpenFileDialog openFileDialog;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtBatchNum")]
	private TextBox _txtBatchNum;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TimerCheckPDFs")]
	private Timer _TimerCheckPDFs;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnProcess")]
	private Button _btnProcess;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("NotifyIcon1")]
	private NotifyIcon _NotifyIcon1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnMin")]
	private Button _btnMin;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnQuit")]
	private Button _btnQuit;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnLogHistory")]
	private Button _btnLogHistory;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("readerResultsTemp")]
	private RichTextBox _readerResultsTemp;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnView")]
	private Button _btnView;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnError")]
	private Button _btnError;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnRedo")]
	private Button _btnRedo;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReview")]
	private Button _btnReview;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOrphan")]
	private Button _btnOrphan;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSettings")]
	private Button _btnSettings;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSaveSettings")]
	private Button _btnSaveSettings;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtBatchNumSet")]
	private TextBox _txtBatchNumSet;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnBrowse3")]
	private Button _btnBrowse3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtReview")]
	private TextBox _txtReview;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtInterval")]
	private TextBox _txtInterval;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnBrowse2")]
	private Button _btnBrowse2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtIncoming")]
	private TextBox _txtIncoming;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnBrowse1")]
	private Button _btnBrowse1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtPDF")]
	private TextBox _txtPDF;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("readerResults")]
	private RichTextBox _readerResults;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("numScan")]
	private NumericUpDown _numScan;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblLic")]
	private Label _lblLic;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnKeycode")]
	private Button _btnKeycode;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("numBlankSens")]
	private NumericUpDown _numBlankSens;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("numExpected")]
	private NumericUpDown _numExpected;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkOverwrite")]
	private CheckBox _chkOverwrite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblOverwrite")]
	private Label _lblOverwrite;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblUpdate")]
	private Label _lblUpdate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnResetRunning")]
	private Button _btnResetRunning;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAutoUpdate")]
	private CheckBox _chkAutoUpdate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("LinkLabel2")]
	private LinkLabel _LinkLabel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkDuplex")]
	private CheckBox _chkDuplex;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkDuplex2")]
	private CheckBox _chkDuplex2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TimerCheckSQL")]
	private Timer _TimerCheckSQL;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOdd")]
	private Button _btnOdd;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnKey")]
	private Button _btnKey;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("recognitionProgressBar")]
	private ProgressBar _recognitionProgressBar;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TimerDailyCheck")]
	private Timer _TimerDailyCheck;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblMsg")]
	private Label _lblMsg;

	public string pdffilename;

	public int BatchNum;

	public double Interval;

	public bool readError;

	public int numtotalpages;

	public bool validcode;

	public string currentPDFFile;

	private const int CP_NOCLOSE_BUTTON = 512;

	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual TextBox txtBatchNum
	{
		[CompilerGenerated]
		get
		{
			return _txtBatchNum;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtBatchNum = value;
		}
	}

	internal virtual Timer TimerCheckPDFs
	{
		[CompilerGenerated]
		get
		{
			return _TimerCheckPDFs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = TimerCheckPDFs_Tick;
			Timer val = _TimerCheckPDFs;
			if (val != null)
			{
				val.Tick -= eventHandler;
			}
			_TimerCheckPDFs = value;
			val = _TimerCheckPDFs;
			if (val != null)
			{
				val.Tick += eventHandler;
			}
		}
	}

	internal virtual Button btnProcess
	{
		[CompilerGenerated]
		get
		{
			return _btnProcess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnProcess_Click;
			Button val = _btnProcess;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnProcess = value;
			val = _btnProcess;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual NotifyIcon NotifyIcon1
	{
		[CompilerGenerated]
		get
		{
			return _NotifyIcon1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = NotifyIcon1_Click;
			NotifyIcon val = _NotifyIcon1;
			if (val != null)
			{
				val.Click -= eventHandler;
			}
			_NotifyIcon1 = value;
			val = _NotifyIcon1;
			if (val != null)
			{
				val.Click += eventHandler;
			}
		}
	}

	internal virtual Button btnMin
	{
		[CompilerGenerated]
		get
		{
			return _btnMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnMin_Click;
			Button val = _btnMin;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnMin = value;
			val = _btnMin;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnQuit
	{
		[CompilerGenerated]
		get
		{
			return _btnQuit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnQuit_Click;
			Button val = _btnQuit;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnQuit = value;
			val = _btnQuit;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnLogHistory
	{
		[CompilerGenerated]
		get
		{
			return _btnLogHistory;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnLogHistory_Click;
			Button val = _btnLogHistory;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnLogHistory = value;
			val = _btnLogHistory;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	protected virtual RichTextBox readerResultsTemp
	{
		[CompilerGenerated]
		get
		{
			return _readerResultsTemp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_readerResultsTemp = value;
		}
	}

	internal virtual Button btnView
	{
		[CompilerGenerated]
		get
		{
			return _btnView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnView_Click;
			Button val = _btnView;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnView = value;
			val = _btnView;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnError
	{
		[CompilerGenerated]
		get
		{
			return _btnError;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnError_Click;
			Button val = _btnError;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnError = value;
			val = _btnError;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnRedo
	{
		[CompilerGenerated]
		get
		{
			return _btnRedo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnRedo_Click;
			Button val = _btnRedo;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnRedo = value;
			val = _btnRedo;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnReview
	{
		[CompilerGenerated]
		get
		{
			return _btnReview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnReview_Click;
			Button val = _btnReview;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnReview = value;
			val = _btnReview;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnOrphan
	{
		[CompilerGenerated]
		get
		{
			return _btnOrphan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnOrphan_Click;
			Button val = _btnOrphan;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnOrphan = value;
			val = _btnOrphan;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Panel Panel1
	{
		[CompilerGenerated]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Button btnSettings
	{
		[CompilerGenerated]
		get
		{
			return _btnSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnSettings_Click;
			Button val = _btnSettings;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnSettings = value;
			val = _btnSettings;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Panel Panel2
	{
		[CompilerGenerated]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			PaintEventHandler val = Panel2_Paint;
			Panel val2 = _Panel2;
			if (val2 != null)
			{
				((Control)val2).Paint -= val;
			}
			_Panel2 = value;
			val2 = _Panel2;
			if (val2 != null)
			{
				((Control)val2).Paint += val;
			}
		}
	}

	internal virtual Button btnSaveSettings
	{
		[CompilerGenerated]
		get
		{
			return _btnSaveSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnSaveSettings_Click;
			Button val = _btnSaveSettings;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnSaveSettings = value;
			val = _btnSaveSettings;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Label Label4
	{
		[CompilerGenerated]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual TextBox txtBatchNumSet
	{
		[CompilerGenerated]
		get
		{
			return _txtBatchNumSet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			KeyPressEventHandler val = txtBatchNumSet_KeyPress;
			TextBox val2 = _txtBatchNumSet;
			if (val2 != null)
			{
				((Control)val2).KeyPress -= val;
			}
			_txtBatchNumSet = value;
			val2 = _txtBatchNumSet;
			if (val2 != null)
			{
				((Control)val2).KeyPress += val;
			}
		}
	}

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Button btnBrowse3
	{
		[CompilerGenerated]
		get
		{
			return _btnBrowse3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnBrowse3_Click;
			Button val = _btnBrowse3;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnBrowse3 = value;
			val = _btnBrowse3;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual TextBox txtReview
	{
		[CompilerGenerated]
		get
		{
			return _txtReview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtReview = value;
		}
	}

	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual TextBox txtInterval
	{
		[CompilerGenerated]
		get
		{
			return _txtInterval;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			KeyPressEventHandler val = txtInterval_KeyPress;
			TextBox val2 = _txtInterval;
			if (val2 != null)
			{
				((Control)val2).KeyPress -= val;
			}
			_txtInterval = value;
			val2 = _txtInterval;
			if (val2 != null)
			{
				((Control)val2).KeyPress += val;
			}
		}
	}

	internal virtual Label Label29
	{
		[CompilerGenerated]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual Button btnBrowse2
	{
		[CompilerGenerated]
		get
		{
			return _btnBrowse2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnBrowse2_Click;
			Button val = _btnBrowse2;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnBrowse2 = value;
			val = _btnBrowse2;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual TextBox txtIncoming
	{
		[CompilerGenerated]
		get
		{
			return _txtIncoming;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtIncoming = value;
		}
	}

	internal virtual Label Label10
	{
		[CompilerGenerated]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Button btnBrowse1
	{
		[CompilerGenerated]
		get
		{
			return _btnBrowse1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnBrowse1_Click;
			Button val = _btnBrowse1;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnBrowse1 = value;
			val = _btnBrowse1;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual TextBox txtPDF
	{
		[CompilerGenerated]
		get
		{
			return _txtPDF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtPDF = value;
		}
	}

	internal virtual Label Label5
	{
		[CompilerGenerated]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Panel Panel3
	{
		[CompilerGenerated]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel3 = value;
		}
	}

	protected virtual RichTextBox readerResults
	{
		[CompilerGenerated]
		get
		{
			return _readerResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_readerResults = value;
		}
	}

	internal virtual Label Label6
	{
		[CompilerGenerated]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual NumericUpDown numScan
	{
		[CompilerGenerated]
		get
		{
			return _numScan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = numScan_ValueChanged;
			NumericUpDown val = _numScan;
			if (val != null)
			{
				val.ValueChanged -= eventHandler;
			}
			_numScan = value;
			val = _numScan;
			if (val != null)
			{
				val.ValueChanged += eventHandler;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[CompilerGenerated]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual Panel Panel4
	{
		[CompilerGenerated]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel4 = value;
		}
	}

	internal virtual LinkLabel LinkLabel1
	{
		[CompilerGenerated]
		get
		{
			return _LinkLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			LinkLabelLinkClickedEventHandler val = LinkLabel1_LinkClicked;
			LinkLabel val2 = _LinkLabel1;
			if (val2 != null)
			{
				val2.LinkClicked -= val;
			}
			_LinkLabel1 = value;
			val2 = _LinkLabel1;
			if (val2 != null)
			{
				val2.LinkClicked += val;
			}
		}
	}

	internal virtual Label lblLic
	{
		[CompilerGenerated]
		get
		{
			return _lblLic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblLic = value;
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[CompilerGenerated]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual Label Label7
	{
		[CompilerGenerated]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Button btnKeycode
	{
		[CompilerGenerated]
		get
		{
			return _btnKeycode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = Button1_Click;
			Button val = _btnKeycode;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnKeycode = value;
			val = _btnKeycode;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Label Label8
	{
		[CompilerGenerated]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual NumericUpDown numBlankSens
	{
		[CompilerGenerated]
		get
		{
			return _numBlankSens;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_numBlankSens = value;
		}
	}

	internal virtual Label Label9
	{
		[CompilerGenerated]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual NumericUpDown numExpected
	{
		[CompilerGenerated]
		get
		{
			return _numExpected;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_numExpected = value;
		}
	}

	internal virtual CheckBox chkOverwrite
	{
		[CompilerGenerated]
		get
		{
			return _chkOverwrite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = chkOverwrite_CheckedChanged;
			EventHandler eventHandler2 = chkOverwrite_CheckStateChanged;
			CheckBox val = _chkOverwrite;
			if (val != null)
			{
				val.CheckedChanged -= eventHandler;
				val.CheckStateChanged -= eventHandler2;
			}
			_chkOverwrite = value;
			val = _chkOverwrite;
			if (val != null)
			{
				val.CheckedChanged += eventHandler;
				val.CheckStateChanged += eventHandler2;
			}
		}
	}

	internal virtual Label lblOverwrite
	{
		[CompilerGenerated]
		get
		{
			return _lblOverwrite;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblOverwrite = value;
		}
	}

	internal virtual Button btnUpdate
	{
		[CompilerGenerated]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = Button1_Click_1;
			Button val = _btnUpdate;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnUpdate = value;
			val = _btnUpdate;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Label lblUpdate
	{
		[CompilerGenerated]
		get
		{
			return _lblUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblUpdate = value;
		}
	}

	internal virtual Button btnResetRunning
	{
		[CompilerGenerated]
		get
		{
			return _btnResetRunning;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnResetRunning_Click;
			Button val = _btnResetRunning;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnResetRunning = value;
			val = _btnResetRunning;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual CheckBox chkAutoUpdate
	{
		[CompilerGenerated]
		get
		{
			return _chkAutoUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_chkAutoUpdate = value;
		}
	}

	internal virtual Label Label12
	{
		[CompilerGenerated]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Label Label13
	{
		[CompilerGenerated]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual LinkLabel LinkLabel2
	{
		[CompilerGenerated]
		get
		{
			return _LinkLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			LinkLabelLinkClickedEventHandler val = LinkLabel2_LinkClicked;
			LinkLabel val2 = _LinkLabel2;
			if (val2 != null)
			{
				val2.LinkClicked -= val;
			}
			_LinkLabel2 = value;
			val2 = _LinkLabel2;
			if (val2 != null)
			{
				val2.LinkClicked += val;
			}
		}
	}

	internal virtual CheckBox chkDuplex
	{
		[CompilerGenerated]
		get
		{
			return _chkDuplex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = chkDuplex_CheckedChanged;
			EventHandler eventHandler2 = chkDuplex_Click;
			CheckBox val = _chkDuplex;
			if (val != null)
			{
				val.CheckedChanged -= eventHandler;
				((Control)val).Click -= eventHandler2;
			}
			_chkDuplex = value;
			val = _chkDuplex;
			if (val != null)
			{
				val.CheckedChanged += eventHandler;
				((Control)val).Click += eventHandler2;
			}
		}
	}

	internal virtual Label Label14
	{
		[CompilerGenerated]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual CheckBox chkDuplex2
	{
		[CompilerGenerated]
		get
		{
			return _chkDuplex2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = chkDuplex2_CheckedChanged;
			EventHandler eventHandler2 = chkDuplex2_Click;
			CheckBox val = _chkDuplex2;
			if (val != null)
			{
				val.CheckedChanged -= eventHandler;
				((Control)val).Click -= eventHandler2;
			}
			_chkDuplex2 = value;
			val = _chkDuplex2;
			if (val != null)
			{
				val.CheckedChanged += eventHandler;
				((Control)val).Click += eventHandler2;
			}
		}
	}

	internal virtual Label Label15
	{
		[CompilerGenerated]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Timer TimerCheckSQL
	{
		[CompilerGenerated]
		get
		{
			return _TimerCheckSQL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = TimerCheckSQL_Tick;
			Timer val = _TimerCheckSQL;
			if (val != null)
			{
				val.Tick -= eventHandler;
			}
			_TimerCheckSQL = value;
			val = _TimerCheckSQL;
			if (val != null)
			{
				val.Tick += eventHandler;
			}
		}
	}

	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = Button1_Click_2;
			Button val = _Button1;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_Button1 = value;
			val = _Button1;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button Button2
	{
		[CompilerGenerated]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = Button2_Click;
			Button val = _Button2;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_Button2 = value;
			val = _Button2;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnOdd
	{
		[CompilerGenerated]
		get
		{
			return _btnOdd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnOdd_Click;
			Button val = _btnOdd;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnOdd = value;
			val = _btnOdd;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnKey
	{
		[CompilerGenerated]
		get
		{
			return _btnKey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnKey_Click;
			Button val = _btnKey;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnKey = value;
			val = _btnKey;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	public virtual ProgressBar recognitionProgressBar
	{
		[CompilerGenerated]
		get
		{
			return _recognitionProgressBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_recognitionProgressBar = value;
		}
	}

	internal virtual Timer TimerDailyCheck
	{
		[CompilerGenerated]
		get
		{
			return _TimerDailyCheck;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = TimerDailyCheck_Tick;
			Timer val = _TimerDailyCheck;
			if (val != null)
			{
				val.Tick -= eventHandler;
			}
			_TimerDailyCheck = value;
			val = _TimerDailyCheck;
			if (val != null)
			{
				val.Tick += eventHandler;
			}
		}
	}

	internal virtual Label lblMsg
	{
		[CompilerGenerated]
		get
		{
			return _lblMsg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblMsg = value;
		}
	}

	public DateTime DateExpires { get; set; }

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = ((Form)this).CreateParams;
			createParams.ClassStyle |= 0x200;
			return createParams;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		((Form)this).Dispose(disposing);
	}

	private void InitializeComponent()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected Obj, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected Obj, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected Obj, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected Obj, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected Obj, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected Obj, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected Obj, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected Obj, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected Obj, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected Obj, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected Obj, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected Obj, but got Unknown
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected Obj, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Expected Obj, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected Obj, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected Obj, but got Unknown
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected Obj, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected Obj, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected Obj, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected Obj, but got Unknown
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Expected Obj, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected Obj, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected Obj, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected Obj, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Expected Obj, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected Obj, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected Obj, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected Obj, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected Obj, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected Obj, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Expected Obj, but got Unknown
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected Obj, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected Obj, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Expected Obj, but got Unknown
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected Obj, but got Unknown
		//IL_05f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Expected Obj, but got Unknown
		//IL_1c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c38: Expected Obj, but got Unknown
		//IL_1caa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb4: Expected Obj, but got Unknown
		//IL_1f20: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f2a: Expected Obj, but got Unknown
		//IL_27f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2801: Expected Obj, but got Unknown
		//IL_2816: Unknown result type (might be due to invalid IL or missing references)
		//IL_2820: Expected Obj, but got Unknown
		components = new Container();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(MainForm));
		openFileDialog = new OpenFileDialog();
		recognitionProgressBar = new ProgressBar();
		Label3 = new Label();
		txtBatchNum = new TextBox();
		TimerCheckPDFs = new Timer(components);
		btnProcess = new Button();
		NotifyIcon1 = new NotifyIcon(components);
		btnMin = new Button();
		btnQuit = new Button();
		btnLogHistory = new Button();
		readerResultsTemp = new RichTextBox();
		btnView = new Button();
		btnError = new Button();
		btnRedo = new Button();
		btnReview = new Button();
		btnOrphan = new Button();
		Panel1 = new Panel();
		btnOdd = new Button();
		btnKey = new Button();
		btnSettings = new Button();
		Panel2 = new Panel();
		Button2 = new Button();
		Button1 = new Button();
		chkDuplex2 = new CheckBox();
		Label15 = new Label();
		chkDuplex = new CheckBox();
		Label14 = new Label();
		chkAutoUpdate = new CheckBox();
		Label12 = new Label();
		btnResetRunning = new Button();
		lblUpdate = new Label();
		btnUpdate = new Button();
		chkOverwrite = new CheckBox();
		lblOverwrite = new Label();
		Label9 = new Label();
		numExpected = new NumericUpDown();
		Label8 = new Label();
		numBlankSens = new NumericUpDown();
		btnKeycode = new Button();
		Panel4 = new Panel();
		lblMsg = new Label();
		Label13 = new Label();
		LinkLabel2 = new LinkLabel();
		Label7 = new Label();
		PictureBox1 = new PictureBox();
		LinkLabel1 = new LinkLabel();
		lblLic = new Label();
		Label6 = new Label();
		numScan = new NumericUpDown();
		Label5 = new Label();
		btnSaveSettings = new Button();
		Label4 = new Label();
		txtBatchNumSet = new TextBox();
		Label1 = new Label();
		btnBrowse3 = new Button();
		txtReview = new TextBox();
		Label2 = new Label();
		txtInterval = new TextBox();
		Label29 = new Label();
		btnBrowse2 = new Button();
		txtIncoming = new TextBox();
		Label10 = new Label();
		btnBrowse1 = new Button();
		txtPDF = new TextBox();
		Panel3 = new Panel();
		readerResults = new RichTextBox();
		ToolTip1 = new ToolTip(components);
		TimerCheckSQL = new Timer(components);
		TimerDailyCheck = new Timer(components);
		((Control)Panel1).SuspendLayout();
		((Control)Panel2).SuspendLayout();
		((ISupportInitialize)numExpected).BeginInit();
		((ISupportInitialize)numBlankSens).BeginInit();
		((Control)Panel4).SuspendLayout();
		((ISupportInitialize)PictureBox1).BeginInit();
		((ISupportInitialize)numScan).BeginInit();
		((Control)Panel3).SuspendLayout();
		((Control)this).SuspendLayout();
		((FileDialog)openFileDialog).Filter = "All supported (*.pdf;*.bmp;*.jpg;*.jpeg;*.jpe;*.jfif;*.tif;*.tiff;*.png;*.gif;*.tga;*.wmf;*.emf)|*.bmp;*.jpg;*.jpeg;*.jpe;*.jfif;*.tif;*.tiff;*.png;*.gif;*.tga;*.wmf;*.emf;*.pdf";
		((Control)recognitionProgressBar).Location = new Point(192, 377);
		((Control)recognitionProgressBar).Name = "recognitionProgressBar";
		((Control)recognitionProgressBar).Size = new Size(339, 23);
		((Control)recognitionProgressBar).TabIndex = 36;
		Label3.AutoSize = true;
		((Control)Label3).ForeColor = SystemColors.ButtonFace;
		((Control)Label3).Location = new Point(12, 380);
		((Control)Label3).Name = "Label3";
		((Control)Label3).Size = new Size(112, 15);
		((Control)Label3).TabIndex = 131;
		Label3.Text = "Next Batch Number";
		((TextBoxBase)txtBatchNum).BorderStyle = (BorderStyle)1;
		((Control)txtBatchNum).Enabled = false;
		((Control)txtBatchNum).Location = new Point(125, 377);
		((Control)txtBatchNum).Name = "txtBatchNum";
		((Control)txtBatchNum).Size = new Size(62, 23);
		((Control)txtBatchNum).TabIndex = 130;
		txtBatchNum.TextAlign = (HorizontalAlignment)1;
		TimerCheckPDFs.Enabled = true;
		TimerCheckPDFs.Interval = 60000;
		((Control)btnProcess).Location = new Point(537, 376);
		((Control)btnProcess).Name = "btnProcess";
		((Control)btnProcess).Size = new Size(166, 25);
		((Control)btnProcess).TabIndex = 133;
		((ButtonBase)btnProcess).Text = "Process PDFs";
		((ButtonBase)btnProcess).UseVisualStyleBackColor = true;
		NotifyIcon1.BalloonTipText = "WinRxBatchScan";
		NotifyIcon1.BalloonTipTitle = "WinRxBatchScan";
		NotifyIcon1.Icon = (Icon)componentResourceManager.GetObject("NotifyIcon1.Icon");
		NotifyIcon1.Text = "WinRxBatchScan";
		NotifyIcon1.Visible = true;
		((Control)btnMin).Location = new Point(537, 407);
		((Control)btnMin).Name = "btnMin";
		((Control)btnMin).Size = new Size(167, 25);
		((Control)btnMin).TabIndex = 139;
		((ButtonBase)btnMin).Text = "Minimize To System Tray";
		((ButtonBase)btnMin).UseVisualStyleBackColor = true;
		((Control)btnQuit).Location = new Point(364, 407);
		((Control)btnQuit).Name = "btnQuit";
		((Control)btnQuit).Size = new Size(167, 25);
		((Control)btnQuit).TabIndex = 138;
		((ButtonBase)btnQuit).Text = "Quit";
		((ButtonBase)btnQuit).UseVisualStyleBackColor = true;
		((Control)btnLogHistory).Location = new Point(176, 37);
		((Control)btnLogHistory).Name = "btnLogHistory";
		((Control)btnLogHistory).Size = new Size(152, 25);
		((Control)btnLogHistory).TabIndex = 140;
		((ButtonBase)btnLogHistory).Text = "Log History";
		((ButtonBase)btnLogHistory).UseVisualStyleBackColor = true;
		((Control)readerResultsTemp).Location = new Point(800, 18);
		((Control)readerResultsTemp).Name = "readerResultsTemp";
		((TextBoxBase)readerResultsTemp).ReadOnly = true;
		readerResultsTemp.ScrollBars = (RichTextBoxScrollBars)2;
		((Control)readerResultsTemp).Size = new Size(166, 169);
		((Control)readerResultsTemp).TabIndex = 141;
		readerResultsTemp.Text = "";
		((Control)btnView).Location = new Point(18, 6);
		((Control)btnView).Name = "btnView";
		((Control)btnView).Size = new Size(150, 25);
		((Control)btnView).TabIndex = 142;
		((ButtonBase)btnView).Text = "View Processed Scans";
		((ButtonBase)btnView).UseVisualStyleBackColor = true;
		((Control)btnError).Location = new Point(16, 37);
		((Control)btnError).Name = "btnError";
		((Control)btnError).Size = new Size(152, 25);
		((Control)btnError).TabIndex = 143;
		((ButtonBase)btnError).Text = "Error Log";
		((ButtonBase)btnError).UseVisualStyleBackColor = true;
		((Control)btnRedo).Location = new Point(334, 37);
		((Control)btnRedo).Name = "btnRedo";
		((Control)btnRedo).Size = new Size(150, 25);
		((Control)btnRedo).TabIndex = 144;
		((ButtonBase)btnRedo).Text = "Reprocess Batch";
		((ButtonBase)btnRedo).UseVisualStyleBackColor = true;
		((Control)btnReview).Location = new Point(175, 6);
		((Control)btnReview).Name = "btnReview";
		((Control)btnReview).Size = new Size(152, 25);
		((Control)btnReview).TabIndex = 145;
		((ButtonBase)btnReview).Text = "View Review Files";
		((ButtonBase)btnReview).UseVisualStyleBackColor = true;
		((Control)btnOrphan).Location = new Point(333, 6);
		((Control)btnOrphan).Name = "btnOrphan";
		((Control)btnOrphan).Size = new Size(152, 25);
		((Control)btnOrphan).TabIndex = 146;
		((ButtonBase)btnOrphan).Text = "View Orphaned Files";
		((ButtonBase)btnOrphan).UseVisualStyleBackColor = true;
		((Control)Panel1).BackColor = SystemColors.ActiveBorder;
		((Control)Panel1).Controls.Add((Control)(object)btnOdd);
		((Control)Panel1).Controls.Add((Control)(object)btnOrphan);
		((Control)Panel1).Controls.Add((Control)(object)btnReview);
		((Control)Panel1).Controls.Add((Control)(object)btnRedo);
		((Control)Panel1).Controls.Add((Control)(object)btnError);
		((Control)Panel1).Controls.Add((Control)(object)btnView);
		((Control)Panel1).Controls.Add((Control)(object)btnLogHistory);
		((Control)Panel1).Location = new Point(12, 453);
		((Control)Panel1).Name = "Panel1";
		((Control)Panel1).Size = new Size(691, 67);
		((Control)Panel1).TabIndex = 147;
		((Control)btnOdd).Location = new Point(491, 7);
		((Control)btnOdd).Name = "btnOdd";
		((Control)btnOdd).Size = new Size(150, 25);
		((Control)btnOdd).TabIndex = 147;
		((ButtonBase)btnOdd).Text = "View Odd Page Batches";
		((ButtonBase)btnOdd).UseVisualStyleBackColor = true;
		((Control)btnKey).Location = new Point(595, 219);
		((Control)btnKey).Name = "btnKey";
		((Control)btnKey).Size = new Size(91, 25);
		((Control)btnKey).TabIndex = 194;
		((ButtonBase)btnKey).Text = "Check For Key";
		((ButtonBase)btnKey).UseVisualStyleBackColor = true;
		((Control)btnKey).Visible = false;
		((Control)btnSettings).Location = new Point(192, 406);
		((Control)btnSettings).Name = "btnSettings";
		((Control)btnSettings).Size = new Size(167, 25);
		((Control)btnSettings).TabIndex = 155;
		((ButtonBase)btnSettings).Text = "Settings";
		((ButtonBase)btnSettings).UseVisualStyleBackColor = true;
		((Control)btnSettings).Visible = false;
		((Control)Panel2).BackColor = SystemColors.ActiveBorder;
		((Control)Panel2).Controls.Add((Control)(object)btnKey);
		((Control)Panel2).Controls.Add((Control)(object)Button2);
		((Control)Panel2).Controls.Add((Control)(object)Button1);
		((Control)Panel2).Controls.Add((Control)(object)chkDuplex2);
		((Control)Panel2).Controls.Add((Control)(object)Label15);
		((Control)Panel2).Controls.Add((Control)(object)chkDuplex);
		((Control)Panel2).Controls.Add((Control)(object)Label14);
		((Control)Panel2).Controls.Add((Control)(object)chkAutoUpdate);
		((Control)Panel2).Controls.Add((Control)(object)Label12);
		((Control)Panel2).Controls.Add((Control)(object)btnResetRunning);
		((Control)Panel2).Controls.Add((Control)(object)lblUpdate);
		((Control)Panel2).Controls.Add((Control)(object)btnUpdate);
		((Control)Panel2).Controls.Add((Control)(object)chkOverwrite);
		((Control)Panel2).Controls.Add((Control)(object)lblOverwrite);
		((Control)Panel2).Controls.Add((Control)(object)Label9);
		((Control)Panel2).Controls.Add((Control)(object)numExpected);
		((Control)Panel2).Controls.Add((Control)(object)Label8);
		((Control)Panel2).Controls.Add((Control)(object)numBlankSens);
		((Control)Panel2).Controls.Add((Control)(object)btnKeycode);
		((Control)Panel2).Controls.Add((Control)(object)Panel4);
		((Control)Panel2).Controls.Add((Control)(object)Label6);
		((Control)Panel2).Controls.Add((Control)(object)numScan);
		((Control)Panel2).Controls.Add((Control)(object)Label5);
		((Control)Panel2).Controls.Add((Control)(object)btnSaveSettings);
		((Control)Panel2).Controls.Add((Control)(object)Label4);
		((Control)Panel2).Controls.Add((Control)(object)txtBatchNumSet);
		((Control)Panel2).Controls.Add((Control)(object)Label1);
		((Control)Panel2).Controls.Add((Control)(object)btnBrowse3);
		((Control)Panel2).Controls.Add((Control)(object)txtReview);
		((Control)Panel2).Controls.Add((Control)(object)Label2);
		((Control)Panel2).Controls.Add((Control)(object)txtInterval);
		((Control)Panel2).Controls.Add((Control)(object)Label29);
		((Control)Panel2).Controls.Add((Control)(object)btnBrowse2);
		((Control)Panel2).Controls.Add((Control)(object)txtIncoming);
		((Control)Panel2).Controls.Add((Control)(object)Label10);
		((Control)Panel2).Controls.Add((Control)(object)btnBrowse1);
		((Control)Panel2).Controls.Add((Control)(object)txtPDF);
		((Control)Panel2).Location = new Point(13, 525);
		((Control)Panel2).Name = "Panel2";
		((Control)Panel2).Size = new Size(690, 287);
		((Control)Panel2).TabIndex = 156;
		((Control)Button2).Location = new Point(517, 254);
		((Control)Button2).Name = "Button2";
		((Control)Button2).Size = new Size(157, 25);
		((Control)Button2).TabIndex = 193;
		((ButtonBase)Button2).Text = "update scfile";
		((ButtonBase)Button2).UseVisualStyleBackColor = true;
		((Control)Button2).Visible = false;
		((Control)Button1).Location = new Point(530, 242);
		((Control)Button1).Name = "Button1";
		((Control)Button1).Size = new Size(157, 25);
		((Control)Button1).TabIndex = 147;
		((ButtonBase)Button1).Text = "View Missing Files";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		((Control)Button1).Visible = false;
		((ButtonBase)chkDuplex2).AutoSize = true;
		chkDuplex2.Checked = true;
		chkDuplex2.CheckState = (CheckState)1;
		((Control)chkDuplex2).Location = new Point(399, 256);
		((Control)chkDuplex2).Name = "chkDuplex2";
		((Control)chkDuplex2).Size = new Size(15, 14);
		((Control)chkDuplex2).TabIndex = 192;
		ToolTip1.SetToolTip((Control)(object)chkDuplex2, componentResourceManager.GetString("chkDuplex2.ToolTip"));
		((ButtonBase)chkDuplex2).UseVisualStyleBackColor = true;
		Label15.AutoSize = true;
		((Control)Label15).Location = new Point(315, 254);
		((Control)Label15).Name = "Label15";
		((Control)Label15).Size = new Size(82, 15);
		((Control)Label15).TabIndex = 191;
		Label15.Text = "Duplex Mode ";
		ToolTip1.SetToolTip((Control)(object)Label15, componentResourceManager.GetString("Label15.ToolTip"));
		((ButtonBase)chkDuplex).AutoSize = true;
		((Control)chkDuplex).Location = new Point(220, 260);
		((Control)chkDuplex).Name = "chkDuplex";
		((Control)chkDuplex).Size = new Size(15, 14);
		((Control)chkDuplex).TabIndex = 190;
		ToolTip1.SetToolTip((Control)(object)chkDuplex, componentResourceManager.GetString("chkDuplex.ToolTip"));
		((ButtonBase)chkDuplex).UseVisualStyleBackColor = true;
		((Control)chkDuplex).Visible = false;
		Label14.AutoSize = true;
		((Control)Label14).Location = new Point(78, 260);
		((Control)Label14).Name = "Label14";
		((Control)Label14).Size = new Size(166, 15);
		((Control)Label14).TabIndex = 189;
		Label14.Text = "Duplex Mode For Rx Barcodes";
		ToolTip1.SetToolTip((Control)(object)Label14, componentResourceManager.GetString("Label14.ToolTip"));
		((Control)Label14).Visible = false;
		((ButtonBase)chkAutoUpdate).AutoSize = true;
		chkAutoUpdate.Checked = true;
		chkAutoUpdate.CheckState = (CheckState)1;
		((Control)chkAutoUpdate).Location = new Point(399, 218);
		((Control)chkAutoUpdate).Name = "chkAutoUpdate";
		((Control)chkAutoUpdate).Size = new Size(15, 14);
		((Control)chkAutoUpdate).TabIndex = 188;
		((ButtonBase)chkAutoUpdate).UseVisualStyleBackColor = true;
		Label12.AutoSize = true;
		((Control)Label12).Location = new Point(214, 217);
		((Control)Label12).Name = "Label12";
		((Control)Label12).Size = new Size(183, 15);
		((Control)Label12).TabIndex = 187;
		Label12.Text = "Automatically check for updates?";
		((Control)btnResetRunning).Location = new Point(27, 231);
		((Control)btnResetRunning).Name = "btnResetRunning";
		((Control)btnResetRunning).Size = new Size(163, 26);
		((Control)btnResetRunning).TabIndex = 186;
		((ButtonBase)btnResetRunning).Text = "Reset Running Check";
		((ButtonBase)btnResetRunning).UseVisualStyleBackColor = true;
		((Control)btnResetRunning).Visible = false;
		((Control)lblUpdate).ForeColor = Color.Green;
		((Control)lblUpdate).Location = new Point(434, 217);
		((Control)lblUpdate).Name = "lblUpdate";
		((Control)lblUpdate).Size = new Size(240, 48);
		((Control)lblUpdate).TabIndex = 185;
		lblUpdate.Text = "Program \r\nUpdate \r\nAvailable ";
		((Control)lblUpdate).Visible = false;
		((Control)btnUpdate).Location = new Point(565, 163);
		((Control)btnUpdate).Name = "btnUpdate";
		((Control)btnUpdate).Size = new Size(116, 25);
		((Control)btnUpdate).TabIndex = 4;
		((ButtonBase)btnUpdate).Text = "Check For Update";
		((ButtonBase)btnUpdate).UseVisualStyleBackColor = true;
		((ButtonBase)chkOverwrite).AutoSize = true;
		chkOverwrite.Checked = true;
		chkOverwrite.CheckState = (CheckState)1;
		((Control)chkOverwrite).Location = new Point(399, 237);
		((Control)chkOverwrite).Name = "chkOverwrite";
		((Control)chkOverwrite).Size = new Size(15, 14);
		((Control)chkOverwrite).TabIndex = 184;
		chkOverwrite.ThreeState = true;
		((ButtonBase)chkOverwrite).UseVisualStyleBackColor = true;
		lblOverwrite.AutoSize = true;
		((Control)lblOverwrite).Location = new Point(215, 236);
		((Control)lblOverwrite).Name = "lblOverwrite";
		((Control)lblOverwrite).Size = new Size(176, 15);
		((Control)lblOverwrite).TabIndex = 183;
		lblOverwrite.Text = "If Scan Already Exists, Overwrite";
		Label9.AutoSize = true;
		((Control)Label9).Location = new Point(42, 209);
		((Control)Label9).Name = "Label9";
		((Control)Label9).Size = new Size(106, 15);
		((Control)Label9).TabIndex = 182;
		Label9.Text = "Expected Barcodes";
		((Control)numExpected).Location = new Point(151, 206);
		numExpected.Maximum = new decimal(new int[4] { 50, 0, 0, 0 });
		((Control)numExpected).Name = "numExpected";
		((Control)numExpected).Size = new Size(57, 23);
		((Control)numExpected).TabIndex = 181;
		ToolTip1.SetToolTip((Control)(object)numExpected, "Range 1 to 50. Default is 1");
		numExpected.Value = new decimal(new int[4] { 20, 0, 0, 0 });
		Label8.AutoSize = true;
		((Control)Label8).Location = new Point(27, 184);
		((Control)Label8).Name = "Label8";
		((Control)Label8).Size = new Size(122, 15);
		((Control)Label8).TabIndex = 180;
		Label8.Text = "Blank Page Sensitivity";
		((Control)numBlankSens).Location = new Point(151, 181);
		((Control)numBlankSens).Name = "numBlankSens";
		((Control)numBlankSens).Size = new Size(57, 23);
		((Control)numBlankSens).TabIndex = 179;
		ToolTip1.SetToolTip((Control)(object)numBlankSens, "Range 1 to 100. Default is 1");
		numBlankSens.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		((Control)btnKeycode).Location = new Point(565, 108);
		((Control)btnKeycode).Name = "btnKeycode";
		((Control)btnKeycode).Size = new Size(116, 25);
		((Control)btnKeycode).TabIndex = 178;
		((ButtonBase)btnKeycode).Text = "Update License";
		((ButtonBase)btnKeycode).UseVisualStyleBackColor = true;
		((Control)Panel4).BackColor = Color.LightGray;
		((Control)Panel4).Controls.Add((Control)(object)lblMsg);
		((Control)Panel4).Controls.Add((Control)(object)Label13);
		((Control)Panel4).Controls.Add((Control)(object)LinkLabel2);
		((Control)Panel4).Controls.Add((Control)(object)Label7);
		((Control)Panel4).Controls.Add((Control)(object)PictureBox1);
		((Control)Panel4).Controls.Add((Control)(object)LinkLabel1);
		((Control)Panel4).Controls.Add((Control)(object)lblLic);
		((Control)Panel4).Location = new Point(215, 106);
		((Control)Panel4).Name = "Panel4";
		((Control)Panel4).Size = new Size(335, 102);
		((Control)Panel4).TabIndex = 177;
		lblMsg.AutoSize = true;
		((Control)lblMsg).ForeColor = Color.Red;
		((Control)lblMsg).Location = new Point(3, 6);
		((Control)lblMsg).Name = "lblMsg";
		((Control)lblMsg).Size = new Size(216, 15);
		((Control)lblMsg).TabIndex = 194;
		lblMsg.Text = "Keycode updated successfully. Valid to: ";
		((Control)lblMsg).Visible = false;
		Label13.AutoSize = true;
		((Control)Label13).BackColor = Color.Transparent;
		((Control)Label13).ForeColor = Color.Black;
		((Control)Label13).Location = new Point(66, 79);
		((Control)Label13).Name = "Label13";
		((Control)Label13).Size = new Size(51, 15);
		((Control)Label13).TabIndex = 193;
		Label13.Text = "Contact:";
		((Label)LinkLabel2).AutoSize = true;
		((Control)LinkLabel2).Location = new Point(114, 79);
		((Control)LinkLabel2).Name = "LinkLabel2";
		((Control)LinkLabel2).Size = new Size(206, 15);
		((Control)LinkLabel2).TabIndex = 192;
		LinkLabel2.TabStop = true;
		LinkLabel2.Text = "support@helpcomputersoftware.com";
		Label7.AutoSize = true;
		((Control)Label7).Font = new Font("Segoe UI Semilight", 6.75f);
		((Control)Label7).Location = new Point(67, 62);
		((Control)Label7).Name = "Label7";
		((Control)Label7).Size = new Size(229, 12);
		((Control)Label7).TabIndex = 179;
		Label7.Text = "© 2026 Helpcomputer Software, Port Moody, BC, Canada";
		PictureBox1.Image = (Image)componentResourceManager.GetObject("PictureBox1.Image");
		((Control)PictureBox1).Location = new Point(5, 18);
		((Control)PictureBox1).Name = "PictureBox1";
		((Control)PictureBox1).Size = new Size(56, 67);
		PictureBox1.SizeMode = (PictureBoxSizeMode)4;
		PictureBox1.TabIndex = 178;
		PictureBox1.TabStop = false;
		((Label)LinkLabel1).AutoSize = true;
		((Control)LinkLabel1).Location = new Point(67, 42);
		((Control)LinkLabel1).Name = "LinkLabel1";
		((Control)LinkLabel1).Size = new Size(154, 15);
		((Control)LinkLabel1).TabIndex = 177;
		LinkLabel1.TabStop = true;
		LinkLabel1.Text = "helpcomputersoftware.com";
		lblLic.AutoSize = true;
		((Control)lblLic).ForeColor = Color.Black;
		((Control)lblLic).Location = new Point(67, 25);
		((Control)lblLic).Name = "lblLic";
		((Control)lblLic).Size = new Size(89, 15);
		((Control)lblLic).TabIndex = 175;
		lblLic.Text = "License expires:";
		Label6.AutoSize = true;
		((Control)Label6).Location = new Point(27, 159);
		((Control)Label6).Name = "Label6";
		((Control)Label6).Size = new Size(122, 15);
		((Control)Label6).TabIndex = 176;
		Label6.Text = "Barcode Scan Interval";
		((Control)numScan).Location = new Point(151, 156);
		((Control)numScan).Name = "numScan";
		((Control)numScan).Size = new Size(57, 23);
		((Control)numScan).TabIndex = 175;
		ToolTip1.SetToolTip((Control)(object)numScan, "Lower number = more accuracy but slower processing time. Default is 5");
		numScan.Value = new decimal(new int[4] { 5, 0, 0, 0 });
		Label5.AutoSize = true;
		((Control)Label5).Font = new Font("Segoe UI", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label5).Location = new Point(290, 2);
		((Control)Label5).Name = "Label5";
		((Control)Label5).Size = new Size(58, 17);
		((Control)Label5).TabIndex = 173;
		Label5.Text = "Settings";
		((Control)btnSaveSettings).Location = new Point(565, 136);
		((Control)btnSaveSettings).Name = "btnSaveSettings";
		((Control)btnSaveSettings).Size = new Size(116, 25);
		((Control)btnSaveSettings).TabIndex = 172;
		((ButtonBase)btnSaveSettings).Text = "Save Settings";
		((ButtonBase)btnSaveSettings).UseVisualStyleBackColor = true;
		Label4.AutoSize = true;
		((Control)Label4).Location = new Point(35, 110);
		((Control)Label4).Name = "Label4";
		((Control)Label4).Size = new Size(112, 15);
		((Control)Label4).TabIndex = 171;
		Label4.Text = "Next Batch Number";
		((Control)txtBatchNumSet).Location = new Point(151, 106);
		((TextBoxBase)txtBatchNumSet).MaxLength = 7;
		((Control)txtBatchNumSet).Name = "txtBatchNumSet";
		((Control)txtBatchNumSet).Size = new Size(57, 23);
		((Control)txtBatchNumSet).TabIndex = 170;
		Label1.AutoSize = true;
		((Control)Label1).Location = new Point(38, 75);
		((Control)Label1).Name = "Label1";
		((Control)Label1).Size = new Size(109, 15);
		((Control)Label1).TabIndex = 168;
		Label1.Text = "Scan Review Folder";
		((Control)btnBrowse3).Location = new Point(565, 71);
		((Control)btnBrowse3).Name = "btnBrowse3";
		((Control)btnBrowse3).Size = new Size(116, 25);
		((Control)btnBrowse3).TabIndex = 167;
		((ButtonBase)btnBrowse3).Text = "Browse";
		((ButtonBase)btnBrowse3).UseVisualStyleBackColor = true;
		((Control)txtReview).Enabled = false;
		((Control)txtReview).Location = new Point(151, 71);
		((Control)txtReview).Name = "txtReview";
		((Control)txtReview).Size = new Size(401, 23);
		((Control)txtReview).TabIndex = 166;
		Label2.AutoSize = true;
		((Control)Label2).Location = new Point(14, 136);
		((Control)Label2).Name = "Label2";
		((Control)Label2).Size = new Size(135, 15);
		((Control)Label2).TabIndex = 164;
		Label2.Text = "Timer Interval (minutes)";
		((Control)txtInterval).Location = new Point(151, 131);
		((Control)txtInterval).Name = "txtInterval";
		((Control)txtInterval).Size = new Size(57, 23);
		((Control)txtInterval).TabIndex = 163;
		Label29.AutoSize = true;
		((Control)Label29).Location = new Point(15, 24);
		((Control)Label29).Name = "Label29";
		((Control)Label29).Size = new Size(134, 15);
		((Control)Label29).TabIndex = 161;
		Label29.Text = "Batch Scan Input Folder";
		((Control)btnBrowse2).Location = new Point(565, 21);
		((Control)btnBrowse2).Name = "btnBrowse2";
		((Control)btnBrowse2).Size = new Size(116, 25);
		((Control)btnBrowse2).TabIndex = 160;
		((ButtonBase)btnBrowse2).Text = "Browse";
		((ButtonBase)btnBrowse2).UseVisualStyleBackColor = true;
		((Control)txtIncoming).Enabled = false;
		((Control)txtIncoming).Location = new Point(151, 21);
		((Control)txtIncoming).Name = "txtIncoming";
		((Control)txtIncoming).Size = new Size(401, 23);
		((Control)txtIncoming).TabIndex = 159;
		Label10.AutoSize = true;
		((Control)Label10).Location = new Point(44, 50);
		((Control)Label10).Name = "Label10";
		((Control)Label10).Size = new Size(103, 15);
		((Control)Label10).TabIndex = 157;
		Label10.Text = "WinRx PDF Folder";
		((Control)btnBrowse1).Location = new Point(565, 46);
		((Control)btnBrowse1).Name = "btnBrowse1";
		((Control)btnBrowse1).Size = new Size(116, 25);
		((Control)btnBrowse1).TabIndex = 156;
		((ButtonBase)btnBrowse1).Text = "Browse";
		((ButtonBase)btnBrowse1).UseVisualStyleBackColor = true;
		((Control)txtPDF).Enabled = false;
		((Control)txtPDF).Location = new Point(151, 46);
		((Control)txtPDF).Name = "txtPDF";
		((Control)txtPDF).Size = new Size(401, 23);
		((Control)txtPDF).TabIndex = 155;
		((Control)Panel3).BackColor = Color.WhiteSmoke;
		Panel3.BorderStyle = (BorderStyle)1;
		((Control)Panel3).Controls.Add((Control)(object)readerResults);
		((Control)Panel3).Location = new Point(13, 14);
		((Control)Panel3).Name = "Panel3";
		((Control)Panel3).Size = new Size(690, 353);
		((Control)Panel3).TabIndex = 157;
		((TextBoxBase)readerResults).BackColor = Color.WhiteSmoke;
		((TextBoxBase)readerResults).BorderStyle = (BorderStyle)0;
		((Control)readerResults).Location = new Point(10, 7);
		((Control)readerResults).Name = "readerResults";
		((TextBoxBase)readerResults).ReadOnly = true;
		readerResults.ScrollBars = (RichTextBoxScrollBars)2;
		((Control)readerResults).Size = new Size(675, 337);
		((Control)readerResults).TabIndex = 3;
		readerResults.Text = "";
		ToolTip1.AutomaticDelay = 200;
		ToolTip1.AutoPopDelay = 20000;
		ToolTip1.InitialDelay = 200;
		ToolTip1.ReshowDelay = 40;
		ToolTip1.ToolTipIcon = (ToolTipIcon)1;
		ToolTip1.ToolTipTitle = "WinRxBatchScan Help";
		TimerCheckSQL.Interval = 300000;
		TimerDailyCheck.Enabled = true;
		TimerDailyCheck.Interval = 14400000;
		TimerDailyCheck.Tag = "";
		((ContainerControl)this).AutoScaleDimensions = new SizeF(7f, 15f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.LightSlateGray;
		((Form)this).ClientSize = new Size(716, 829);
		((Control)this).Controls.Add((Control)(object)Panel3);
		((Control)this).Controls.Add((Control)(object)Panel2);
		((Control)this).Controls.Add((Control)(object)btnSettings);
		((Control)this).Controls.Add((Control)(object)Panel1);
		((Control)this).Controls.Add((Control)(object)readerResultsTemp);
		((Control)this).Controls.Add((Control)(object)btnMin);
		((Control)this).Controls.Add((Control)(object)btnQuit);
		((Control)this).Controls.Add((Control)(object)btnProcess);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)txtBatchNum);
		((Control)this).Controls.Add((Control)(object)recognitionProgressBar);
		((Control)this).Font = new Font("Segoe UI Semibold", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Form)this).KeyPreview = true;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "MainForm";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Form1";
		((Control)Panel1).ResumeLayout(false);
		((Control)Panel2).ResumeLayout(false);
		((Control)Panel2).PerformLayout();
		((ISupportInitialize)numExpected).EndInit();
		((ISupportInitialize)numBlankSens).EndInit();
		((Control)Panel4).ResumeLayout(false);
		((Control)Panel4).PerformLayout();
		((ISupportInitialize)PictureBox1).EndInit();
		((ISupportInitialize)numScan).EndInit();
		((Control)Panel3).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	public MainForm()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		((Form)this).Load += MainForm_Load;
		((Control)this).Resize += Form1_Resize;
		((Form)this).FormClosing += MainForm_FormClosing;
		((Form)this).FormClosed += MainForm_FormClosed;
		components = null;
		readError = false;
		currentPDFFile = "";
		BarcodeGlobalSettings.RegisterBarcodeReader("Mark Wiebe", "support@arirx.ca", "kriZhlNaRHOmFaeZLVXBI5eX/5WsWVSL+RDSIYayyPx+VEyyUgKjY3I6u7vKVFwnv8z944WfbOWPbhwKfhSugGQTz/366g5VsIY8f5HjEIcgvBQQi0a+51aowFbkF2rlAiSYFsqaTGHE6r8TM2hqNaLpXzqUDkGb1fmIAIlSlAX4");
		ImagingGlobalSettings.RegisterImaging("Mark Wiebe", "support@arirx.ca", "bfBAGMpFhLHSC74fotbENM9vDd951RBCKFLDer+XBCcs0Y3zh6j0c7dJTbXBANh/rzMzY2LleZZnVRKbrtUd4PMN+658szoM4EjlW5gaNnmAaCBSwoCRtVS7+QETte9t5gysoAZJ20xPKSy/E99gVOCwAvBIdLnH2d4ZXXRwIGLc");
		ImagingGlobalSettings.RegisterPdfReader("xkJ0ynuD0yL9tlRcSdqpl8YDTaxlx1x0yYnXk68SnGicPNaLvrUS1lsRS5q9LgMXXkqlFmYiIxlwWgDNRuDg6/7pMKttIRdPaJo5bHT3V+bx+cUWN45Cei6fY5qmw7nOVzOcJx8Tw1N22i3nZyaFaZuvY0rDKffckDVyoOGSABdE");
		ImagingGlobalSettings.RegisterPdfWriter("NGdektrbwZV6FHIKmQCNDO4xOf6e0hHi38ga4vPtpbtxXdyv2bON+y7vR5oEvbfWYBJdy32CdQBqnx95RCZ+2JWgag0+0Qokh8PrYPl6RUyQBXN83Iqraaw9yffUKUQkwyLrRxzTtXEqtDuqHByY/BYE3HBnv50xpAtdNCcnwhUo");
		InitializeComponent();
		((Form)this).Text = subs._formText;
		try
		{
			string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().ManifestModule.FullyQualifiedName);
			directoryName = Path.GetDirectoryName(directoryName);
			directoryName = Path.GetDirectoryName(directoryName);
			directoryName = Path.GetDirectoryName(directoryName);
			directoryName = Path.Combine(directoryName, "Images");
			if (Directory.Exists(directoryName))
			{
				((FileDialog)openFileDialog).InitialDirectory = directoryName;
			}
			else
			{
				directoryName = Path.GetDirectoryName(directoryName);
				directoryName = Path.GetDirectoryName(directoryName);
				directoryName = Path.Combine(directoryName, "Images");
				if (Directory.Exists(directoryName))
				{
					((FileDialog)openFileDialog).InitialDirectory = directoryName;
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		subs._reader.Settings.ScanDirection = ScanDirection.Horizontal | ScanDirection.Vertical | ScanDirection.Angle45and135;
		subs._reader.Settings.ScanBarcodeTypes = BarcodeType.Code128 | BarcodeType.Code39;
		subs._reader.Settings.ScanInterval = 5;
		subs._reader.Settings.ExpectedBarcodes = 1;
		subs._reader.Progress += reader_Progress;
	}

	private void reader_Progress(object sender, BarcodeReaderProgressEventArgs e)
	{
		recognitionProgressBar.Value = e.Progress;
	}

	private IBarcodeInfo[] ReadCodes()
	{
		IBarcodeInfo[] result = null;
		if (subs._image != null)
		{
			subs._reader.Settings.AutomaticRecognition = true;
			subs._reader.Settings.MinConfidence = 90;
			((Control)readerResults).Refresh();
			result = subs._reader.ReadBarcodes(subs._image);
		}
		return result;
	}

	private string GetResults(IBarcodeInfo[] infos)
	{
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			if (infos.Length == 0)
			{
				stringBuilder.Append($"No barcodes found ({subs._reader.RecognizeTime.TotalMilliseconds} ms).");
			}
			else
			{
				stringBuilder.AppendLine($"Found {infos.Length} barcodes ({subs._reader.RecognizeTime.TotalMilliseconds} ms):");
				stringBuilder.AppendLine();
				int num = infos.Length - 1;
				for (int j = 0; j <= num; j++)
				{
					stringBuilder.AppendLine(GetBarcodeInfo(j, infos[j]));
				}
			}
			return stringBuilder.ToString();
		}
	}

	private string GetBarcodeInfo(int index, IBarcodeInfo info)
	{
		info.ShowNonDataFlagsInValue = true;
		string text = ((info.BarcodeInfoClass != BarcodeInfoClass.Barcode2D) ? info.Value : EciCharacterDecoder.Decode(info.ValueItems));
		if ((info.BarcodeType & BarcodeType.UPCE) != 0)
		{
			text += $" (UPC-E: {(info as UPCEANInfo).UPCEValue})";
		}
		if ((info.BarcodeType & BarcodeType.UPCA) != 0)
		{
			text += $" (UPC-A: {(info as UPCEANInfo).UPCAValue})";
		}
		string arg = ((info.Confidence != 101.0) ? (Math.Round(info.Confidence) + "%") : "N/A");
		if (info is BarcodeSubsetInfo)
		{
			if (info is AamvaBarcodeInfo)
			{
				AamvaBarcodeValue aamvaValue = ((AamvaBarcodeInfo)info).AamvaValue;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.AppendLine();
				stringBuilder.AppendLine($"Issuer identification number: {aamvaValue.Header.IssuerIdentificationNumber}");
				stringBuilder.AppendLine($"File type: {aamvaValue.Header.FileType}");
				stringBuilder.AppendLine($"AAMVA Version number: {aamvaValue.Header.VersionLevel} ({(int)aamvaValue.Header.VersionLevel})");
				stringBuilder.AppendLine($"Jurisdiction Version number: {aamvaValue.Header.JurisdictionVersionNumber}");
				stringBuilder.AppendLine();
				AamvaSubfile[] subfiles = aamvaValue.Subfiles;
				foreach (AamvaSubfile aamvaSubfile in subfiles)
				{
					stringBuilder.AppendLine($"[{aamvaSubfile.SubfileType}] subfile:");
					AamvaDataElement[] dataElements = aamvaSubfile.DataElements;
					foreach (AamvaDataElement aamvaDataElement in dataElements)
					{
						if (aamvaDataElement.Identifier.VersionLevel != AamvaVersionLevel.Undefined)
						{
							stringBuilder.Append($"  [{aamvaDataElement.Identifier.ID}] {aamvaDataElement.Identifier.Description}:");
						}
						else
						{
							stringBuilder.Append($"  [{aamvaDataElement.Identifier.ID}]:");
						}
						stringBuilder.AppendLine($" {aamvaDataElement.Value}");
					}
				}
				text = stringBuilder.ToString();
			}
			else
			{
				text = $"{RemoveSpecialCharacters(text)}{Environment.NewLine}Base value: {RemoveSpecialCharacters(((BarcodeSubsetInfo)info).BaseBarcodeInfo.Value)}";
			}
		}
		else
		{
			text = RemoveSpecialCharacters(text);
		}
		string arg2;
		if (info is StructuredAppendBarcodeInfo)
		{
			arg2 = $"{info.BarcodeType} (Reconstructed)";
		}
		else
		{
			arg2 = ((!(info is BarcodeSubsetInfo)) ? info.BarcodeType.ToString() : ((BarcodeSubsetInfo)info).BarcodeSubset.ToString());
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.AppendLine($"[{checked(index + 1)}:{arg2}]");
		stringBuilder2.AppendLine($"Value: {text}");
		stringBuilder2.AppendLine($"Confidence: {arg}");
		stringBuilder2.AppendLine($"Reading quality: {info.ReadingQuality}");
		stringBuilder2.AppendLine($"Threshold: {info.Threshold}");
		stringBuilder2.AppendLine($"Region: {info.Region}");
		return stringBuilder2.ToString();
	}

	private string RemoveSpecialCharacters(string text)
	{
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			if (text != null)
			{
				int num = text.Length - 1;
				for (int j = 0; j <= num; j++)
				{
					if (text[j] >= ' ' || text[j] == '\n' || text[j] == '\r' || text[j] == '\t')
					{
						stringBuilder.Append(text[j]);
					}
					else
					{
						stringBuilder.Append('?');
					}
				}
			}
			return stringBuilder.ToString();
		}
	}

	public void SplitPDFDocuments(string sourceDocumentFilename, params string[] resultDocumentsFilenames)
	{
		if (resultDocumentsFilenames.Length == 0)
		{
			return;
		}
		Vintasoft.Imaging.Pdf.PdfDocument pdfDocument = new Vintasoft.Imaging.Pdf.PdfDocument(sourceDocumentFilename);
		int num = Math.Min(resultDocumentsFilenames.Length, pdfDocument.Pages.Count);
		checked
		{
			Vintasoft.Imaging.Pdf.PdfDocument[] array = new Vintasoft.Imaging.Pdf.PdfDocument[num - 1 + 1];
			int num2 = array.Length - 1;
			for (int j = 0; j <= num2; j++)
			{
				array[j] = new Vintasoft.Imaging.Pdf.PdfDocument(resultDocumentsFilenames[j], FileMode.Create, PdfFormat.Pdf_14);
			}
			int num3 = 0;
			int num4 = (numtotalpages = pdfDocument.Pages.Count);
			while (num3 < num4)
			{
				int num5 = array.Length - 1;
				for (int k = 0; k <= num5; k++)
				{
					try
					{
						array[k].Pages.Add(pdfDocument.Pages[num3]);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + resultDocumentsFilenames[k] + " - " + ex2.ToString() + Environment.NewLine));
						ProjectData.ClearProjectError();
					}
					num3++;
					if (num3 >= num4)
					{
						break;
					}
				}
			}
			int num6 = array.Length - 1;
			for (int l = 0; l <= num6; l++)
			{
				try
				{
					array[l].SaveChanges();
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					((TextBoxBase)readerResults).AppendText("Error: Vintasoft image error - File: " + resultDocumentsFilenames[l] + " - " + ex4.ToString() + "\r\r");
					File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + resultDocumentsFilenames[l] + " - " + ex4.ToString() + Environment.NewLine));
					array[l].Dispose();
					((ServerComputer)MyProject.Computer).FileSystem.CopyFile(resultDocumentsFilenames[l], subs.pathBadBatchFiles + subs.GetFileName(resultDocumentsFilenames[l]), true);
					File.Delete(resultDocumentsFilenames[l]);
					ProjectData.ClearProjectError();
				}
				array[l].Dispose();
			}
			pdfDocument.Dispose();
		}
	}

	public bool IsBlank(string filename)
	{
		VintasoftImage vintasoftImage = new VintasoftImage(filename);
		IsImageBlankCommand isImageBlankCommand = new IsImageBlankCommand();
		isImageBlankCommand.MaxNoiseLevel = (float)(subs.blankPageSensitivity / 100.0);
		bool result;
		try
		{
			isImageBlankCommand.ExecuteInPlace(vintasoftImage);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			vintasoftImage.Dispose();
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Vintasoft bad image error: " + subs.GetFileName(filename) + Environment.NewLine));
			((TextBoxBase)readerResults).AppendText("Error: Vintasoft bad image error - File: " + subs.GetFileName(filename) + " moved to Review folder\r\r");
			result = false;
			ProjectData.ClearProjectError();
			goto IL_00c0;
		}
		vintasoftImage.Dispose();
		result = (isImageBlankCommand.Result ? true : false);
		goto IL_00c0;
		IL_00c0:
		return result;
	}

	private void OpenImage(string fileName)
	{
		CloseImage();
		try
		{
			using (File.OpenRead(fileName))
			{
			}
			if (Operators.CompareString(Path.GetExtension(fileName).ToLower(), ".pdf", TextCompare: false) == 0)
			{
				subs._image = subs._selectPdfPageForm.SelectImage(fileName);
			}
			else
			{
				subs._imageStream = File.OpenRead(fileName);
				subs._image = Image.FromStream(subs._imageStream);
			}
			if (subs._image == null)
			{
				return;
			}
			((Form)this).Text = subs._formText + " - " + Path.GetFileName(fileName);
		}
		catch (IOException ex)
		{
			ProjectData.SetProjectError(ex);
			IOException ex2 = ex;
			subs.workFileError = true;
			subs.workFileErrorMsg = ex2.Message;
			ProjectData.ClearProjectError();
			return;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			subs.workFileError = true;
			subs.workFileErrorMsg = "Image has unsupported format.";
			ProjectData.ClearProjectError();
			return;
		}
		subs._selectImageFrameForm.SelectFrame(subs._image);
	}

	private void CloseImage()
	{
		if (subs._image != null)
		{
			subs._image.Dispose();
			subs._image = null;
		}
		if (subs._imageStream != null)
		{
			subs._imageStream.Dispose();
			subs._imageStream = null;
		}
		((Form)this).Text = subs._formText;
	}

	public static void CombinePDFDocuments(string[] sourceDocuments, string resultDocument)
	{
		Vintasoft.Imaging.Pdf.PdfDocument pdfDocument = new Vintasoft.Imaging.Pdf.PdfDocument(resultDocument, FileMode.Create, new PdfFormat("1.4", compresedCrossReferenceTable: false, binaryFormat: true));
		checked
		{
			int num = sourceDocuments.Length - 1;
			for (int j = 0; j <= num; j++)
			{
				Vintasoft.Imaging.Pdf.PdfDocument pdfDocument2 = new Vintasoft.Imaging.Pdf.PdfDocument(sourceDocuments[j], readOnlyMode: true);
				pdfDocument.Pages.AddRange(pdfDocument2.Pages.ToArray());
				pdfDocument2.Dispose();
				pdfDocument.SaveChanges();
			}
			pdfDocument.Dispose();
		}
	}

	public void CheckScanJobs()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b10: Expected Obj, but got Unknown
		//IL_13c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d0: Expected Obj, but got Unknown
		//IL_1c6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c74: Expected Obj, but got Unknown
		//IL_1e19: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e23: Expected Obj, but got Unknown
		string text = "";
		TimerCheckPDFs.Enabled = false;
		try
		{
			subs.dt.Clear();
			subs.Adapter1 = new SqlDataAdapter("SELECT * FROM WINRXBATCHSCAN", subs.cn);
			((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
			subs.dt.Clear();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + ex2.ToString() + Environment.NewLine));
			SQLdisconnectMode();
			ProjectData.ClearProjectError();
			return;
		}
		try
		{
			subs.cmd.CommandText = "Update WINRXBATCHSCAN set LASTPING = '" + DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss") + "' WHERE sessionid = '" + subs.sessionID + "'";
			subs.cmd.ExecuteNonQuery();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + ex4.ToString() + Environment.NewLine));
			ProjectData.ClearProjectError();
		}
		checked
		{
			if ((Operators.CompareString(subs.pathPDF, "", TextCompare: false) != 0) & (Operators.CompareString(subs.pathIncoming, "", TextCompare: false) != 0))
			{
				if (!Directory.Exists(subs.pathPDF))
				{
					subs.ShowInterface();
					btnSettings.PerformClick();
					File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: PDF path not accessible: " + subs.pathPDF + Environment.NewLine));
					MessageBox.Show("PDF path not accessible: " + subs.pathPDF + "\rScans cannot be processed", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)16);
					return;
				}
				if (!Directory.Exists(subs.pathIncoming))
				{
					subs.ShowInterface();
					File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: Incoming path not accessible: " + subs.pathIncoming + Environment.NewLine));
					MessageBox.Show("PDF path not accessible: " + subs.pathIncoming, "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)16);
					return;
				}
				if (!Directory.Exists(subs.pathReview))
				{
					subs.ShowInterface();
					File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: Review path not accessible: " + subs.pathReview + Environment.NewLine));
					MessageBox.Show("PDF path not accessible: " + subs.pathReview, "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)16);
					return;
				}
				subs.datePathPDF = subs.pathPDF + "BatchScan\\" + Strings.Format(DateAndTime.Now, "yyyy-MM") + "\\";
				if (!Directory.Exists(subs.datePathPDF))
				{
					Directory.CreateDirectory(subs.datePathPDF);
				}
				((TextBoxBase)readerResults).AppendText(DateAndTime.Now.ToString() + ": Checking for PDF files to process\r");
				((Control)readerResults).Focus();
				try
				{
					((TextBoxBase)readerResults).ScrollToCaret();
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					ProjectData.ClearProjectError();
				}
				string searchPattern = "*.pdf";
				string[] files = Directory.GetFiles(subs.pathIncoming, searchPattern);
				bool flag = false;
				string[] array = files;
				string text3 = default;
				string value = default;
				string inp = default;
				string text11 = default;
				string text12 = default;
				string text13 = default;
				string text23 = default;
				string text24 = default;
				string text25 = default;
				for (int j = 0; j < array.Length; j++)
				{
					string text2 = array[j];
					try
					{
						int num = 0;
						int num2 = 0;
						int num3 = 0;
						int num4 = 0;
						if (!File.Exists(text2))
						{
							goto IL_2ec6;
						}
						DisableControls();
						flag = true;
						text3 = BatchNum.ToString("0000000") + "_" + subs.GetFileName(text2);
						text = subs.GetFileName(text2);
						((TextBoxBase)readerResults).AppendText(DateAndTime.Now.ToString() + " Found PDF file: " + text + ". Processing batch number " + BatchNum + "\r");
						((TextBoxBase)readerResultsTemp).AppendText("================================================================================\r");
						((TextBoxBase)readerResultsTemp).AppendText(DateAndTime.Now.ToString() + " Starting batch number " + BatchNum + " for PDF file: B_" + text3 + "\r");
						if (!chkDuplex2.Checked)
						{
							goto IL_05d0;
						}
						Vintasoft.Imaging.Pdf.PdfDocument pdfDocument = new Vintasoft.Imaging.Pdf.PdfDocument(text2);
						if ((unchecked(pdfDocument.Pages.Count % 2) != 0) & (pdfDocument.Pages.Count > 1))
						{
							pdfDocument.Dispose();
							((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text2, subs.pathOddPagesDuplexBatchFiles + subs.GetFileName(text2), true);
							if (File.Exists(text2))
							{
								File.Delete(text2);
							}
							((TextBoxBase)readerResultsTemp).AppendText(DateAndTime.Now.ToString() + "\rBatch file has odd number of pages. Moving to 'OddPagesDuplexBatchFiles' folder for review\r\r");
							File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + "Batch file has odd number of pages. Moving to 'OddPagesDuplexBatchFiles' folder for review" + Environment.NewLine));
							((TextBoxBase)readerResults).AppendText(readerResultsTemp.Text);
							continue;
						}
						pdfDocument.Dispose();
						goto IL_05d0;
						IL_2ec6:
						if (num < 0)
						{
							num = 0;
						}
						((TextBoxBase)readerResultsTemp).AppendText("\r");
						((TextBoxBase)readerResultsTemp).AppendText("Batch number " + BatchNum + " summary:\r\r");
						((TextBoxBase)readerResultsTemp).AppendText("     Total Pages In Batch: " + numtotalpages + "\r");
						((TextBoxBase)readerResultsTemp).AppendText("     Pages With Valid Barcodes: " + num + "\r");
						((TextBoxBase)readerResultsTemp).AppendText("     Review Pages: " + num3 + "\r");
						((TextBoxBase)readerResultsTemp).AppendText("     Error Pages: " + num4 + "\r");
						((TextBoxBase)readerResultsTemp).AppendText("     Blank Pages: " + num2 + "\r\r");
						((TextBoxBase)readerResultsTemp).AppendText(DateAndTime.Now.ToString() + " Batch number " + BatchNum + " processing complete.\r");
						((TextBoxBase)readerResultsTemp).AppendText("================================================================================\r\r");
						string text4 = DateAndTime.Now.ToString("MM-dd-yyyy HHmmss");
						string path = subs.pathLog + "Batch_" + BatchNum.ToString("0000000") + "_log " + text4 + ".txt";
						File.AppendAllText(path, readerResultsTemp.Text);
						((TextBoxBase)readerResults).AppendText(readerResultsTemp.Text);
						((Control)readerResults).Focus();
						try
						{
							((TextBoxBase)readerResults).ScrollToCaret();
						}
						catch (Exception projectError2)
						{
							ProjectData.SetProjectError(projectError2);
							ProjectData.ClearProjectError();
						}
						readerResultsTemp.Text = "";
						recognitionProgressBar.Value = 0;
						((Form)this).Text = subs._formText;
						EnableControls();
						goto IL_3502;
						IL_05d0:
						DateTime lastWriteTime = File.GetLastWriteTime(text2);
						string attachmentfilepath = "B_" + subs.GetFileName(text2);
						while (File.Exists(subs.pathBatchFiles + "B_" + text3))
						{
							BatchNum++;
							txtBatchNum.Text = BatchNum.ToString();
							txtBatchNumSet.Text = BatchNum.ToString();
							text3 = BatchNum.ToString("0000000") + "_" + subs.GetFileName(text2);
							((TextBoxBase)readerResultsTemp).AppendText(DateAndTime.Now.ToString() + " Batch file name already exists. Starting batch number " + BatchNum + " for PDF file: B_" + text3 + "\r");
						}
						try
						{
							((ServerComputer)MyProject.Computer).FileSystem.RenameFile(text2, text3);
						}
						catch (Exception ex5)
						{
							ProjectData.SetProjectError(ex5);
							Exception ex6 = ex5;
							File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + ex6.ToString() + Environment.NewLine));
							if (files.Length == 1)
							{
								((TextBoxBase)readerResults).AppendText(readerResultsTemp.Text);
								readerResultsTemp.Text = "";
								File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- " + subs.workFileErrorMsg + " - File: " + subs.GetFileName(text2) + " in use" + Environment.NewLine));
								((TextBoxBase)readerResults).AppendText("Error: file in use - File: " + subs.GetFileName(text2) + "\r\r");
								((Control)readerResults).Focus();
								try
								{
									((TextBoxBase)readerResults).ScrollToCaret();
								}
								catch (Exception projectError3)
								{
									ProjectData.SetProjectError(projectError3);
									ProjectData.ClearProjectError();
								}
								EnableControls();
								TimerCheckPDFs.Enabled = true;
								ProjectData.ClearProjectError();
								return;
							}
							ProjectData.ClearProjectError();
							continue;
						}
						text2 = subs.pathIncoming + text3;
						((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text2, subs.pathBatchFiles + "B_" + subs.GetFileName(text2), true);
						string[] files2 = Directory.GetFiles(subs.pathWork, searchPattern);
						string[] array2 = files2;
						foreach (string text5 in array2)
						{
							File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- file was not cleared from work folder - File: " + subs.GetFileName(text5) + " deleted" + Environment.NewLine));
							if (File.Exists(text5))
							{
								File.Delete(text5);
							}
						}
						files2 = Directory.GetFiles(subs.pathMulti, searchPattern);
						string[] array3 = files2;
						foreach (string text6 in array3)
						{
							File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- file was not cleared from work folder - File: " + subs.GetFileName(text6) + " deleted" + Environment.NewLine));
							if (File.Exists(text6))
							{
								File.Delete(text6);
							}
						}
						if (chkDuplex2.Checked)
						{
							subs.duplexMode2 = true;
						}
						StartPDFSplit(text2);
						if (File.Exists(text2))
						{
							File.Delete(text2);
						}
						subs.multiPageNum = 0;
						subs.backPageFileName = "";
						subs.frontPageFileName = "";
						subs.pageNum = 0;
						files2 = Directory.GetFiles(subs.pathWork, searchPattern);
						string[] array4 = files2;
						for (int m = 0; m < array4.Length; m++)
						{
							string text7 = array4[m];
							subs.lastFile = "";
							subs.hasRxBarcode = false;
							subs.pageNum++;
							subs.pageCount = files2.Length;
							if (!File.Exists(text7))
							{
								continue;
							}
							currentPDFFile = text7;
							OpenImage(text7);
							if (subs.workFileError)
							{
								num4++;
								File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- " + subs.workFileErrorMsg + " - File: " + subs.GetFileName(text7) + " moved to BadBatchFiles folder" + Environment.NewLine));
								((TextBoxBase)readerResults).AppendText("Error: " + subs.workFileErrorMsg + " - File: " + subs.GetFileName(text7) + " moved to BadBatchFiles folder\r\r");
								if (File.Exists(text7))
								{
									((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathBadBatchFiles + subs.GetFileName(text7), true);
									File.Delete(text7);
								}
								subs.workFileError = false;
								continue;
							}
							int num5 = 0;
							IBarcodeInfo[] array5;
							try
							{
								array5 = ReadCodes();
							}
							catch (Exception ex7)
							{
								ProjectData.SetProjectError(ex7);
								Exception ex8 = ex7;
								File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Vintasoft Read Error: File: " + subs.GetFileName(currentPDFFile) + " moved to BadBatchFiles folder" + Environment.NewLine));
								((TextBoxBase)readerResults).AppendText("Vintasoft Read Error: File: " + subs.GetFileName(currentPDFFile) + " moved to BadBatchFiles folder\r\r" + ex8.ToString() + "\r\r");
								if (File.Exists(currentPDFFile))
								{
									((ServerComputer)MyProject.Computer).FileSystem.CopyFile(currentPDFFile, subs.pathBadBatchFiles + subs.GetFileName(currentPDFFile), true);
									File.Delete(currentPDFFile);
								}
								((TextBoxBase)readerResults).AppendText(readerResultsTemp.Text);
								readerResultsTemp.Text = "";
								((Control)readerResults).Focus();
								try
								{
									((TextBoxBase)readerResults).ScrollToCaret();
								}
								catch (Exception projectError4)
								{
									ProjectData.SetProjectError(projectError4);
									ProjectData.ClearProjectError();
								}
								ProjectData.ClearProjectError();
								continue;
							}
							if (subs.duplexMode2)
							{
								if (unchecked(subs.pageNum % 2) != 0)
								{
									subs.twoPageDoc = false;
									subs.frontPage = true;
									subs.frontPageHasBarcode = false;
									subs.frontPageFileName = text7;
									subs.backPageFileName = "";
									subs.backPageHasBarcode = false;
									int num6 = 0;
									string text8 = text7;
									string text9 = "";
									int num7 = files2.Length - 1;
									for (num6 = 0; num6 <= num7; num6++)
									{
										if (Operators.CompareString(files2[num6].ToString(), text7, TextCompare: false) == 0 && num6 < files2.Length - 1)
										{
											text9 = files2[num6 + 1].ToString();
										}
									}
									if (File.Exists(text9))
									{
										if (!IsBlank(text8) & !IsBlank(text9))
										{
											subs.backPageFileName = text9;
											subs.twoPageDoc = true;
											((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text8, subs.pathDuplex + "P" + subs.multiPageNum.ToString("000") + "_" + subs.GetFileName(text8), true);
											((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text9, subs.pathDuplex + "P" + subs.multiPageNum.ToString("000") + "_" + subs.GetFileName(text9), true);
											File.Delete(text7);
											string[] files3 = Directory.GetFiles(subs.pathDuplex, "*.pdf");
											CombinePDFDocuments(files3, subs.pathWork + subs.GetFileName(text7));
											files3 = Directory.GetFiles(subs.pathDuplex, "*.pdf");
											string[] array6 = files3;
											foreach (string path2 in array6)
											{
												if (File.Exists(path2))
												{
													File.Delete(path2);
												}
											}
										}
										else if (IsBlank(text9))
										{
											num2++;
											if (File.Exists(text9))
											{
												File.Delete(text9);
												subs.twoPageDoc = false;
											}
											text9 = "";
										}
										else if (IsBlank(text8))
										{
											num2++;
											if (File.Exists(text8))
											{
												File.Delete(text8);
												subs.twoPageDoc = false;
												continue;
											}
										}
									}
								}
								else
								{
									subs.frontPage = false;
									subs.backPageHasBarcode = false;
									subs.backPageFileName = text7;
								}
							}
							if (array5.Length != 0)
							{
								((TextBoxBase)readerResultsTemp).AppendText("\r");
								((TextBoxBase)readerResultsTemp).AppendText("Document: " + subs.GetFileName(text7) + "\r");
								((TextBoxBase)readerResultsTemp).AppendText("     Bacodes found: " + array5.Length + "\r");
								if (subs.frontPage)
								{
									subs.frontPageHasBarcode = true;
								}
								else
								{
									subs.backPageHasBarcode = true;
								}
								int num8 = array5.Length - 1;
								for (int num9 = 0; num9 <= num8; num9++)
								{
									IBarcodeInfo barcodeInfo = array5[num9];
									value = barcodeInfo.Value;
									if (Strings.Len(value) > 4 && Operators.CompareString(value.Substring(0, 3), "FP-", TextCompare: false) == 0)
									{
										subs.multiPage = true;
										subs.duplexMode2 = false;
									}
								}
								int num10 = array5.Length - 1;
								string text10;
								for (int num11 = 0; num11 <= num10; num11++)
								{
									IBarcodeInfo barcodeInfo2 = array5[num11];
									int num12 = 0;
									string left = "";
									text10 = "";
									num12 = array5.Length;
									inp = subs.GetFileName(attachmentfilepath) + " " + lastWriteTime;
									text11 = "WinRxBatchScan";
									((TextBoxBase)readerResultsTemp).AppendText("     Barcode " + (num11 + 1) + " of " + array5.Length + ": " + barcodeInfo2.Value + "\r");
									value = barcodeInfo2.Value;
									if (Strings.Len(value) > 4)
									{
										if (Regex.IsMatch(value.Substring(0, 1), "[A-Z]") & Regex.IsMatch(value.Substring(1, 1), "[A-Z]") & Regex.IsMatch(value.Substring(2, 1), "[A-Z]") & Regex.IsMatch(value.Substring(3, 1), "[A-Z]") & Versioned.IsNumeric(value.Substring(4, 1)))
										{
											text10 = value.Substring(0, 4);
											num5++;
											left = "DOCUMENTS";
										}
										else
										{
											if (Operators.CompareString(value.Substring(0, 3), "FP-", TextCompare: false) == 0)
											{
												subs.multiPage = true;
												text10 = "MULTIPAGE";
												num5++;
												text12 = value.Substring(3, 4);
												text13 = value.Substring(7);
											}
											if (Operators.CompareString(value.Substring(0, 3), "LP-", TextCompare: false) == 0)
											{
												text10 = "MULTIPAGE";
												subs.lastPage = true;
												if (!subs.multiPage)
												{
													((TextBoxBase)readerResultsTemp).AppendText("     Last page barcode (LP-) found with no first page barcode. Please make sure multipage barcodes are scanned in the correct order.\r");
												}
												else
												{
													num5++;
												}
											}
										}
									}
									else if (Strings.Len(value) < 3)
									{
										continue;
									}
									if (Operators.CompareString(text10, "MULTIPAGE", TextCompare: false) != 0)
									{
										if (Operators.CompareString(left, "DOCUMENTS", TextCompare: false) != 0)
										{
											if ((Operators.CompareString(value.Substring(0, 1), "R", TextCompare: false) == 0) & Versioned.IsNumeric(value.Substring(1, 1)))
											{
												text10 = "PRESCRIPTION";
												num5++;
												subs.hasRxBarcode = true;
											}
											if ((Operators.CompareString(value.Substring(0, 1), "C", TextCompare: false) == 0) & Versioned.IsNumeric(value.Substring(1, 1)))
											{
												text10 = "CONSULT";
												num5++;
											}
											if ((Operators.CompareString(value.Substring(0, 1), "N", TextCompare: false) == 0) & Versioned.IsNumeric(value.Substring(1, 1)))
											{
												text10 = "NARCOTIC";
												num5++;
											}
											if (Versioned.IsNumeric(value) & (Strings.Len(value) == 7))
											{
												text10 = "SIGNATURE";
												num5++;
											}
											if (Operators.CompareString(text10, "", TextCompare: false) != 0)
											{
												((TextBoxBase)readerResultsTemp).AppendText("     Barcode type: " + text10 + "\r");
												subs.dt.Clear();
												subs.Adapter1 = new SqlDataAdapter("SELECT SCBAR FROM SCANS WHERE SCBAR = '" + value + "'", subs.cn);
												((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
												subs.scanExists = false;
												if (subs.dt.Rows.Count > 0)
												{
													if (Operators.CompareString(subs.pdfOverwrite, "True", TextCompare: false) == 0)
													{
														subs.cmd.CommandText = "DELETE FROM SCANS WHERE SCBAR = '" + value + "'";
														subs.cmd.ExecuteNonQuery();
													}
													else if (Operators.CompareString(subs.pdfOverwrite, "False", TextCompare: false) == 0)
													{
														subs.scanExists = true;
													}
													else if (Operators.CompareString(subs.pdfOverwrite, "Append", TextCompare: false) == 0)
													{
														subs.scanExists = true;
													}
												}
												string text14 = "BatchScan\\" + Strings.Format(DateAndTime.Now, "yyyy-MM") + "\\" + subs.DblQ(subs.GetFileName(text7));
												try
												{
													if ((subs.duplexMode2 & !subs.frontPage) && (subs.frontPageHasBarcode | subs.backPageHasBarcode))
													{
														if (File.Exists(text7) & subs.twoPageDoc)
														{
															File.Delete(text7);
														}
														text14 = ((!subs.twoPageDoc) ? ("BatchScan\\" + Strings.Format(DateAndTime.Now, "yyyy-MM") + "\\" + subs.DblQ(subs.GetFileName(text7))) : ("BatchScan\\" + Strings.Format(DateAndTime.Now, "yyyy-MM") + "\\" + subs.DblQ(subs.GetFileName(subs.frontPageFileName))));
													}
													if (Operators.CompareString(subs.pdfOverwrite, "False", TextCompare: false) != 0)
													{
														int num13 = 0;
														if (subs.scanExists)
														{
															num13 = 99;
														}
														subs.cmd.CommandText = "INSERT INTO SCANS (SCBAR, SCFILE, SCDATE, SCBATCHNUM, SCTYPE, SCSOURCE, SCSOURCEFILE, SCORDER) values ('" + value + "','" + text14 + "','" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + "'," + Conversions.ToString(BatchNum) + ",'" + text10 + "','" + text11 + "','" + subs.DblQ(inp) + "'," + Conversions.ToString(num13) + ")";
														subs.cmd.ExecuteNonQuery();
													}
													else if (subs.scanExists)
													{
														subs.cmd.CommandText = "INSERT INTO SCANSCHECK (SCBAR, SCFILE, SCDATE, SCBATCHNUM, SCTYPE, SCSOURCE, SCSOURCEFILE) values ('" + value + "','" + text14 + "','" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + "'," + Conversions.ToString(BatchNum) + ",'" + text10 + "','" + text11 + "','" + subs.DblQ(inp) + "')";
														subs.cmd.ExecuteNonQuery();
													}
													else
													{
														subs.cmd.CommandText = "INSERT INTO SCANS (SCBAR, SCFILE, SCDATE, SCBATCHNUM, SCTYPE, SCSOURCE, SCSOURCEFILE) values ('" + value + "','" + text14 + "','" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + "'," + Conversions.ToString(BatchNum) + ",'" + text10 + "','" + text11 + "','" + subs.DblQ(inp) + "')";
														subs.cmd.ExecuteNonQuery();
													}
												}
												catch (Exception ex9)
												{
													ProjectData.SetProjectError(ex9);
													Exception ex10 = ex9;
													File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + text14 + " - " + ex10.ToString() + Environment.NewLine));
													ProjectData.ClearProjectError();
												}
											}
											else
											{
												((TextBoxBase)readerResultsTemp).AppendText("     Barcode type: UNKNOWN\r");
											}
										}
										else
										{
											string text15 = "BatchScan\\" + Strings.Format(DateAndTime.Now, "yyyy-MM") + "\\" + subs.DblQ(subs.GetFileName(text7));
											((TextBoxBase)readerResultsTemp).AppendText("     Barcode type: " + text10 + "\r");
											string text16 = ((value.Substring(4).Length <= 13) ? value.Substring(4) : value.Substring(4, 13));
											if (subs.duplexMode2 & !subs.frontPage)
											{
												if ((subs.frontPageHasBarcode | subs.backPageHasBarcode) & subs.twoPageDoc)
												{
													if (File.Exists(text7))
													{
														File.Delete(text7);
													}
													if (!subs.frontPageHasBarcode & subs.twoPageDoc & (Operators.CompareString(text10, "FREQ", TextCompare: false) == 0))
													{
														text7 = subs.frontPageFileName;
													}
													text15 = "BatchScan\\" + Strings.Format(DateAndTime.Now, "yyyy-MM") + "\\" + subs.DblQ(subs.GetFileName(subs.frontPageFileName));
												}
												else
												{
													text15 = "BatchScan\\" + Strings.Format(DateAndTime.Now, "yyyy-MM") + "\\" + subs.DblQ(subs.GetFileName(text7));
												}
											}
											subs.cmd.CommandText = "INSERT INTO DOCUMENTS (DTNUM, DTNAME, DTDATE, DTBATCHNUM, DTTYPE, DTSOURCE, DTSOURCEFILE) values ('" + text16 + "','" + text15 + "','" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + "'," + Conversions.ToString(BatchNum) + ",'" + text10 + "','" + text11 + "','" + subs.DblQ(inp) + "')";
											subs.cmd.ExecuteNonQuery();
											if (Operators.CompareString(text10, "FREQ", TextCompare: false) == 0)
											{
												((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.datePathPDF + subs.GetFileName(text7), true);
												ProcessFDAfile("FDA", subs.datePathPDF + subs.GetFileName(text7), text16);
											}
											if (Operators.CompareString(text10, "INOC", TextCompare: false) == 0)
											{
												subs.dt.Clear();
												subs.Adapter1 = new SqlDataAdapter("SELECT * FROM RX WHERE (str(RXNUM) + rtrim(RXBR)) = '" + text16 + "'", subs.cn);
												((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
												if (subs.dt.Rows.Count > 0)
												{
													double num14 = 0.0;
													num14 = Conversions.ToDouble(subs.dt.Rows[0]["RXDAYS"]);
													string text17 = Conversions.ToString(subs.dt.Rows[0]["RXPANUM"]);
													string text18 = Conversions.ToString(subs.dt.Rows[0]["RXDIN"]);
													string text19 = Conversions.ToString(subs.dt.Rows[0]["RXDRUG"]);
													string text20 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(subs.dt.Rows[0]["RXDEA"], "/"), subs.dt.Rows[0]["RXCOLLEGE"]));
													string text21 = DateTime.Now.ToString("yyyyddMM HH:mm");
													string text22 = DateTime.Now.AddDays(num14).ToString("yyyyddMM HH:mm");
													subs.dt.Clear();
													subs.Adapter1 = new SqlDataAdapter("SELECT * FROM DRUG WHERE DGDIN = '" + text18 + "'", subs.cn);
													((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
													if (subs.dt.Rows.Count > 0)
													{
														text23 = "";
														if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["DGLOT"])))
														{
															text23 = Conversions.ToString(subs.dt.Rows[0]["DGLOT"]);
														}
														if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["DGCATEGORY"])))
														{
															if (Operators.ConditionalCompareObjectEqual(subs.dt.Rows[0]["DGCATEGORY"], "ImmsBC", TextCompare: false))
															{
																if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["DGMARKINGS"])))
																{
																	text24 = Conversions.ToString(Operators.ConcatenateObject("*", subs.dt.Rows[0]["DGMARKINGS"]));
																}
															}
															else if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["DGMARKINGS"])))
															{
																text24 = Conversions.ToString(subs.dt.Rows[0]["DGMARKINGS"]);
															}
														}
													}
													subs.dt.Clear();
													subs.Adapter1 = new SqlDataAdapter("SELECT * FROM BRANCH", subs.cn);
													((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
													if (subs.dt.Rows.Count > 0)
													{
														text25 = Conversions.ToString(subs.dt.Rows[0]["BRDESC"]);
													}
													subs.cmd.CommandText = "INSERT INTO VACCINEHISTORY (VAXPHN, VAXNAME,VAXPROVIDER,VAXTYPE,VAXDIN,VAXLOT,VAXPRACT,VAXDATENEXT,VAXDATEGIVEN) VALUES ('" + text17 + "','" + text19 + "','" + text25 + "','" + text24 + "','" + text18 + "','" + text23 + "','" + text20 + "','" + text22 + "','" + text21 + "')";
													subs.cmd.ExecuteNonQuery();
												}
											}
										}
									}
									if (subs.multiPage)
									{
										if (Operators.CompareString(subs.lastFile, text7, TextCompare: false) != 0)
										{
											subs.multiPageNum++;
											((TextBoxBase)readerResultsTemp).AppendText("     Multi-Page Document Page: " + subs.multiPageNum + "  File: " + subs.GetFileName(text7) + "\r");
											((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathMulti + "P" + subs.multiPageNum.ToString("000") + "_" + subs.GetFileName(text7), true);
										}
										subs.lastFile = text7;
									}
								}
								((TextBoxBase)readerResultsTemp).AppendText("     Valid WinRx Barcodes found: " + Conversions.ToString(num5) + "\r");
								if (num5 > 0)
								{
									num++;
									if (subs.duplexMode & subs.hasRxBarcode)
									{
										int num15 = 0;
										string text26 = text7;
										string text27 = "";
										int num16 = files2.Length - 1;
										for (num15 = 0; num15 <= num16; num15++)
										{
											if (Operators.CompareString(files2[num15].ToString(), text7, TextCompare: false) == 0 && num15 < files2.Length - 1)
											{
												text27 = files2[num15 + 1].ToString();
											}
										}
										if (File.Exists(text27))
										{
											if (IsBlank(text27))
											{
												num2++;
												if (File.Exists(text27))
												{
													File.Delete(text27);
												}
											}
											else
											{
												subs.backPageFileName = text27;
												((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text26, subs.pathDuplex + "P" + subs.multiPageNum.ToString("000") + "_" + subs.GetFileName(text26), true);
												((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text27, subs.pathDuplex + "P" + subs.multiPageNum.ToString("000") + "_" + subs.GetFileName(text27), true);
												File.Delete(text7);
												string[] files4 = Directory.GetFiles(subs.pathDuplex, "*.pdf");
												CombinePDFDocuments(files4, subs.pathWork + subs.GetFileName(text7));
												files4 = Directory.GetFiles(subs.pathDuplex, "*.pdf");
												string[] array7 = files4;
												foreach (string path3 in array7)
												{
													if (File.Exists(path3))
													{
														File.Delete(path3);
													}
												}
											}
										}
									}
									if ((array5.Length == 1) & (Strings.Len(value) > 4))
									{
										if ((Operators.CompareString(value.Substring(0, 3), "FP-", TextCompare: false) != 0) & (Operators.CompareString(value.Substring(0, 3), "LP-", TextCompare: false) != 0))
										{
											if (subs.duplexMode2)
											{
												if (File.Exists(subs.frontPageFileName) & subs.twoPageDoc)
												{
													((ServerComputer)MyProject.Computer).FileSystem.CopyFile(subs.frontPageFileName, subs.datePathPDF + subs.GetFileName(subs.frontPageFileName), true);
													File.Delete(subs.frontPageFileName);
												}
												else if (File.Exists(text7) & !subs.twoPageDoc)
												{
													((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.datePathPDF + subs.GetFileName(text7), true);
													File.Delete(text7);
												}
											}
											else if (File.Exists(text7))
											{
												((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.datePathPDF + subs.GetFileName(text7), true);
												File.Delete(text7);
											}
										}
										else if (File.Exists(text7))
										{
											File.Delete(text7);
										}
									}
									else if (subs.duplexMode2)
									{
										if (File.Exists(subs.frontPageFileName) & subs.twoPageDoc)
										{
											((ServerComputer)MyProject.Computer).FileSystem.CopyFile(subs.frontPageFileName, subs.datePathPDF + subs.GetFileName(subs.frontPageFileName), true);
											File.Delete(subs.frontPageFileName);
										}
										else if (File.Exists(text7) & !subs.twoPageDoc)
										{
											((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.datePathPDF + subs.GetFileName(text7), true);
											File.Delete(text7);
										}
									}
									else if (File.Exists(text7))
									{
										((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.datePathPDF + subs.GetFileName(text7), true);
										File.Delete(text7);
									}
								}
								else if (subs.multiPage)
								{
									subs.multiPageNum++;
									num++;
									((TextBoxBase)readerResultsTemp).AppendText("\r");
									((TextBoxBase)readerResultsTemp).AppendText("Document: " + subs.GetFileName(text7) + "\r");
									((TextBoxBase)readerResultsTemp).AppendText("     Multi-Page Document Page: " + subs.multiPageNum + "  File: " + subs.GetFileName(text7) + "\r");
									((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathMulti + "P" + subs.multiPageNum.ToString("000") + "_" + subs.GetFileName(text7), true);
									if (File.Exists(text7))
									{
										File.Delete(text7);
									}
								}
								else
								{
									if (!subs.duplexMode & !subs.duplexMode2)
									{
										num3++;
										if (!IsBlank(text7))
										{
											((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathReview + subs.GetFileName(text7), true);
										}
										if (File.Exists(text7))
										{
											File.Delete(text7);
										}
									}
									if (subs.duplexMode)
									{
										if (Operators.CompareString(subs.backPageFileName, text7, TextCompare: false) != 0)
										{
											num3++;
											if (!IsBlank(text7))
											{
												((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathReview + subs.GetFileName(text7), true);
											}
											if (File.Exists(text7))
											{
												File.Delete(text7);
											}
										}
										else if (File.Exists(text7))
										{
											File.Delete(text7);
										}
									}
									if (subs.duplexMode2)
									{
										if (subs.frontPage)
										{
											subs.frontPageHasBarcode = false;
										}
										else
										{
											subs.backPageHasBarcode = false;
										}
										if ((!subs.frontPage & !subs.frontPageHasBarcode & !subs.backPageHasBarcode) | (subs.frontPage & (Operators.CompareString(subs.backPageFileName, "", TextCompare: false) == 0) & !subs.frontPageHasBarcode))
										{
											if (File.Exists(text7))
											{
												if (!IsBlank(text7))
												{
													if (!File.Exists(subs.frontPageFileName))
													{
														num3++;
														((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathReview + subs.GetFileName(text7), true);
													}
													else if (subs.frontPage & (Operators.CompareString(subs.backPageFileName, "", TextCompare: false) == 0) & !subs.frontPageHasBarcode)
													{
														num3++;
														((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathReview + subs.GetFileName(text7), true);
													}
												}
												else
												{
													num2++;
												}
												File.Delete(text7);
											}
											if (File.Exists(subs.frontPageFileName))
											{
												num3++;
												((ServerComputer)MyProject.Computer).FileSystem.CopyFile(subs.frontPageFileName, subs.pathReview + subs.GetFileName(subs.frontPageFileName), true);
												File.Delete(subs.frontPageFileName);
											}
										}
										if (!subs.frontPage & File.Exists(text7))
										{
											File.Delete(text7);
										}
									}
								}
								if (!subs.multiPage || !subs.lastPage)
								{
									continue;
								}
								subs.multiPage = false;
								subs.lastPage = false;
								string[] files5 = Directory.GetFiles(subs.pathMulti, "*.pdf");
								string text28 = subs.GetFileName(text7).Substring(0, Strings.Len(subs.GetFileName(text7)) - 9) + "_MP" + subs.multiPageNum.ToString("000") + ".pdf";
								CombinePDFDocuments(files5, subs.datePathPDF + text28);
								string[] array8 = files5;
								foreach (string path4 in array8)
								{
									if (File.Exists(path4))
									{
										File.Delete(path4);
									}
								}
								text10 = text12;
								((TextBoxBase)readerResultsTemp).AppendText("     " + subs.multiPageNum + " Page Document: " + subs.GetFileName(text28) + "\r");
								((TextBoxBase)readerResultsTemp).AppendText("     Barcode type: " + text10 + "\r");
								string text29 = "BatchScan\\" + Strings.Format(DateAndTime.Now, "yyyy-MM") + "\\" + subs.DblQ(subs.GetFileName(text28));
								subs.cmd.CommandText = "INSERT INTO DOCUMENTS (DTNUM, DTNAME, DTDATE, DTBATCHNUM, DTTYPE, DTSOURCE, DTSOURCEFILE) values ('" + text13 + "','" + text29 + "','" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + "'," + Conversions.ToString(BatchNum) + ",'" + text10 + "','" + text11 + "','" + subs.DblQ(inp) + "')";
								subs.cmd.ExecuteNonQuery();
								if (chkDuplex2.Checked)
								{
									subs.duplexMode2 = true;
								}
							}
							else if (!subs.multiPage)
							{
								if (IsBlank(text7) & !subs.duplexMode2)
								{
									num2++;
									if (File.Exists(text7))
									{
										File.Delete(text7);
									}
									continue;
								}
								if (!subs.duplexMode & !subs.duplexMode2)
								{
									if (!IsBlank(text7))
									{
										num3++;
										((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathReview + subs.GetFileName(text7), true);
									}
									else
									{
										num2++;
									}
									if (File.Exists(text7))
									{
										File.Delete(text7);
									}
								}
								if (subs.duplexMode)
								{
									if (Operators.CompareString(subs.backPageFileName, text7, TextCompare: false) != 0)
									{
										if (!IsBlank(text7))
										{
											num3++;
											((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathReview + subs.GetFileName(text7), true);
										}
										else
										{
											num2++;
										}
										if (File.Exists(text7))
										{
											File.Delete(text7);
										}
									}
									else if (File.Exists(text7) & subs.duplexMode)
									{
										File.Delete(text7);
									}
								}
								if (!subs.duplexMode2)
								{
									continue;
								}
								if ((!subs.frontPage & !subs.frontPageHasBarcode & !subs.backPageHasBarcode) | (subs.frontPage & (Operators.CompareString(subs.backPageFileName, "", TextCompare: false) == 0) & !subs.frontPageHasBarcode))
								{
									if (File.Exists(text7))
									{
										if (!IsBlank(text7))
										{
											if (!File.Exists(subs.frontPageFileName))
											{
												num3++;
												((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathReview + subs.GetFileName(text7), true);
											}
											else if (subs.frontPage & (Operators.CompareString(subs.backPageFileName, "", TextCompare: false) == 0) & !subs.frontPageHasBarcode)
											{
												num3++;
												((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathReview + subs.GetFileName(text7), true);
											}
										}
										else
										{
											num2++;
										}
										File.Delete(text7);
									}
									if (File.Exists(subs.frontPageFileName))
									{
										num3++;
										((ServerComputer)MyProject.Computer).FileSystem.CopyFile(subs.frontPageFileName, subs.pathReview + subs.GetFileName(subs.frontPageFileName), true);
										File.Delete(subs.frontPageFileName);
									}
								}
								if (!subs.frontPage & File.Exists(text7))
								{
									File.Delete(text7);
								}
							}
							else if (IsBlank(text7))
							{
								num2++;
								if (File.Exists(text7) && !subs.duplexMode2)
								{
									File.Delete(text7);
								}
							}
							else
							{
								subs.multiPageNum++;
								num++;
								((TextBoxBase)readerResultsTemp).AppendText("\r");
								((TextBoxBase)readerResultsTemp).AppendText("Document: " + subs.GetFileName(text7) + "\r");
								((TextBoxBase)readerResultsTemp).AppendText("     Multi-Page Document Page: " + subs.multiPageNum + "  File: " + subs.GetFileName(text7) + "\r");
								((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text7, subs.pathMulti + "P" + subs.multiPageNum.ToString("000") + "_" + subs.GetFileName(text7), true);
								if (File.Exists(text7))
								{
									File.Delete(text7);
								}
							}
						}
						if (subs.multiPage)
						{
							((TextBoxBase)readerResultsTemp).AppendText("Batch Error: first page (FP) barcode with no last page (LP) barcode in batch \r\r");
							subs.multiPage = false;
						}
						goto IL_2ec6;
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						((TextBoxBase)readerResults).AppendText(readerResultsTemp.Text);
						readerResultsTemp.Text = "";
						((Control)readerResults).Focus();
						try
						{
							((TextBoxBase)readerResults).ScrollToCaret();
						}
						catch (Exception projectError5)
						{
							ProjectData.SetProjectError(projectError5);
							ProjectData.ClearProjectError();
						}
						File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + ex12.ToString() + Environment.NewLine));
						EnableControls();
						if (File.Exists(subs.pathIncoming + text3))
						{
							((ServerComputer)MyProject.Computer).FileSystem.CopyFile(subs.pathIncoming + text3, subs.pathBadBatchFiles + subs.GetFileName(subs.pathIncoming + text3), true);
							try
							{
								File.Delete(subs.pathIncoming + text3);
							}
							catch (Exception projectError6)
							{
								ProjectData.SetProjectError(projectError6);
								ProjectData.ClearProjectError();
							}
							((TextBoxBase)readerResults).AppendText("Error: " + ex12.Message.ToString() + "\r");
							((TextBoxBase)readerResults).AppendText("PDF file: " + text3 + " moved to BadBatchFiles folder\r");
							((TextBoxBase)readerResults).AppendText("================================================================================\r\r");
						}
						else
						{
							((TextBoxBase)readerResults).AppendText("PDF file: " + text + " Error: " + ex12.Message.ToString() + "\r\r");
							File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + ex12.ToString() + Environment.NewLine));
						}
						string[] files6 = Directory.GetFiles(subs.pathWork, "*.pdf");
						string[] array9 = files6;
						foreach (string text30 in array9)
						{
							File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- " + subs.workFileErrorMsg + " - File: " + subs.GetFileName(text30) + " moved to BadBatchFiles folder" + Environment.NewLine));
							((TextBoxBase)readerResults).AppendText("Error: file was not cleared from work folder - File: " + subs.GetFileName(text30) + " moved to BadBatchFiles folder\r\r");
							if (File.Exists(text30))
							{
								((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text30, subs.pathBadBatchFiles + subs.GetFileName(text30), true);
								File.Delete(text30);
							}
						}
						files6 = Directory.GetFiles(subs.pathMulti, "*.pdf");
						string[] array10 = files6;
						foreach (string text31 in array10)
						{
							File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- " + subs.workFileErrorMsg + " - File: " + subs.GetFileName(text31) + " moved to BadBatchFiles folder" + Environment.NewLine));
							((TextBoxBase)readerResults).AppendText("Error: file was not cleared from work folder - File: " + subs.GetFileName(text31) + " moved to BadBatchFiles folder\r\r");
							if (File.Exists(text31))
							{
								((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text31, subs.pathBadBatchFiles + subs.GetFileName(text31), true);
								File.Delete(text31);
							}
						}
						((Control)readerResults).Focus();
						try
						{
							((TextBoxBase)readerResults).ScrollToCaret();
						}
						catch (Exception projectError7)
						{
							ProjectData.SetProjectError(projectError7);
							ProjectData.ClearProjectError();
						}
						ProjectData.ClearProjectError();
						goto IL_3502;
					}
					continue;
					IL_3502:
					BatchNum++;
					txtBatchNum.Text = BatchNum.ToString();
					txtBatchNumSet.Text = BatchNum.ToString();
				}
				if (!flag)
				{
					((TextBoxBase)readerResults).AppendText("No PDF files to process.\r\r");
					TimerCheckPDFs.Enabled = false;
					string[] files7 = Directory.GetFiles(subs.pathWork, searchPattern);
					string[] array11 = files7;
					foreach (string text32 in array11)
					{
						File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- file was not cleared from work folder - File: " + subs.GetFileName(text32) + " moved to BadBatchFiles folder" + Environment.NewLine));
						if (File.Exists(text32))
						{
							((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text32, subs.pathBadBatchFiles + subs.GetFileName(text32), true);
							File.Delete(text32);
						}
					}
					files7 = Directory.GetFiles(subs.pathMulti, searchPattern);
					string[] array12 = files7;
					foreach (string text33 in array12)
					{
						File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- file was not cleared from work folder - File: " + subs.GetFileName(text33) + " moved to BadBatchFiles folder" + Environment.NewLine));
						if (File.Exists(text33))
						{
							((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text33, subs.pathBadBatchFiles + "\\archive\\" + subs.GetFileName(text33), true);
							File.Delete(text33);
						}
					}
					string[] files8 = Directory.GetFiles(subs.pathBadBatchFiles, searchPattern);
					string[] array13 = files8;
					foreach (string text34 in array13)
					{
						if (File.Exists(text34))
						{
							subs.clearBadFolder = true;
							((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text34, subs.pathIncoming + subs.GetFileName(text34), true);
							File.Delete(text34);
						}
					}
					if (subs.clearBadFolder)
					{
						CheckScanJobs();
						files8 = Directory.GetFiles(subs.pathBadBatchFiles, searchPattern);
						string[] array14 = files8;
						foreach (string text35 in array14)
						{
							if (File.Exists(text35))
							{
								subs.clearBadFolder = true;
								((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text35, subs.pathBadBatchFiles + "\\archive\\" + subs.GetFileName(text35), true);
								File.Delete(text35);
							}
						}
					}
					subs.clearBadFolder = false;
					TimerCheckPDFs.Enabled = true;
					((Control)readerResults).Focus();
					try
					{
						((TextBoxBase)readerResults).ScrollToCaret();
					}
					catch (Exception projectError8)
					{
						ProjectData.SetProjectError(projectError8);
						ProjectData.ClearProjectError();
					}
				}
			}
			EnableControls();
			TimerCheckPDFs.Enabled = true;
		}
	}

	public void EnableControls()
	{
		((Control)btnBrowse1).Enabled = true;
		((Control)btnBrowse2).Enabled = true;
		((Control)btnBrowse3).Enabled = true;
		((Control)btnLogHistory).Enabled = true;
		((Control)btnProcess).Enabled = true;
		((Control)btnQuit).Enabled = true;
		((Control)btnError).Enabled = true;
		((Control)btnView).Enabled = true;
		((Control)btnLogHistory).Enabled = true;
		((Control)btnRedo).Enabled = true;
		((Control)btnReview).Enabled = true;
		((Control)btnOrphan).Enabled = true;
		((Control)btnSettings).Enabled = true;
		((Control)btnSaveSettings).Enabled = true;
		((Control)btnKeycode).Enabled = true;
		((Control)btnOdd).Enabled = true;
		((Control)btnMin).Enabled = true;
	}

	public void DisableControls()
	{
		((Control)btnBrowse1).Enabled = false;
		((Control)btnBrowse2).Enabled = false;
		((Control)btnBrowse3).Enabled = false;
		((Control)btnLogHistory).Enabled = false;
		((Control)btnProcess).Enabled = false;
		((Control)btnQuit).Enabled = false;
		((Control)btnError).Enabled = false;
		((Control)btnView).Enabled = false;
		((Control)btnLogHistory).Enabled = false;
		((Control)btnRedo).Enabled = false;
		((Control)btnReview).Enabled = false;
		((Control)btnOrphan).Enabled = false;
		((Control)btnSettings).Enabled = false;
		((Control)btnSaveSettings).Enabled = false;
		((Control)btnKeycode).Enabled = false;
		((Control)btnOdd).Enabled = false;
		((Control)btnMin).Enabled = false;
	}

	private void StartPDFSplit(string pdffilename)
	{
		Vintasoft.Imaging.Pdf.PdfDocument pdfDocument = new Vintasoft.Imaging.Pdf.PdfDocument(pdffilename);
		int num = 0;
		int count = pdfDocument.Pages.Count;
		List<string> list = new List<string>();
		int count2 = pdfDocument.Pages.Count;
		checked
		{
			for (int j = 1; j <= count2; j++)
			{
				list.Add(subs.pathWork + subs.GetFileName(pdffilename).Substring(0, Strings.Len(subs.GetFileName(pdffilename)) - 4) + "_P" + Strings.Format(j, "000").ToString() + ".PDF");
			}
			string[] resultDocumentsFilenames = list.ToArray();
			pdfDocument.Dispose();
			SplitPDFDocuments(pdffilename, resultDocumentsFilenames);
		}
	}

	private void btnBrowse2_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		FolderBrowserDialog val = new FolderBrowserDialog();
		val.Description = "Select a folder";
		if ((int)((CommonDialog)val).ShowDialog() == 1)
		{
			txtIncoming.Text = val.SelectedPath + "\\";
		}
	}

	private async void checkKeycode()
	{
		string licenseCode = default;
		CryptoLicense cryptoLicense;
		double num2;
		do
		{
			string validationKey = "AMAAMACMpZ3lndBuneViCJOzYifMYXR4QNdyQ/nNOMh3AGSFYflAsPgaOsbsZf7mUYsAH/sDAAEAAQ==";
			string path = "\\winrx\\WinRxBatchScan.licx";
			if (File.Exists(path))
			{
				StreamReader streamReader = new StreamReader(path);
				licenseCode = streamReader.ReadLine();
				streamReader.Close();
			}
			else
			{
				File.AppendAllText(path, "");
			}
			cryptoLicense = new CryptoLicense(licenseCode, validationKey);
			if (cryptoLicense.Status != LicenseStatus.Valid)
			{
				if (DateTime.Compare(cryptoLicense.DateExpires, DateAndTime.Now) <= 0)
				{
					lblLic.Text = "LICENSE EXPIRED: " + Strings.Format(cryptoLicense.DateExpires, "MMM-dd-yyyy");
					((Control)lblLic).ForeColor = Color.Red;
					((Control)lblMsg).Visible = true;
					lblMsg.Text = "Contact Helpcomputer Software support";
				}
				else
				{
					lblLic.Text = "License validation failed. Invalid keycode.";
					((Control)lblLic).ForeColor = Color.Red;
					((Control)lblMsg).Visible = true;
					lblMsg.Text = "Contact Helpcomputer Software support";
				}
				validcode = false;
				DisableControls();
				TimerCheckPDFs.Enabled = false;
				((Control)btnQuit).Enabled = true;
				((Control)btnKeycode).Enabled = true;
				((Control)this).Height = 875;
				((ButtonBase)btnSettings).Text = "Hide Settings";
			}
			else
			{
				validcode = true;
				double num = DateAndTime.DateDiff(DateInterval.Day, DateAndTime.Now.Date, cryptoLicense.DateExpires);
				if (!(num < 8.0))
				{
				}
			}
			num2 = DateAndTime.DateDiff(DateInterval.Day, DateAndTime.Now.Date, cryptoLicense.DateExpires);
		}
		while ((!validcode | (num2 < 40.0)) && await CheckOnlineKeycode.CheckForKeycode());
		if (validcode)
		{
			lblLic.Text = "License expires: " + Strings.Format(cryptoLicense.DateExpires, "MMM-dd-yyyy");
			((Control)lblLic).ForeColor = Color.Black;
			lblMsg.Text = "";
			EnableControls();
			TimerCheckPDFs.Enabled = true;
		}
	}

	private void MainForm_Load(object sender, EventArgs e)
	{
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected Obj, but got Unknown
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected Obj, but got Unknown
		subs.WinRxConnect();
		LoadSettings();
		checkKeycode();
		LinkLabel1.Links.Add(0, 24, (object)"helpcomputersoftware.com");
		if (validcode)
		{
			EnableControls();
			((Form)this).WindowState = (FormWindowState)1;
			((Control)this).Hide();
			configImport();
			Task task = Task.Run([SpecialName] () => CheckBatchFilesFolder());
			if (chkAutoUpdate.Checked)
			{
				Task task2 = CheckForUpdates.UpdateWinRx();
			}
			string path = "\\winrx\\134";
			if (File.Exists(path))
			{
				File.Delete(path);
				string[] files = Directory.GetFiles(subs.pathBadBatchFiles, "*.pdf");
				string[] array = files;
				foreach (string text in array)
				{
					if (File.Exists(text))
					{
						((ServerComputer)MyProject.Computer).FileSystem.CopyFile(text, subs.pathBadBatchFiles + "\\archive\\" + subs.GetFileName(text), true);
						try
						{
							File.Delete(text);
						}
						catch (Exception projectError)
						{
							ProjectData.SetProjectError(projectError);
							ProjectData.ClearProjectError();
						}
					}
				}
			}
			path = "\\winrx\\importoldscans";
			if (File.Exists(path))
			{
				getOldScans();
				File.Delete(path);
			}
			subs.sessionID = DateTime.Now.ToString("ddMMyyyyHHmmss");
			string machineName = Environment.MachineName;
			string text2 = "\\winrx\\WinRxBatchScan.exe";
			DateTime dateTime = DateTime.Now.AddMinutes(-60.0);
			subs.cmd.CommandText = "DELETE FROM WINRXBATCHSCAN WHERE LASTPING < '" + dateTime.ToString("dd-MMM-yyyy HH:mm:ss") + "'";
			subs.cmd.ExecuteNonQuery();
			subs.dt.Clear();
			subs.Adapter1 = new SqlDataAdapter("SELECT * FROM WINRXBATCHSCAN", subs.cn);
			((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
			if (subs.dt.Rows.Count > 0)
			{
				File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- WinRxBatchScan already connected to the WinRx database from another profile or location?"));
			}
			subs.cmd.CommandText = "INSERT INTO WINRXBATCHSCAN (DEVICENAME, LASTPING, PATH, SESSIONID) \r\n            VALUES ('" + machineName + "','" + DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss") + "','" + text2 + "','" + subs.sessionID + "')";
			subs.cmd.ExecuteNonQuery();
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, (DateAndTime.Now.ToString() + " -- WinRxBatchScan 1.6.12 starting. Device: " + machineName + " Path: " + text2 + " SessionID: " + subs.sessionID) ?? ""));
			try
			{
				subs.dt.Clear();
				subs.Adapter1 = new SqlDataAdapter("SELECT TOP 1 SCORDER FROM SCANS", subs.cn);
				((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
			}
			catch (Exception projectError2)
			{
				ProjectData.SetProjectError(projectError2);
				MessageBox.Show("WinRxBatchScan has been updated but some table updates are missing. \r\rPlease run the WinRx v10 Update at arirx.ca to update the database and then try again.", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)16);
				((Form)this).Close();
				ProjectData.ClearProjectError();
			}
			subs.UpdateAppActivity();
		}
		else
		{
			DisableControls();
			TimerCheckPDFs.Enabled = false;
			((Control)btnQuit).Enabled = true;
			((Control)btnKeycode).Enabled = true;
			configImport();
			subs.ShowInterface();
		}
	}

	private void LoadSettings()
	{
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected Obj, but got Unknown
		if (!Directory.Exists("\\winrx\\WinRxBatchScan"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan");
		}
		if (!Directory.Exists("\\winrx\\WinRxBatchScan\\Log"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan\\Log");
		}
		subs.pathLog = "\\winrx\\WinRxBatchScan\\Log\\";
		if (!Directory.Exists("\\winrx\\WinRxBatchScan\\Review"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan\\Review");
		}
		if (!Directory.Exists("\\winrx\\WinRxBatchScan\\Work"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan\\Work");
		}
		subs.pathWork = "\\winrx\\WinRxBatchScan\\Work\\";
		if (!Directory.Exists("\\winrx\\WinRxBatchScan\\Work\\MultiPage\\"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan\\Work\\MultiPage\\");
		}
		subs.pathMulti = "\\winrx\\WinRxBatchScan\\Work\\MultiPage\\";
		if (!Directory.Exists("\\winrx\\WinRxBatchScan\\BatchFiles"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan\\BatchFiles");
		}
		subs.pathBatchFiles = "\\winrx\\WinRxBatchScan\\BatchFiles\\";
		if (!Directory.Exists("\\winrx\\WinRxBatchScan\\BadBatchFiles"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan\\BadBatchFiles");
		}
		subs.pathBadBatchFiles = "\\winrx\\WinRxBatchScan\\BadBatchFiles\\";
		if (!Directory.Exists("\\winrx\\WinRxBatchScan\\BadBatchFiles"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan\\BadBatchFiles");
		}
		subs.pathOddPagesDuplexBatchFiles = "\\winrx\\WinRxBatchScan\\OddPagesDuplexBatchFiles\\";
		if (!Directory.Exists("\\winrx\\WinRxBatchScan\\Incoming"))
		{
			Directory.CreateDirectory("\\winrx\\WinRxBatchScan\\Incoming");
		}
		subs.pathDuplex = subs.pathMulti + "duplex\\";
		if (!Directory.Exists(subs.pathDuplex))
		{
			Directory.CreateDirectory(subs.pathDuplex);
		}
		string path = "\\winrx\\cfgPDF";
		if (File.Exists(path))
		{
			StreamReader streamReader = new StreamReader(path);
			txtPDF.Text = streamReader.ReadLine();
			subs.pathPDF = txtPDF.Text;
			subs.datePathPDF = subs.pathPDF;
			streamReader.Close();
		}
		path = "\\winrx\\cfgScan";
		if (File.Exists(path))
		{
			StreamReader streamReader2 = new StreamReader(path);
			txtIncoming.Text = streamReader2.ReadLine();
			subs.pathIncoming = txtIncoming.Text;
			streamReader2.Close();
		}
		path = "\\winrx\\cfgErrors";
		if (File.Exists(path))
		{
			StreamReader streamReader3 = new StreamReader(path);
			txtReview.Text = streamReader3.ReadLine();
			subs.pathReview = txtReview.Text;
			streamReader3.Close();
		}
		subs.dt.Clear();
		subs.Adapter1 = new SqlDataAdapter("SELECT T.name AS TableName, C.name AS ColumnName FROM sys.tables AS T INNER JOIN sys.columns AS C ON C.object_id = T.object_id WHERE T.name = 'SCANS' AND C.name = 'SCBATCHNUM'", subs.cn);
		((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
		if (subs.dt.Rows.Count == 0)
		{
			try
			{
				subs.cmd.CommandText = "ALTER TABLE DOCUMENTS ADD DTBATCHNUM FLOAT";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE DOCUMENTS ADD DTSOURCE VARCHAR(20)";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE DOCUMENTS ADD DTSOURCEFILE VARCHAR(150)";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE DOCUMENTS ALTER COLUMN DTNAME VARCHAR(150)";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE SCANS ADD SCBATCHNUM FLOAT";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE SCANS ADD SCTYPE VARCHAR(20)";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE SCANS ADD SCSOURCE VARCHAR(20)";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE SCANS ADD SCSOURCEFILE VARCHAR(150)";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE SCANS ALTER COLUMN SCFILE VARCHAR(150)";
				subs.cmd.ExecuteNonQuery();
				subs.cmd.CommandText = "ALTER TABLE SCANS ALTER COLUMN SCBAR VARCHAR(30)";
				subs.cmd.ExecuteNonQuery();
				if (Operators.CompareString(subs.pathPDF, "", TextCompare: false) != 0)
				{
					subs.cmd.CommandText = "Update DOCUMENTS set DTNAME = RIGHT(DTNAME, CHARINDEX('\\', REVERSE(DTNAME)) -1) where CHARINDEX('" + subs.pathPDF + "',DTN AME) <> 0";
					subs.cmd.ExecuteNonQuery();
				}
				subs.cmd.CommandText = "Update scans set SCTYPE = iif(substring(scbar,1,1)='R','PRESCRIPTION',iif(substring(scbar,1,1)='C','CONSULT',iif(substring(scbar,1,1)='N','NARCOTIC','SIGNATURE'))) where sctype = '' or sctype is null";
				subs.cmd.ExecuteNonQuery();
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}
		try
		{
			subs.cmd.CommandText = "CREATE TABLE SCANSCHECK ([SCBAR] [varchar](70) NULL,[SCFILE] [varchar](150),[SCDATE] [DateTime],[SCBATCHNUM] [float],[SCTYPE] [varchar](20),[SCSOURCE] [varchar](60),[SCSOURCEFILE] [varchar](100))";
			subs.cmd.ExecuteNonQuery();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		try
		{
			subs.cmd.CommandText = "CREATE TABLE WINRXBATCHSCAN ([DEVICENAME] [nvarchar](50) NULL,[LASTPING] [datetime] NULL,[PATH] [nvarchar](250) NULL,[SESSIONID] [nvarchar](50) NULL)";
			subs.cmd.ExecuteNonQuery();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ProjectData.ClearProjectError();
		}
		((Component)(object)subs.Adapter1).Dispose();
		subs.dt.Clear();
	}

	public void configImport()
	{
		string text = "";
		string text2 = "";
		string path = "\\winrx\\batchscan.ini";
		checked
		{
			int num2 = default;
			if (File.Exists(path))
			{
				StreamReader streamReader = new StreamReader(path);
				while (streamReader.Peek() != -1)
				{
					string text3 = streamReader.ReadLine();
					if (Operators.CompareString(text3, "", TextCompare: false) != 0)
					{
						int num = Strings.InStr(text3, "=");
						text = text3.Substring(0, num - 1);
						text2 = text3.Substring(num, Strings.Len(text3) - num);
					}
					switch (text)
					{
					case "INTERVAL":
						Interval = Conversion.Val(text2);
						txtInterval.Text = Interval.ToString();
						TimerCheckPDFs.Interval = (int)Math.Round(Conversion.Val(Interval) * 60000.0);
						break;
					case "BATCHNO":
						txtBatchNumSet.Text = Conversion.Val(text2).ToString();
						num2 = (int)Math.Round(Conversion.Val(text2));
						break;
					case "SCANINTERVAL":
						numScan.Text = Conversions.ToString(Conversion.Val(text2));
						subs._reader.Settings.ScanInterval = (int)Math.Round(Conversion.Val(text2));
						break;
					case "BLANKSENSITIVITY":
						numBlankSens.Text = Conversions.ToString(Conversion.Val(text2));
						subs.blankPageSensitivity = Conversion.Val(text2);
						break;
					case "PAGEVIEWMODE":
						subs.pageViewMode = (int)Math.Round(Conversion.Val(text2));
						break;
					case "EXPECTEDBARCODES":
						numExpected.Text = Conversions.ToString(Conversion.Val(text2));
						subs._reader.Settings.ExpectedBarcodes = (int)Math.Round(Conversion.Val(text2));
						break;
					case "OVERWRITE":
						if (Operators.CompareString(text2, "Y", TextCompare: false) == 0)
						{
							chkOverwrite.Checked = true;
							subs.pdfOverwrite = "True";
						}
						if (Operators.CompareString(text2, "N", TextCompare: false) == 0)
						{
							chkOverwrite.Checked = false;
							subs.pdfOverwrite = "False";
						}
						if (Operators.CompareString(text2, "A", TextCompare: false) == 0)
						{
							chkOverwrite.Checked = true;
							chkOverwrite.CheckState = (CheckState)2;
							subs.pdfOverwrite = "Append";
						}
						break;
					case "AUTOUPDATE":
						if (Operators.CompareString(text2, "Y", TextCompare: false) == 0)
						{
							chkAutoUpdate.Checked = Conversions.ToBoolean("True");
						}
						else
						{
							chkAutoUpdate.Checked = Conversions.ToBoolean("False");
						}
						break;
					case "DUPLEX":
						if (Operators.CompareString(text2, "Y", TextCompare: false) == 0)
						{
							chkDuplex.Checked = false;
							subs.duplexMode = false;
							chkDuplex2.Checked = true;
							subs.duplexMode2 = true;
						}
						else
						{
							chkDuplex.Checked = false;
							subs.duplexMode = false;
							chkDuplex2.Checked = false;
							subs.duplexMode2 = false;
						}
						break;
					case "DUPLEX2":
						if ((Operators.CompareString(text2, "Y", TextCompare: false) == 0) | (chkDuplex2.Checked & subs.duplexMode2))
						{
							chkDuplex2.Checked = true;
							subs.duplexMode2 = true;
							chkDuplex.Checked = false;
							subs.duplexMode = false;
						}
						else
						{
							chkDuplex2.Checked = false;
							subs.duplexMode2 = false;
							chkDuplex.Checked = false;
							subs.duplexMode = false;
						}
						break;
					}
				}
				streamReader.Close();
			}
			if (num2 > GetBatchNum())
			{
				BatchNum = num2;
				txtBatchNum.Text = BatchNum.ToString();
				txtBatchNumSet.Text = txtBatchNum.Text;
			}
			else
			{
				txtBatchNum.Text = GetBatchNum().ToString();
				txtBatchNumSet.Text = txtBatchNum.Text;
			}
		}
	}

	public int GetBatchNum()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		BatchNum = 1;
		subs.dt.Clear();
		subs.Adapter1 = new SqlDataAdapter("Select MAX(SCBATCHNUM) As batchno FROM SCANS", subs.cn);
		((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
		checked
		{
			if (subs.dt.Rows.Count > 0 && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["batchno"])))
			{
				BatchNum = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["batchno"])) + 1.0);
			}
			((Component)(object)subs.Adapter1).Dispose();
			subs.dt.Clear();
			subs.Adapter1 = new SqlDataAdapter("Select MAX(DTBATCHNUM) As batchno FROM DOCUMENTS", subs.cn);
			((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
			if (subs.dt.Rows.Count > 0 && Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["batchno"])) && (double)(BatchNum - 1) < Conversion.Val(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["batchno"])))
			{
				BatchNum = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(subs.dt.Rows[0]["batchno"])) + 1.0);
			}
			((Component)(object)subs.Adapter1).Dispose();
			subs.dt.Clear();
			return BatchNum;
		}
	}

	private void TimerCheckPDFs_Tick(object sender, EventArgs e)
	{
		TimerCheckPDFs.Enabled = false;
		subs.UpdateAppActivity();
		CheckScanJobs();
		recognitionProgressBar.Value = 0;
		if (!TimerCheckSQL.Enabled)
		{
			TimerCheckPDFs.Enabled = true;
			return;
		}
		DisableControls();
		((Control)btnQuit).Enabled = true;
	}

	private void btnProcess_Click(object sender, EventArgs e)
	{
		TimerCheckPDFs.Enabled = false;
		CheckScanJobs();
		recognitionProgressBar.Value = 0;
		TimerCheckPDFs.Enabled = true;
	}

	private void btnMin_Click(object sender, EventArgs e)
	{
		((Form)this).WindowState = (FormWindowState)1;
		((Control)this).Hide();
	}

	private void btnQuit_Click(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((int)MessageBox.Show("Are you sure you want To quit the program?", "WinRxBatchScan", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
		{
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " quit button"));
			((Form)this).Close();
		}
	}

	private void Form1_Resize(object sender, EventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		if ((int)((Form)this).WindowState == 1)
		{
			NotifyIcon1.Visible = true;
			NotifyIcon1.BalloonTipTitle = "WinRxBatchScan";
			NotifyIcon1.BalloonTipText = "WinRxBatchScan will Continue running In the system tray";
			NotifyIcon1.ShowBalloonTip(1000);
			((Form)this).ShowInTaskbar = false;
		}
	}

	private void NotifyIcon1_Click(object sender, EventArgs e)
	{
		subs.ShowInterface();
	}

	private void btnLogHistory_Click(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		TimerCheckPDFs.Enabled = false;
		OpenFileDialog val = new OpenFileDialog();
		((FileDialog)val).Title = "Select Log File";
		((FileDialog)val).InitialDirectory = "C:" + subs.pathLog;
		((FileDialog)val).Filter = "All files (*.*)|*.*|Text files (*.txt)|*.txt";
		((FileDialog)val).FilterIndex = 2;
		((FileDialog)val).RestoreDirectory = true;
		if ((int)((CommonDialog)val).ShowDialog() == 1)
		{
			string fileName = ((FileDialog)val).FileName;
			Process.Start(fileName);
		}
		TimerCheckPDFs.Enabled = true;
	}

	private void btnView_Click(object sender, EventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		TimerCheckPDFs.Enabled = false;
		ViewScans viewScans = new ViewScans();
		((Form)viewScans).ShowDialog();
		recognitionProgressBar.Value = 0;
		TimerCheckPDFs.Enabled = true;
	}

	private void btnError_Click(object sender, EventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		TimerCheckPDFs.Enabled = false;
		if (File.Exists("\\winrx\\winrxbatchscanlog.txt"))
		{
			Process.Start("\\winrx\\winrxbatchscanlog.txt");
		}
		else
		{
			MessageBox.Show("No errors logged", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
		}
		TimerCheckPDFs.Enabled = true;
	}

	private void btnRedo_Click(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Invalid comparison between Unknown and I4
		TimerCheckPDFs.Enabled = false;
		OpenFileDialog val = new OpenFileDialog();
		((FileDialog)val).Title = "Select Batch File";
		((FileDialog)val).InitialDirectory = "C:" + subs.pathBatchFiles;
		((FileDialog)val).Filter = "All files (*.*)|*.*|PDF files (*.pdf)|*.pdf";
		((FileDialog)val).FilterIndex = 2;
		((FileDialog)val).RestoreDirectory = true;
		if ((int)((CommonDialog)val).ShowDialog() == 1)
		{
			string fileName = ((FileDialog)val).FileName;
			((ServerComputer)MyProject.Computer).FileSystem.CopyFile(fileName, subs.pathIncoming + subs.GetFileName(fileName), true);
			CheckScanJobs();
		}
		TimerCheckPDFs.Enabled = true;
	}

	private void btnReview_Click(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		subs.viewType = "Review";
		TimerCheckPDFs.Enabled = false;
		ViewReview viewReview = new ViewReview();
		((Form)viewReview).ShowDialog();
		TimerCheckPDFs.Enabled = true;
	}

	private void btnOrphan_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		TimerCheckPDFs.Enabled = false;
		if ((int)MessageBox.Show("Searching For orphaned files may take several minutes depending On how many PDF files are In the folder. Continue?", "WinRxBatchScan", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
		{
			subs.viewType = "Orphan";
			TimerCheckPDFs.Enabled = false;
			ViewReview viewReview = new ViewReview();
			((Form)viewReview).ShowDialog();
			TimerCheckPDFs.Enabled = true;
		}
		TimerCheckPDFs.Enabled = true;
	}

	private void btnBrowse1_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		FolderBrowserDialog val = new FolderBrowserDialog();
		val.Description = "Select a folder";
		if ((int)((CommonDialog)val).ShowDialog() == 1)
		{
			txtPDF.Text = val.SelectedPath + "\\";
		}
	}

	private void btnBrowse3_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Invalid comparison between Unknown and I4
		FolderBrowserDialog val = new FolderBrowserDialog();
		val.Description = "Select a folder";
		if ((int)((CommonDialog)val).ShowDialog() == 1)
		{
			txtReview.Text = val.SelectedPath + "\\";
		}
	}

	private void btnSettings_Click(object sender, EventArgs e)
	{
		if (((Control)this).Height > 485)
		{
			((Control)this).Height = 485;
			((ButtonBase)btnSettings).Text = "Settings";
		}
		else
		{
			((Control)this).Height = 875;
			((ButtonBase)btnSettings).Text = "Hide Settings";
		}
	}

	private void btnSaveSettings_Click(object sender, EventArgs e)
	{
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Invalid comparison between Unknown and I4
		string path;
		if (Operators.CompareString(txtIncoming.Text, "", TextCompare: false) != 0)
		{
			path = "\\winrx\\cfgScan";
			subs.pathIncoming = txtIncoming.Text;
			if (File.Exists(path))
			{
				StreamWriter streamWriter = new StreamWriter(path);
				streamWriter.Write(subs.pathIncoming);
				streamWriter.Close();
			}
			else
			{
				FileStream fileStream = File.Create(path);
				fileStream.Close();
				StreamWriter streamWriter2 = new StreamWriter(path);
				streamWriter2.Write(subs.pathIncoming);
				streamWriter2.Close();
			}
		}
		if (Operators.CompareString(txtReview.Text, "", TextCompare: false) != 0)
		{
			path = "\\winrx\\cfgErrors";
			subs.pathReview = txtReview.Text;
			if (File.Exists(path))
			{
				StreamWriter streamWriter3 = new StreamWriter(path);
				streamWriter3.Write(subs.pathReview);
				streamWriter3.Close();
			}
			else
			{
				FileStream fileStream2 = File.Create(path);
				fileStream2.Close();
				StreamWriter streamWriter4 = new StreamWriter(path);
				streamWriter4.Write(subs.pathReview);
				streamWriter4.Close();
			}
		}
		if (Operators.CompareString(txtPDF.Text, "", TextCompare: false) != 0)
		{
			path = "\\winrx\\cfgPDF";
			subs.pathPDF = txtPDF.Text;
			if (File.Exists(path))
			{
				StreamWriter streamWriter5 = new StreamWriter(path);
				streamWriter5.Write(subs.pathPDF);
				streamWriter5.Close();
			}
			else
			{
				FileStream fileStream3 = File.Create(path);
				fileStream3.Close();
				StreamWriter streamWriter6 = new StreamWriter(path);
				streamWriter6.Write(subs.pathPDF);
				streamWriter6.Close();
			}
		}
		if (!Versioned.IsNumeric(txtInterval.Text))
		{
			MessageBox.Show("Interval must be a valid number", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
			txtInterval.Text = "1";
		}
		if (Conversion.Val(txtInterval.Text) < 0.1)
		{
			MessageBox.Show("Interval must be at least 0.1 minute Or longer", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
			txtInterval.Text = "1";
		}
		path = "\\winrx\\batchscan.ini";
		checked
		{
			if (File.Exists(path))
			{
				string text = path;
				string[] array = File.ReadAllLines(path);
				int batchNum = GetBatchNum();
				int num = (int)Math.Round(Conversion.Val(txtBatchNumSet.Text));
				if (batchNum > num)
				{
					MessageBox.Show("Batch number must be " + GetBatchNum() + " Or greater\r\rReverting To Default value", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
					txtBatchNumSet.Text = GetBatchNum().ToString();
					txtBatchNum.Text = txtBatchNumSet.Text;
					BatchNum = GetBatchNum();
				}
				else
				{
					BatchNum = (int)Math.Round(Conversion.Val(txtBatchNumSet.Text));
					txtBatchNum.Text = txtBatchNumSet.Text;
				}
				array[0] = "INTERVAL=" + txtInterval.Text;
				array[1] = "BATCHNO=" + txtBatchNumSet.Text;
				array[2] = "SCANINTERVAL=" + numScan.Text;
				array[3] = "BLANKSENSITIVITY=" + numBlankSens.Text;
				array[4] = "PAGEVIEWMODE=" + Conversions.ToString(subs.pageViewMode);
				array[5] = "EXPECTEDBARCODES=" + numExpected.Text;
				if (!chkOverwrite.Checked)
				{
					array[6] = "OVERWRITE=N";
					subs.pdfOverwrite = "False";
				}
				if (chkOverwrite.Checked)
				{
					if (unchecked((int)chkOverwrite.CheckState) == 2)
					{
						array[6] = "OVERWRITE=A";
						subs.pdfOverwrite = "Append";
					}
					else
					{
						array[6] = "OVERWRITE=Y";
						subs.pdfOverwrite = "True";
					}
				}
				if (array.Length > 7)
				{
					if (chkAutoUpdate.Checked)
					{
						array[7] = "AUTOUPDATE=Y";
					}
					else
					{
						array[7] = "AUTOUPDATE=N";
					}
				}
				File.WriteAllLines(path, array);
				if (array.Length < 8)
				{
					if (chkAutoUpdate.Checked)
					{
						File.AppendAllText(path, "AUTOUPDATE=Y\r");
					}
					else
					{
						File.AppendAllText(path, "AUTOUPDATE=N\r");
					}
				}
				if (array.Length > 8)
				{
					if (chkDuplex.Checked)
					{
						array[8] = "DUPLEX=Y";
						subs.duplexMode = true;
					}
					else
					{
						array[8] = "DUPLEX=N";
						subs.duplexMode = false;
					}
				}
				if (array.Length < 9)
				{
					if (chkDuplex.Checked)
					{
						File.AppendAllText(path, "DUPLEX=Y\r");
						subs.duplexMode = true;
					}
					else
					{
						File.AppendAllText(path, "DUPLEX=N\r");
						subs.duplexMode = false;
					}
				}
				if (array.Length > 9)
				{
					if (chkDuplex2.Checked)
					{
						array[9] = "DUPLEX2=Y";
						subs.duplexMode2 = true;
					}
					else
					{
						array[9] = "DUPLEX2=N";
						subs.duplexMode2 = false;
					}
				}
				if (array.Length < 10)
				{
					if (chkDuplex2.Checked)
					{
						File.AppendAllText(path, "DUPLEX2=Y\r");
						subs.duplexMode2 = true;
					}
					else
					{
						File.AppendAllText(path, "DUPLEX2=N\r");
						subs.duplexMode2 = false;
					}
				}
				else
				{
					File.WriteAllLines(path, array);
				}
				TimerCheckPDFs.Interval = (int)Math.Round(Conversion.Val(txtInterval.Text) * 60000.0);
				subs.blankPageSensitivity = Conversion.Val(numBlankSens.Text);
				subs._reader.Settings.ScanInterval = (int)Math.Round(Conversion.Val(numScan.Text));
				subs._reader.Settings.ExpectedBarcodes = (int)Math.Round(Conversion.Val(numExpected.Text));
			}
			MessageBox.Show("Settings saved", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
		}
	}

	private void numScan_ValueChanged(object sender, EventArgs e)
	{
		if (decimal.Compare(numScan.Value, 0m) == 0)
		{
			numScan.Value = 1m;
		}
		if (decimal.Compare(numScan.Value, 255m) > 0)
		{
			numScan.Value = 255m;
		}
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		Process.Start("https://helpcomputersoftware.com");
	}

	private void txtBatchNumSet_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsNumber(e.KeyChar) && !char.IsControl(e.KeyChar))
		{
			e.KeyChar = '\0';
		}
	}

	private void txtInterval_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		TimerCheckPDFs.Enabled = false;
		keycode keycode2 = new keycode();
		((Form)keycode2).ShowDialog();
		checkKeycode();
		if (validcode)
		{
			TimerCheckPDFs.Enabled = true;
			LoadSettings();
			return;
		}
		TimerCheckPDFs.Enabled = false;
		DisableControls();
		((Control)btnSettings).Enabled = true;
		((Control)btnQuit).Enabled = true;
		((Control)btnKeycode).Enabled = true;
	}

	private object CheckBatchFilesFolder()
	{
		string searchPattern = "*.pdf";
		string[] files = Directory.GetFiles(subs.pathBatchFiles, searchPattern, SearchOption.TopDirectoryOnly);
		int num = 0;
		string[] array = files;
		foreach (string path in array)
		{
			DateTime lastWriteTime = File.GetLastWriteTime(path);
			if (DateTime.Compare(lastWriteTime, DateTime.Now.AddDays(-365.0)) < 0)
			{
				try
				{
					File.Delete(path);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				num = checked(num + 1);
			}
			if (num > 2000)
			{
				break;
			}
		}
		object result = default;
		return result;
	}

	private void getOldScans()
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		string searchPattern = "RX*.pdf";
		string[] files = Directory.GetFiles(subs.pathPDF, searchPattern, SearchOption.TopDirectoryOnly);
		int num = 0;
		string[] array = files;
		checked
		{
			foreach (string text in array)
			{
				if (subs.GetFileName(text).Length >= 17)
				{
					continue;
				}
				int length = subs.pathPDF.Length;
				string text2 = text.Substring(length);
				string text3 = "R" + text2.Substring(2, text2.Length - 6);
				subs.dt.Clear();
				((Component)(object)subs.Adapter1).Dispose();
				subs.Adapter1 = new SqlDataAdapter("SELECT * FROM SCANS WHERE SCBAR = '" + text3 + "'", subs.cn);
				((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
				if (subs.dt.Rows.Count == 0)
				{
					num++;
					try
					{
						subs.cmd.CommandText = "INSERT INTO SCANS (SCBAR, SCFILE, SCDATE, SCBATCHNUM, SCTYPE, SCSOURCE, SCSOURCEFILE) values ('" + text3 + "','" + subs.DblQ(subs.GetFileName(text2)) + "','" + Strings.Format(DateAndTime.Now, "yyyy-MM-dd HH:mm:ss.fff") + "',0,'PRESCRIPTION','WinRxBatchScan - Old Scans Import','')";
						subs.cmd.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + ex2.ToString() + Environment.NewLine));
						ProjectData.ClearProjectError();
					}
				}
			}
			try
			{
				subs.cmd.CommandText = "Update DOCUMENTS set DTNAME = RIGHT(DTNAME, CHARINDEX('\\', REVERSE(DTNAME)) -1) where CHARINDEX('" + subs.pathPDF + "',DTNAME) <> 0";
				subs.cmd.ExecuteNonQuery();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + ex4.ToString() + Environment.NewLine));
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		lblUpdate.Text = "";
		((Control)btnUpdate).Enabled = false;
		((Control)lblUpdate).Visible = true;
		((ButtonBase)btnUpdate).Text = "Please wait...";
		Task.Delay(2000).Wait();
		Task task = CheckForUpdates.UpdateWinRx();
		((ButtonBase)btnUpdate).Text = "Check For Update";
	}

	private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, (DateAndTime.Now.ToString() + " -- WinRxBatchScan 1.6.12 closing. SessionID: " + subs.sessionID) ?? ""));
			subs.cmd.CommandText = "DELETE FROM WINRXBATCHSCAN WHERE sessionid = '" + subs.sessionID + "'";
			subs.cmd.ExecuteNonQuery();
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	private void btnResetRunning_Click(object sender, EventArgs e)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		if ((int)MessageBox.Show("This should only be reset if you are sure there are no other instances of WinRxBatchScan running. Continue?", "WinRxBatchScan", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
		{
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, (DateAndTime.Now.ToString() + " -- WinRxBatchScan 1.6.12 reset running check. SessionID: " + subs.sessionID) ?? ""));
			subs.cmd.CommandText = "DELETE FROM WINRXBATCHSCAN";
			subs.cmd.ExecuteNonQuery();
			subs.sessionID = DateTime.Now.ToString("ddMMyyyyHHmmss");
			string machineName = Environment.MachineName;
			string text = "\\winrx\\WinRxBatchScan.exe";
			subs.cmd.CommandText = "INSERT INTO WINRXBATCHSCAN (DEVICENAME, LASTPING, PATH, SESSIONID) \r\n            VALUES ('" + machineName + "','" + DateTime.Now.ToString("dd-MMM-yyyy HH:mm:ss") + "','" + text + "','" + subs.sessionID + "')";
			subs.cmd.ExecuteNonQuery();
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, (DateAndTime.Now.ToString() + " -- WinRxBatchScan 1.6.12 starting. Device: " + machineName + " Path: " + text + " SessionID: " + subs.sessionID) ?? ""));
			EnableControls();
			((Control)btnMin).Enabled = true;
			TimerCheckPDFs.Enabled = true;
		}
	}

	private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("mailto:support@helpcomputersoftware.com");
		stringBuilder.Append("&subject=WinRxBatchScan Support");
		stringBuilder.Append("&body=");
		Process.Start(stringBuilder.ToString());
	}

	private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
	{
	}

	private void Panel2_Paint(object sender, PaintEventArgs e)
	{
	}

	private void chkDuplex_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chkDuplex2_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chkDuplex_Click(object sender, EventArgs e)
	{
		if (chkDuplex.Checked)
		{
			chkDuplex2.Checked = false;
		}
		else if (chkDuplex2.Checked)
		{
			chkDuplex.Checked = false;
		}
	}

	private void chkDuplex2_Click(object sender, EventArgs e)
	{
		if (chkDuplex2.Checked)
		{
			chkDuplex.Checked = false;
		}
		else if (chkDuplex.Checked)
		{
			chkDuplex2.Checked = false;
		}
	}

	private void SQLdisconnectMode()
	{
		TimerCheckPDFs.Enabled = false;
		TimerCheckSQL.Enabled = true;
	}

	private void TimerCheckSQL_Tick(object sender, EventArgs e)
	{
		try
		{
			subs.WinRxConnect();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- Error: " + ex2.ToString() + Environment.NewLine));
			((TextBoxBase)readerResults).AppendText(DateAndTime.Now.ToString() + ": Unable to connect to WinRx database. SQL connection error.\r\r");
			ProjectData.ClearProjectError();
			return;
		}
		File.AppendAllText("\\winrx\\winrxbatchscanlog.txt", string.Format("{0}{1}", Environment.NewLine, DateAndTime.Now.ToString() + " -- SQL connection re-established: " + Environment.NewLine));
		TimerCheckSQL.Enabled = false;
		EnableControls();
		TimerCheckPDFs.Enabled = true;
	}

	private void chkOverwrite_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void chkOverwrite_CheckStateChanged(object sender, EventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Invalid comparison between Unknown and I4
		if ((int)chkOverwrite.CheckState == 2)
		{
			lblOverwrite.Text = "If Scan Already Exists, Append";
		}
		if ((int)chkOverwrite.CheckState == 1)
		{
			lblOverwrite.Text = "If Scan Already Exists, Overwrite";
		}
		if ((int)chkOverwrite.CheckState == 0)
		{
			lblOverwrite.Text = "If Scan Already Exists, Overwrite";
		}
	}

	private void Button1_Click_2(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		TimerCheckPDFs.Enabled = false;
		if ((int)MessageBox.Show("Continue?", "WinRxBatchScan", (MessageBoxButtons)4, (MessageBoxIcon)32) == 6)
		{
			subs.viewType = "Missing";
			TimerCheckPDFs.Enabled = false;
			ViewReview viewReview = new ViewReview();
			((Form)viewReview).ShowDialog();
			TimerCheckPDFs.Enabled = true;
		}
		TimerCheckPDFs.Enabled = true;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		DataTable dataTable = new DataTable();
		subs.dt.Clear();
		((Component)(object)subs.Adapter1).Dispose();
		subs.Adapter1 = new SqlDataAdapter("SELECT * FROM SCANS where scdate > '2024-06-22'", subs.cn);
		((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
		checked
		{
			if (subs.dt.Rows.Count > 0)
			{
				foreach (DataRow row in subs.dt.Rows)
				{
					string text = row["SCFILE"].ToString();
					dataTable.Clear();
					((Component)(object)subs.Adapter1).Dispose();
					subs.Adapter1 = new SqlDataAdapter("SELECT * FROM SCANStemp where scfile = '" + text + "'", subs.cn);
					((DbDataAdapter)(object)subs.Adapter1).Fill(dataTable);
					if (dataTable.Rows.Count > 0)
					{
						string text2 = (Convert.ToInt32(text.Substring(text.Length - 7, 3)) - 1).ToString("000");
						string text3 = text.Substring(0, text.Length - 7);
						string text4 = text3 + text2 + ".PDF";
						subs.cmd.CommandText = "UPDATE SCANS set scfile = '" + text4 + "' where scfile = '" + text + "'";
						subs.cmd.ExecuteNonQuery();
					}
				}
			}
			MessageBox.Show("done", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
		}
	}

	private void btnOdd_Click(object sender, EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		subs.viewType = "Odd";
		TimerCheckPDFs.Enabled = false;
		ViewReview viewReview = new ViewReview();
		((Form)viewReview).ShowDialog();
		TimerCheckPDFs.Enabled = true;
	}

	private void btnKey_Click(object sender, EventArgs e)
	{
		Task task = CheckOnlineKeycode.CheckForKeycode();
	}

	public static bool ProcessFDAfile2(string usetype, string Fname)
	{
		bool result = default;
		return result;
	}

	private bool ProcessFDAfile(string usetype, string Fname, string PHN)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		if ((object)usetype != "FDA")
		{
			return false;
		}
		object obj = new DataTable();
		object instance = (object)new SqlDataAdapter("SELECT * FROM DOCUMENTS WHERE DTTYPE='FDA' AND DTNUM='" + PHN + "' ORDER BY DTDATE DESC", subs.cn);
		object[] array;
		bool[] array2;
		NewLateBinding.LateCall(instance, null, "Fill", array = new object[1] { obj }, null, null, array2 = new bool[1] { true }, IgnoreReturn: true);
		if (array2[0])
		{
			obj = RuntimeHelpers.GetObjectValue(array[0]);
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			return false;
		}
		string text = NewLateBinding.LateIndexGet(NewLateBinding.LateGet(obj, null, "Rows", new object[1] { 0 }, null, null, null), new object[1] { "DTNAME" }, null).ToString();
		if (!object.Equals(text.Substring(0, 3), "fda"))
		{
			return false;
		}
		string filename = subs.pathPDF + text;
		PdfLoadedDocument pdfLoadedDocument = new PdfLoadedDocument(Fname);
		PdfViewerControl pdfViewerControl = new PdfViewerControl();
		pdfViewerControl.Load(pdfLoadedDocument);
		Bitmap val = pdfViewerControl.ExportAsImage(0);
		int x = 0;
		int y = 460;
		int height = 200;
		int width = ((Image)val).Size.Width;
		Rectangle rectangle = new Rectangle(x, y, width, height);
		Bitmap val2 = val.Clone(rectangle, ((Image)val).PixelFormat);
		float horizontalResolution = ((Image)val2).HorizontalResolution;
		float verticalResolution = ((Image)val2).VerticalResolution;
		float width2 = (float)((Image)val2).Width * (72f / horizontalResolution);
		float height2 = (float)((Image)val2).Height * (72f / verticalResolution);
		PdfLoadedDocument pdfLoadedDocument2 = new PdfLoadedDocument(filename);
		PdfPage pdfPage = pdfLoadedDocument2.Pages.Add() as PdfPage;
		PdfGraphics graphics = pdfPage.Graphics;
		graphics.DrawImage(PdfImage.FromImage((Image)(object)val2), 0f, 0f, width2, height2);
		pdfLoadedDocument2.Save(filename);
		pdfLoadedDocument2.Close(completely: true);
		SqlCommand val3 = new SqlCommand("INSERT INTO ADAPTTXNS (PHN, STATE, FDA, TXNDATE) VALUES (@PHN, @STATE, @FDA, @TXNDATE)", subs.cn);
		val3.Parameters.AddWithValue("PHN", (object)PHN);
		val3.Parameters.AddWithValue("STATE", (object)"fda");
		val3.Parameters.AddWithValue("FDA", (object)Array.Empty<byte>());
		val3.Parameters.AddWithValue("TXNDATE", (object)DateTime.Now);
		val3.ExecuteNonQuery();
		pdfLoadedDocument2.Dispose();
		pdfLoadedDocument.Close(completely: true);
		pdfLoadedDocument.Dispose();
		((Image)val).Dispose();
		((Image)val2).Dispose();
		pdfViewerControl.Dispose();
		pdfViewerControl.Dispose();
		return true;
	}

	private void TimerDailyCheck_Tick(object sender, EventArgs e)
	{
		checkKeycode();
		if (validcode)
		{
			EnableControls();
			TimerCheckPDFs.Enabled = true;
			return;
		}
		DisableControls();
		TimerCheckPDFs.Enabled = false;
		((Control)btnQuit).Enabled = true;
		((Control)btnKeycode).Enabled = true;
		subs.ShowInterface();
	}
}

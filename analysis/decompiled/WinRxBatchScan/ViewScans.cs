using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Vintasoft.Barcode;
using Vintasoft.Barcode.BarcodeInfo;
using Vintasoft.Imaging.UI;
using Vintasoft.Imaging.Utils;

namespace WinRxBatchScan;

[DesignerGenerated]
public class ViewScans : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("dgvScans")]
	private DataGridView _dgvScans;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("imageViewer1")]
	private ImageViewer _imageViewer1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("viewerToolStrip")]
	private ToolStrip _viewerToolStrip;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("openButton")]
	private ToolStripButton _openButton;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("saveButton")]
	private ToolStripButton _saveButton;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("separator1")]
	private ToolStripSeparator _separator1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("firstPageButton")]
	private ToolStripButton _firstPageButton;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("previousPageButton")]
	private ToolStripButton _previousPageButton;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("selectedPageIndexTextBox")]
	private ToolStripTextBox _selectedPageIndexTextBox;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("slashLabel")]
	private ToolStripLabel _slashLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("pageCountLabel")]
	private ToolStripLabel _pageCountLabel;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("nextPageButton")]
	private ToolStripButton _nextPageButton;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lastPageButton")]
	private ToolStripButton _lastPageButton;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("toolStripSeparator3")]
	private ToolStripSeparator _toolStripSeparator3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("zoomStripComboBox")]
	private ToolStripComboBox _zoomStripComboBox;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("dgvDocs")]
	private DataGridView _dgvDocs;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnzoomout")]
	private Button _btnzoomout;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnzoomin")]
	private Button _btnzoomin;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Barcode")]
	private DataGridViewTextBoxColumn _Barcode;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("File")]
	private DataGridViewTextBoxColumn _File;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ScanDate")]
	private DataGridViewTextBoxColumn _ScanDate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Batch")]
	private DataGridViewTextBoxColumn _Batch;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Type")]
	private DataGridViewTextBoxColumn _Type;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("readerPictureBox")]
	private PictureBox _readerPictureBox;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnShowBarcodes")]
	private Button _btnShowBarcodes;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblFound")]
	private Label _lblFound;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReview")]
	private Button _btnReview;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtSearch")]
	private TextBox _txtSearch;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	public string lastFile;

	public string fn;

	public string fullfn;

	internal virtual DataGridView dgvScans
	{
		[CompilerGenerated]
		get
		{
			return _dgvScans;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected Obj, but got Unknown
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected Obj, but got Unknown
			DataGridViewCellEventHandler val = dgvScans_CellContentClick;
			DataGridViewCellEventHandler val2 = dgvScans_CellContentDoubleClick;
			DataGridViewCellEventHandler val3 = dgvScans_CellEnter;
			DataGridView val4 = _dgvScans;
			if (val4 != null)
			{
				val4.CellContentClick -= val;
				val4.CellContentDoubleClick -= val2;
				val4.CellEnter -= val3;
			}
			_dgvScans = value;
			val4 = _dgvScans;
			if (val4 != null)
			{
				val4.CellContentClick += val;
				val4.CellContentDoubleClick += val2;
				val4.CellEnter += val3;
			}
		}
	}

	protected virtual ImageViewer imageViewer1
	{
		[CompilerGenerated]
		get
		{
			return _imageViewer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_imageViewer1 = value;
		}
	}

	protected virtual ToolStrip viewerToolStrip
	{
		[CompilerGenerated]
		get
		{
			return _viewerToolStrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_viewerToolStrip = value;
		}
	}

	protected virtual ToolStripButton openButton
	{
		[CompilerGenerated]
		get
		{
			return _openButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_openButton = value;
		}
	}

	protected virtual ToolStripButton saveButton
	{
		[CompilerGenerated]
		get
		{
			return _saveButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_saveButton = value;
		}
	}

	protected virtual ToolStripSeparator separator1
	{
		[CompilerGenerated]
		get
		{
			return _separator1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_separator1 = value;
		}
	}

	protected virtual ToolStripButton firstPageButton
	{
		[CompilerGenerated]
		get
		{
			return _firstPageButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_firstPageButton = value;
		}
	}

	protected virtual ToolStripButton previousPageButton
	{
		[CompilerGenerated]
		get
		{
			return _previousPageButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_previousPageButton = value;
		}
	}

	protected virtual ToolStripTextBox selectedPageIndexTextBox
	{
		[CompilerGenerated]
		get
		{
			return _selectedPageIndexTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_selectedPageIndexTextBox = value;
		}
	}

	protected virtual ToolStripLabel slashLabel
	{
		[CompilerGenerated]
		get
		{
			return _slashLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_slashLabel = value;
		}
	}

	protected virtual ToolStripLabel pageCountLabel
	{
		[CompilerGenerated]
		get
		{
			return _pageCountLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_pageCountLabel = value;
		}
	}

	protected virtual ToolStripButton nextPageButton
	{
		[CompilerGenerated]
		get
		{
			return _nextPageButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_nextPageButton = value;
		}
	}

	protected virtual ToolStripButton lastPageButton
	{
		[CompilerGenerated]
		get
		{
			return _lastPageButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lastPageButton = value;
		}
	}

	protected virtual ToolStripSeparator toolStripSeparator3
	{
		[CompilerGenerated]
		get
		{
			return _toolStripSeparator3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_toolStripSeparator3 = value;
		}
	}

	protected virtual ToolStripComboBox zoomStripComboBox
	{
		[CompilerGenerated]
		get
		{
			return _zoomStripComboBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_zoomStripComboBox = value;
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

	internal virtual DataGridView dgvDocs
	{
		[CompilerGenerated]
		get
		{
			return _dgvDocs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected Obj, but got Unknown
			DataGridViewCellEventHandler val = dgvDocs_CellEnter;
			DataGridView val2 = _dgvDocs;
			if (val2 != null)
			{
				val2.CellEnter -= val;
			}
			_dgvDocs = value;
			val2 = _dgvDocs;
			if (val2 != null)
			{
				val2.CellEnter += val;
			}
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

	internal virtual RadioButton RadioButton2
	{
		[CompilerGenerated]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = RadioButton2_Click;
			RadioButton val = _RadioButton2;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_RadioButton2 = value;
			val = _RadioButton2;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[CompilerGenerated]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = RadioButton1_Click;
			RadioButton val = _RadioButton1;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_RadioButton1 = value;
			val = _RadioButton1;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnzoomout
	{
		[CompilerGenerated]
		get
		{
			return _btnzoomout;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnzoomout_Click;
			Button val = _btnzoomout;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnzoomout = value;
			val = _btnzoomout;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Button btnzoomin
	{
		[CompilerGenerated]
		get
		{
			return _btnzoomin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnzoomin_Click;
			Button val = _btnzoomin;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnzoomin = value;
			val = _btnzoomin;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual DataGridViewTextBoxColumn Barcode
	{
		[CompilerGenerated]
		get
		{
			return _Barcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Barcode = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn File
	{
		[CompilerGenerated]
		get
		{
			return _File;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_File = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn ScanDate
	{
		[CompilerGenerated]
		get
		{
			return _ScanDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ScanDate = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Batch
	{
		[CompilerGenerated]
		get
		{
			return _Batch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Batch = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Type
	{
		[CompilerGenerated]
		get
		{
			return _Type;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Type = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
	{
		[CompilerGenerated]
		get
		{
			return _DataGridViewTextBoxColumn5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_DataGridViewTextBoxColumn5 = value;
		}
	}

	internal virtual PictureBox readerPictureBox
	{
		[CompilerGenerated]
		get
		{
			return _readerPictureBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_readerPictureBox = value;
		}
	}

	internal virtual Button btnShowBarcodes
	{
		[CompilerGenerated]
		get
		{
			return _btnShowBarcodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = BtnShowBarcodes_Click;
			Button val = _btnShowBarcodes;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnShowBarcodes = value;
			val = _btnShowBarcodes;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	internal virtual Label lblFound
	{
		[CompilerGenerated]
		get
		{
			return _lblFound;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblFound = value;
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
			EventHandler eventHandler = BtnReview_Click;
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

	internal virtual TextBox txtSearch
	{
		[CompilerGenerated]
		get
		{
			return _txtSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSearch = value;
		}
	}

	internal virtual Button btnSearch
	{
		[CompilerGenerated]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = BtnSearch_Click;
			Button val = _btnSearch;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnSearch = value;
			val = _btnSearch;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	public ViewScans()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		((Form)this).Load += ViewScans_Load;
		((Control)this).Resize += ViewScans_Resize;
		((Form)this).FormClosing += ViewScans_FormClosing;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			((Form)this).Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void InitializeComponent()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected Obj, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected Obj, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected Obj, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected Obj, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected Obj, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected Obj, but got Unknown
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Expected Obj, but got Unknown
		//IL_06f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0703: Expected Obj, but got Unknown
		//IL_07b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Expected Obj, but got Unknown
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_084b: Expected Obj, but got Unknown
		//IL_09a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ab: Expected Obj, but got Unknown
		//IL_0a2c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a36: Expected Obj, but got Unknown
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Expected Obj, but got Unknown
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2a: Expected Obj, but got Unknown
		//IL_0fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fec: Expected Obj, but got Unknown
		//IL_102c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1036: Expected Obj, but got Unknown
		//IL_10c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cc: Expected Obj, but got Unknown
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1116: Expected Obj, but got Unknown
		//IL_121c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1226: Expected Obj, but got Unknown
		//IL_1322: Unknown result type (might be due to invalid IL or missing references)
		//IL_132c: Expected Obj, but got Unknown
		//IL_13f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1402: Expected Obj, but got Unknown
		//IL_15db: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e5: Expected Obj, but got Unknown
		//IL_15f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fc: Expected Obj, but got Unknown
		WinFormsSystemClipboard clipboard = new WinFormsSystemClipboard();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ViewScans));
		dgvScans = new DataGridView();
		Barcode = new DataGridViewTextBoxColumn();
		File = new DataGridViewTextBoxColumn();
		ScanDate = new DataGridViewTextBoxColumn();
		Batch = new DataGridViewTextBoxColumn();
		Type = new DataGridViewTextBoxColumn();
		imageViewer1 = new ImageViewer();
		viewerToolStrip = new ToolStrip();
		openButton = new ToolStripButton();
		saveButton = new ToolStripButton();
		separator1 = new ToolStripSeparator();
		firstPageButton = new ToolStripButton();
		previousPageButton = new ToolStripButton();
		selectedPageIndexTextBox = new ToolStripTextBox();
		slashLabel = new ToolStripLabel();
		pageCountLabel = new ToolStripLabel();
		nextPageButton = new ToolStripButton();
		lastPageButton = new ToolStripButton();
		toolStripSeparator3 = new ToolStripSeparator();
		zoomStripComboBox = new ToolStripComboBox();
		Label1 = new Label();
		dgvDocs = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		Label2 = new Label();
		RadioButton2 = new RadioButton();
		RadioButton1 = new RadioButton();
		btnzoomout = new Button();
		btnzoomin = new Button();
		readerPictureBox = new PictureBox();
		btnShowBarcodes = new Button();
		lblFound = new Label();
		btnReview = new Button();
		txtSearch = new TextBox();
		btnSearch = new Button();
		((ISupportInitialize)dgvScans).BeginInit();
		((Control)viewerToolStrip).SuspendLayout();
		((ISupportInitialize)dgvDocs).BeginInit();
		((ISupportInitialize)readerPictureBox).BeginInit();
		((Control)this).SuspendLayout();
		dgvScans.AllowUserToAddRows = false;
		dgvScans.AllowUserToDeleteRows = false;
		dgvScans.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dgvScans.Columns.AddRange(new DataGridViewColumn[5]
		{
			(DataGridViewColumn)Barcode,
			(DataGridViewColumn)File,
			(DataGridViewColumn)ScanDate,
			(DataGridViewColumn)Batch,
			(DataGridViewColumn)Type
		});
		((Control)dgvScans).Location = new Point(18, 28);
		dgvScans.MultiSelect = false;
		((Control)dgvScans).Name = "dgvScans";
		dgvScans.ReadOnly = true;
		dgvScans.RowHeadersVisible = false;
		dgvScans.SelectionMode = (DataGridViewSelectionMode)1;
		((Control)dgvScans).Size = new Size(705, 486);
		((Control)dgvScans).TabIndex = 0;
		((DataGridViewColumn)Barcode).HeaderText = "Barcode";
		((DataGridViewColumn)Barcode).Name = "Barcode";
		((DataGridViewColumn)Barcode).ReadOnly = true;
		((DataGridViewColumn)Barcode).Width = 85;
		((DataGridViewColumn)File).HeaderText = "File";
		((DataGridViewColumn)File).Name = "File";
		((DataGridViewColumn)File).ReadOnly = true;
		((DataGridViewColumn)File).Width = 300;
		((DataGridViewColumn)ScanDate).HeaderText = "Scan Date";
		((DataGridViewColumn)ScanDate).Name = "ScanDate";
		((DataGridViewColumn)ScanDate).ReadOnly = true;
		((DataGridViewColumn)ScanDate).Width = 150;
		((DataGridViewColumn)Batch).HeaderText = "Batch";
		((DataGridViewColumn)Batch).Name = "Batch";
		((DataGridViewColumn)Batch).ReadOnly = true;
		((DataGridViewColumn)Batch).Width = 50;
		((DataGridViewColumn)Type).HeaderText = "Barcode Type";
		((DataGridViewColumn)Type).Name = "Type";
		((DataGridViewColumn)Type).ReadOnly = true;
		((DataGridViewColumn)Type).Width = 110;
		((Control)imageViewer1).BackColor = SystemColors.AppWorkspace;
		imageViewer1.BorderStyle = (BorderStyle)1;
		imageViewer1.Clipboard = clipboard;
		imageViewer1.DisplayMode = ImageViewerDisplayMode.SingleContinuousColumn;
		((Control)imageViewer1).Location = new Point(739, 51);
		imageViewer1.MinImageSizeWhenZoomBufferUsed = 0f;
		imageViewer1.MultipageDisplayMode = ImageViewerMultipageDisplayMode.AllImages;
		((Control)imageViewer1).Name = "imageViewer1";
		imageViewer1.RendererCacheSize = 256f;
		imageViewer1.ShortcutCut = (Shortcut)0;
		imageViewer1.ShortcutDelete = (Shortcut)0;
		imageViewer1.ShortcutInsert = (Shortcut)0;
		imageViewer1.ShortcutSelectAll = (Shortcut)0;
		((Control)imageViewer1).Size = new Size(676, 783);
		imageViewer1.SizeMode = ImageSizeMode.FitToWidth;
		((Control)imageViewer1).TabIndex = 2;
		((Control)imageViewer1).Text = "imageViewer1";
		viewerToolStrip.Dock = (DockStyle)4;
		viewerToolStrip.GripStyle = (ToolStripGripStyle)0;
		viewerToolStrip.Items.AddRange(new ToolStripItem[12]
		{
			(ToolStripItem)openButton,
			(ToolStripItem)saveButton,
			(ToolStripItem)separator1,
			(ToolStripItem)firstPageButton,
			(ToolStripItem)previousPageButton,
			(ToolStripItem)selectedPageIndexTextBox,
			(ToolStripItem)slashLabel,
			(ToolStripItem)pageCountLabel,
			(ToolStripItem)nextPageButton,
			(ToolStripItem)lastPageButton,
			(ToolStripItem)toolStripSeparator3,
			(ToolStripItem)zoomStripComboBox
		});
		((Control)viewerToolStrip).Location = new Point(1407, 0);
		((Control)viewerToolStrip).Name = "viewerToolStrip";
		((Control)viewerToolStrip).Size = new Size(91, 878);
		((Control)viewerToolStrip).TabIndex = 3;
		((Control)viewerToolStrip).Text = "toolStrip1";
		((Control)viewerToolStrip).Visible = false;
		((ToolStripItem)openButton).DisplayStyle = (ToolStripItemDisplayStyle)2;
		((ToolStripItem)openButton).Image = (Image)componentResourceManager.GetObject("openButton.Image");
		((ToolStripItem)openButton).ImageTransparentColor = Color.Magenta;
		((ToolStripItem)openButton).Name = "openButton";
		((ToolStripItem)openButton).Size = new Size(75, 20);
		((ToolStripItem)openButton).Text = "Open...";
		((ToolStripItem)openButton).Visible = false;
		((ToolStripItem)saveButton).DisplayStyle = (ToolStripItemDisplayStyle)2;
		((ToolStripItem)saveButton).Enabled = false;
		((ToolStripItem)saveButton).Image = (Image)componentResourceManager.GetObject("saveButton.Image");
		((ToolStripItem)saveButton).ImageTransparentColor = Color.Magenta;
		((ToolStripItem)saveButton).Name = "saveButton";
		((ToolStripItem)saveButton).Size = new Size(75, 20);
		((ToolStripItem)saveButton).Text = "Save";
		((ToolStripItem)saveButton).Visible = false;
		((ToolStripItem)separator1).Name = "separator1";
		((ToolStripItem)separator1).Size = new Size(75, 6);
		((ToolStripItem)separator1).Visible = false;
		((ToolStripItem)firstPageButton).DisplayStyle = (ToolStripItemDisplayStyle)2;
		((ToolStripItem)firstPageButton).Enabled = false;
		((ToolStripItem)firstPageButton).Image = (Image)componentResourceManager.GetObject("firstPageButton.Image");
		((ToolStripItem)firstPageButton).ImageTransparentColor = Color.Magenta;
		((ToolStripItem)firstPageButton).Name = "firstPageButton";
		((ToolStripItem)firstPageButton).Size = new Size(75, 20);
		((ToolStripItem)firstPageButton).Text = "First page";
		((ToolStripItem)firstPageButton).Visible = false;
		((ToolStripItem)previousPageButton).DisplayStyle = (ToolStripItemDisplayStyle)2;
		((ToolStripItem)previousPageButton).Enabled = false;
		((ToolStripItem)previousPageButton).Image = (Image)componentResourceManager.GetObject("previousPageButton.Image");
		((ToolStripItem)previousPageButton).ImageTransparentColor = Color.Magenta;
		((ToolStripItem)previousPageButton).Name = "previousPageButton";
		((ToolStripItem)previousPageButton).Size = new Size(75, 20);
		((ToolStripItem)previousPageButton).Text = "Previous page";
		((ToolStripItem)previousPageButton).Visible = false;
		((ToolStripControlHost)selectedPageIndexTextBox).Enabled = false;
		((ToolStripItem)selectedPageIndexTextBox).Name = "selectedPageIndexTextBox";
		((ToolStripControlHost)selectedPageIndexTextBox).Size = new Size(73, 23);
		selectedPageIndexTextBox.TextBoxTextAlign = (HorizontalAlignment)2;
		((ToolStripItem)selectedPageIndexTextBox).Visible = false;
		((ToolStripItem)slashLabel).Name = "slashLabel";
		((ToolStripItem)slashLabel).Size = new Size(75, 15);
		((ToolStripItem)slashLabel).Text = "/";
		((ToolStripItem)slashLabel).Visible = false;
		((ToolStripItem)pageCountLabel).Name = "pageCountLabel";
		((ToolStripItem)pageCountLabel).Size = new Size(75, 15);
		((ToolStripItem)pageCountLabel).Text = "100";
		((ToolStripItem)pageCountLabel).Visible = false;
		((ToolStripItem)nextPageButton).DisplayStyle = (ToolStripItemDisplayStyle)2;
		((ToolStripItem)nextPageButton).Enabled = false;
		((ToolStripItem)nextPageButton).Image = (Image)componentResourceManager.GetObject("nextPageButton.Image");
		((ToolStripItem)nextPageButton).ImageTransparentColor = Color.Magenta;
		((ToolStripItem)nextPageButton).Name = "nextPageButton";
		((ToolStripItem)nextPageButton).Size = new Size(75, 20);
		((ToolStripItem)nextPageButton).Text = "Next page";
		((ToolStripItem)nextPageButton).Visible = false;
		((ToolStripItem)lastPageButton).DisplayStyle = (ToolStripItemDisplayStyle)2;
		((ToolStripItem)lastPageButton).Enabled = false;
		((ToolStripItem)lastPageButton).Image = (Image)componentResourceManager.GetObject("lastPageButton.Image");
		((ToolStripItem)lastPageButton).ImageTransparentColor = Color.Magenta;
		((ToolStripItem)lastPageButton).Name = "lastPageButton";
		((ToolStripItem)lastPageButton).Size = new Size(75, 20);
		((ToolStripItem)lastPageButton).Text = "Last page";
		((ToolStripItem)lastPageButton).Visible = false;
		((ToolStripItem)toolStripSeparator3).Name = "toolStripSeparator3";
		((ToolStripItem)toolStripSeparator3).Size = new Size(75, 6);
		((ToolStripItem)toolStripSeparator3).Visible = false;
		((ToolStripControlHost)zoomStripComboBox).Enabled = false;
		zoomStripComboBox.Items.AddRange(new object[5] { "25%", "50%", "100%", "200%", "400%" });
		((ToolStripItem)zoomStripComboBox).Name = "zoomStripComboBox";
		((ToolStripControlHost)zoomStripComboBox).Size = new Size(73, 23);
		((ToolStripControlHost)zoomStripComboBox).Text = "100%";
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.White;
		((Control)Label1).Location = new Point(17, 9);
		((Control)Label1).Name = "Label1";
		((Control)Label1).Size = new Size(239, 13);
		((Control)Label1).TabIndex = 4;
		Label1.Text = "Prescriptions, Signature Labels, Consults";
		dgvDocs.AllowUserToAddRows = false;
		dgvDocs.AllowUserToDeleteRows = false;
		dgvDocs.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dgvDocs.Columns.AddRange(new DataGridViewColumn[5]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)DataGridViewTextBoxColumn5
		});
		((Control)dgvDocs).Location = new Point(18, 552);
		dgvDocs.MultiSelect = false;
		((Control)dgvDocs).Name = "dgvDocs";
		dgvDocs.ReadOnly = true;
		dgvDocs.RowHeadersVisible = false;
		dgvDocs.SelectionMode = (DataGridViewSelectionMode)1;
		((Control)dgvDocs).Size = new Size(705, 288);
		((Control)dgvDocs).TabIndex = 5;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Barcode";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 85;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "File";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Width = 300;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "Scan Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 150;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "Batch";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Width = 50;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "Barcode Type";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 110;
		Label2.AutoSize = true;
		((Control)Label2).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label2).ForeColor = Color.White;
		((Control)Label2).Location = new Point(16, 533);
		((Control)Label2).Name = "Label2";
		((Control)Label2).Size = new Size(70, 13);
		((Control)Label2).TabIndex = 6;
		Label2.Text = "Documents";
		((ButtonBase)RadioButton2).AutoSize = true;
		RadioButton2.Checked = true;
		((Control)RadioButton2).ForeColor = Color.White;
		((Control)RadioButton2).Location = new Point(832, 4);
		((Control)RadioButton2).Name = "RadioButton2";
		((Control)RadioButton2).Size = new Size(93, 19);
		((Control)RadioButton2).TabIndex = 12;
		RadioButton2.TabStop = true;
		((ButtonBase)RadioButton2).Text = "Fit To Height";
		((ButtonBase)RadioButton2).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton1).AutoSize = true;
		((Control)RadioButton1).ForeColor = Color.White;
		((Control)RadioButton1).Location = new Point(739, 4);
		((Control)RadioButton1).Name = "RadioButton1";
		((Control)RadioButton1).Size = new Size(90, 19);
		((Control)RadioButton1).TabIndex = 11;
		((ButtonBase)RadioButton1).Text = "Fit To Width";
		((ButtonBase)RadioButton1).UseVisualStyleBackColor = true;
		((ButtonBase)btnzoomout).BackColor = Color.Transparent;
		((Control)btnzoomout).BackgroundImage = (Image)componentResourceManager.GetObject("btnzoomout.BackgroundImage");
		((Control)btnzoomout).BackgroundImageLayout = (ImageLayout)2;
		((ButtonBase)btnzoomout).FlatAppearance.BorderSize = 0;
		((ButtonBase)btnzoomout).FlatStyle = (FlatStyle)0;
		((Control)btnzoomout).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btnzoomout).ForeColor = SystemColors.Control;
		((Control)btnzoomout).Location = new Point(925, 1);
		((Control)btnzoomout).Name = "btnzoomout";
		((Control)btnzoomout).Size = new Size(25, 25);
		((Control)btnzoomout).TabIndex = 111;
		((ButtonBase)btnzoomout).UseVisualStyleBackColor = false;
		((ButtonBase)btnzoomin).BackColor = Color.Transparent;
		((Control)btnzoomin).BackgroundImage = (Image)componentResourceManager.GetObject("btnzoomin.BackgroundImage");
		((Control)btnzoomin).BackgroundImageLayout = (ImageLayout)2;
		((ButtonBase)btnzoomin).FlatAppearance.BorderSize = 0;
		((ButtonBase)btnzoomin).FlatStyle = (FlatStyle)0;
		((Control)btnzoomin).Font = new Font("Segoe UI", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)btnzoomin).ForeColor = SystemColors.Control;
		((Control)btnzoomin).Location = new Point(951, 1);
		((Control)btnzoomin).Name = "btnzoomin";
		((Control)btnzoomin).Size = new Size(25, 25);
		((Control)btnzoomin).TabIndex = 110;
		((ButtonBase)btnzoomin).UseVisualStyleBackColor = false;
		((Control)readerPictureBox).BackColor = SystemColors.AppWorkspace;
		((Control)readerPictureBox).Location = new Point(649, 125);
		((Control)readerPictureBox).Name = "readerPictureBox";
		((Control)readerPictureBox).Size = new Size(223, 345);
		readerPictureBox.SizeMode = (PictureBoxSizeMode)4;
		readerPictureBox.TabIndex = 0;
		readerPictureBox.TabStop = false;
		((Control)readerPictureBox).Visible = false;
		((Control)btnShowBarcodes).Font = new Font("Segoe UI", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btnShowBarcodes).Location = new Point(739, 24);
		((Control)btnShowBarcodes).Name = "btnShowBarcodes";
		((Control)btnShowBarcodes).Size = new Size(136, 23);
		((Control)btnShowBarcodes).TabIndex = 112;
		((ButtonBase)btnShowBarcodes).Text = "Show Barcodes Found";
		((ButtonBase)btnShowBarcodes).UseVisualStyleBackColor = true;
		lblFound.AutoSize = true;
		((Control)lblFound).ForeColor = Color.White;
		((Control)lblFound).Location = new Point(1022, 29);
		((Control)lblFound).Name = "lblFound";
		((Control)lblFound).Size = new Size(54, 15);
		((Control)lblFound).TabIndex = 113;
		lblFound.Text = "lblFound";
		((Control)btnReview).Font = new Font("Segoe UI", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btnReview).Location = new Point(881, 24);
		((Control)btnReview).Name = "btnReview";
		((Control)btnReview).Size = new Size(135, 23);
		((Control)btnReview).TabIndex = 114;
		((ButtonBase)btnReview).Text = "Assign Page To Review";
		((ButtonBase)btnReview).UseVisualStyleBackColor = true;
		((Control)txtSearch).Location = new Point(481, 3);
		((Control)txtSearch).Name = "txtSearch";
		((Control)txtSearch).Size = new Size(103, 23);
		((Control)txtSearch).TabIndex = 115;
		((Control)btnSearch).Font = new Font("Segoe UI", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btnSearch).Location = new Point(587, 3);
		((Control)btnSearch).Name = "btnSearch";
		((Control)btnSearch).Size = new Size(136, 23);
		((Control)btnSearch).TabIndex = 116;
		((ButtonBase)btnSearch).Text = "Search Barcode";
		((ButtonBase)btnSearch).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(7f, 15f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.LightSlateGray;
		((Form)this).ClientSize = new Size(1749, 878);
		((Control)this).Controls.Add((Control)(object)btnSearch);
		((Control)this).Controls.Add((Control)(object)txtSearch);
		((Control)this).Controls.Add((Control)(object)btnReview);
		((Control)this).Controls.Add((Control)(object)lblFound);
		((Control)this).Controls.Add((Control)(object)readerPictureBox);
		((Control)this).Controls.Add((Control)(object)btnShowBarcodes);
		((Control)this).Controls.Add((Control)(object)btnzoomout);
		((Control)this).Controls.Add((Control)(object)btnzoomin);
		((Control)this).Controls.Add((Control)(object)RadioButton2);
		((Control)this).Controls.Add((Control)(object)RadioButton1);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)dgvDocs);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)imageViewer1);
		((Control)this).Controls.Add((Control)(object)dgvScans);
		((Control)this).Controls.Add((Control)(object)viewerToolStrip);
		((Control)this).Font = new Font("Segoe UI Semibold", 9f, (FontStyle)1);
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Control)this).Name = "ViewScans";
		((Form)this).Text = "View Processed Scans ";
		((ISupportInitialize)dgvScans).EndInit();
		((Control)viewerToolStrip).ResumeLayout(false);
		((Control)viewerToolStrip).PerformLayout();
		((ISupportInitialize)dgvDocs).EndInit();
		((ISupportInitialize)readerPictureBox).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void ViewScans_Load(object sender, EventArgs e)
	{
		((Form)this).WindowState = (FormWindowState)2;
		LoadGrid();
		lastFile = "";
		lblFound.Text = "";
		if (dgvScans.Rows.Count > 0)
		{
			fn = Conversions.ToString(dgvScans.Rows[0].Cells[1].Value);
			fullfn = subs.pathPDF + fn;
			if (System.IO.File.Exists(fullfn))
			{
				imageViewer1.Images.ClearAndDisposeItems();
				imageViewer1.Images.Add(fullfn);
				imageViewer1.FocusedIndex = 0;
				lastFile = fn;
			}
			imageViewer1.SizeMode = ImageSizeMode.FitToHeight;
			if (subs.pageViewMode == 1)
			{
				RadioButton2.Checked = true;
				RadioButton2.PerformClick();
			}
			else
			{
				RadioButton1.Checked = true;
				RadioButton1.PerformClick();
			}
		}
	}

	private void ViewScans_Resize(object sender, EventArgs e)
	{
		checked
		{
			((Control)imageViewer1).Width = ((Control)this).Width - 770;
			((Control)imageViewer1).Height = ((Control)this).Height - 110;
			((Control)dgvScans).Height = (int)Math.Round((double)((Control)this).Height / 2.0 - 60.0);
			((Control)dgvDocs).Height = ((Control)dgvScans).Height;
			((Control)dgvDocs).Top = ((Control)dgvScans).Height + 60;
			((Control)Label2).Top = ((Control)dgvDocs).Top - 15;
			((Control)readerPictureBox).Width = ((Control)imageViewer1).Width;
			((Control)readerPictureBox).Height = ((Control)imageViewer1).Height;
			((Control)readerPictureBox).Top = ((Control)imageViewer1).Top;
			((Control)readerPictureBox).Left = ((Control)imageViewer1).Left;
		}
	}

	private void LoadGrid()
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d1: Expected Obj, but got Unknown
		DataTable dataTable = new DataTable("Scans");
		string text = "";
		int num = 0;
		dgvScans.Rows.Clear();
		dgvScans.DefaultCellStyle.SelectionBackColor = Color.LightGreen;
		string text2 = ((Operators.CompareString(txtSearch.Text, "", TextCompare: false) != 0) ? ("SELECT * FROM SCANS where SCSOURCE = 'WinRxBatchScan' AND SCDATE>=" + RAD(DateAndTime.Now.AddDays(-7.0)) + "  AND SCBAR = '" + txtSearch.Text + "' order by SCDATE desc") : ("SELECT * FROM SCANS where SCSOURCE = 'WinRxBatchScan' AND SCDATE>=" + RAD(DateAndTime.Now.AddDays(-7.0)) + " order by SCDATE desc"));
		subs.Adapter1 = new SqlDataAdapter(text2, subs.cn);
		((DbDataAdapter)(object)subs.Adapter1).Fill(dataTable);
		DataView dataView = new DataView(dataTable);
		int num2 = 0;
		checked
		{
			if (dataTable.Rows.Count > 0)
			{
				dgvScans.Rows.Clear();
				dgvScans.RowCount = dataTable.Rows.Count;
				int num3 = dataTable.Rows.Count - 1;
				for (num2 = 0; num2 <= num3; num2++)
				{
					if (Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						dgvScans.Rows[num2].DefaultCellStyle.BackColor = Color.White;
						num = 1;
					}
					else if (Operators.ConditionalCompareObjectEqual(dataView[num2]["SCFILE"], text, TextCompare: false))
					{
						if (num == 1)
						{
							dgvScans.Rows[num2].DefaultCellStyle.BackColor = Color.White;
							num = 1;
						}
						else
						{
							dgvScans.Rows[num2].DefaultCellStyle.BackColor = Color.LightGray;
							num = 2;
						}
					}
					else if (num == 1)
					{
						dgvScans.Rows[num2].DefaultCellStyle.BackColor = Color.LightGray;
						num = 2;
					}
					else
					{
						dgvScans.Rows[num2].DefaultCellStyle.BackColor = Color.White;
						num = 1;
					}
					dgvScans.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(dataView[num2]["SCBAR"]);
					dgvScans.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(dataView[num2]["SCFILE"]);
					dgvScans.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(dataView[num2]["SCDATE"]);
					dgvScans.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(dataView[num2]["SCBATCHNUM"]);
					dgvScans.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(dataView[num2]["SCTYPE"]);
					text = Conversions.ToString(dataView[num2]["SCFILE"]);
				}
			}
			((Component)(object)subs.Adapter1).Dispose();
			text = "";
			dgvDocs.Rows.Clear();
			dgvDocs.DefaultCellStyle.SelectionBackColor = Color.LightGreen;
			DataTable dataTable2 = new DataTable("Docs");
			text2 = "SELECT * FROM DOCUMENTS where DTSOURCE = 'WinRxBatchScan' order by DTDATE desc";
			text2 = ((Operators.CompareString(txtSearch.Text, "", TextCompare: false) != 0) ? ("SELECT * FROM DOCUMENTS where DTSOURCE = 'WinRxBatchScan' AND DTDATE>=" + RAD(DateAndTime.Now.AddDays(-7.0)) + "  AND DTTYPE + DTNUM = '" + txtSearch.Text + "' order by DTDATE desc") : ("SELECT * FROM DOCUMENTS where DTSOURCE = 'WinRxBatchScan' AND DTDATE>=" + RAD(DateAndTime.Now.AddDays(-7.0)) + "  order by DTDATE desc"));
			subs.Adapter1 = new SqlDataAdapter(text2, subs.cn);
			((DbDataAdapter)(object)subs.Adapter1).Fill(dataTable2);
			DataView dataView2 = new DataView(dataTable2);
			if (dataTable2.Rows.Count > 0)
			{
				dgvDocs.Rows.Clear();
				dgvDocs.RowCount = dataTable2.Rows.Count;
				int num4 = dataTable2.Rows.Count - 1;
				for (num2 = 0; num2 <= num4; num2++)
				{
					if (Operators.CompareString(text, "", TextCompare: false) == 0)
					{
						dgvDocs.Rows[num2].DefaultCellStyle.BackColor = Color.White;
						num = 1;
					}
					else if (Operators.ConditionalCompareObjectEqual(dataView2[num2]["DTNAME"], text, TextCompare: false))
					{
						if (num == 1)
						{
							dgvDocs.Rows[num2].DefaultCellStyle.BackColor = Color.White;
							num = 1;
						}
						else
						{
							dgvDocs.Rows[num2].DefaultCellStyle.BackColor = Color.LightGray;
							num = 2;
						}
					}
					else if (num == 1)
					{
						dgvDocs.Rows[num2].DefaultCellStyle.BackColor = Color.LightGray;
						num = 2;
					}
					else
					{
						dgvDocs.Rows[num2].DefaultCellStyle.BackColor = Color.White;
						num = 1;
					}
					dgvDocs.Rows[num2].Cells[0].Value = RuntimeHelpers.GetObjectValue(dataView2[num2]["DTNUM"]);
					dgvDocs.Rows[num2].Cells[1].Value = RuntimeHelpers.GetObjectValue(dataView2[num2]["DTNAME"]);
					dgvDocs.Rows[num2].Cells[2].Value = RuntimeHelpers.GetObjectValue(dataView2[num2]["DTDATE"]);
					dgvDocs.Rows[num2].Cells[3].Value = RuntimeHelpers.GetObjectValue(dataView2[num2]["DTBATCHNUM"]);
					dgvDocs.Rows[num2].Cells[4].Value = RuntimeHelpers.GetObjectValue(dataView2[num2]["DTTYPE"]);
					text = Conversions.ToString(dataView2[num2]["DTNAME"]);
				}
			}
			((Component)(object)subs.Adapter1).Dispose();
		}
	}

	private void dgvScans_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dgvScans_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void dgvScans_CellEnter(object sender, DataGridViewCellEventArgs e)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		((Control)readerPictureBox).Visible = false;
		((Control)imageViewer1).Visible = true;
		((Control)RadioButton1).Visible = true;
		((Control)RadioButton2).Visible = true;
		((Control)btnzoomin).Visible = true;
		((Control)btnzoomout).Visible = true;
		lblFound.Text = "";
		fn = Conversions.ToString(dgvScans.Rows[((DataGridViewBand)dgvScans.CurrentRow).Index].Cells[1].Value);
		if (Operators.CompareString(fn, lastFile, TextCompare: false) != 0)
		{
			fullfn = subs.pathPDF + fn;
			if (System.IO.File.Exists(fullfn))
			{
				imageViewer1.Images.ClearAndDisposeItems();
				imageViewer1.Images.Add(fullfn);
				imageViewer1.FocusedIndex = 0;
				lastFile = fn;
			}
			else
			{
				imageViewer1.Images.Clear();
				lastFile = fn;
				MessageBox.Show("File not found", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)48);
			}
		}
	}

	private void dgvDocs_CellEnter(object sender, DataGridViewCellEventArgs e)
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		((Control)readerPictureBox).Visible = false;
		((Control)imageViewer1).Visible = true;
		((Control)RadioButton1).Visible = true;
		((Control)RadioButton2).Visible = true;
		((Control)btnzoomin).Visible = true;
		((Control)btnzoomout).Visible = true;
		fn = Conversions.ToString(dgvDocs.Rows[((DataGridViewBand)dgvDocs.CurrentRow).Index].Cells[1].Value);
		if (Operators.CompareString(fn, lastFile, TextCompare: false) != 0)
		{
			fullfn = subs.pathPDF + fn;
			if (System.IO.File.Exists(fullfn))
			{
				imageViewer1.Images.ClearAndDisposeItems();
				imageViewer1.Images.Add(fullfn);
				imageViewer1.FocusedIndex = 0;
				lastFile = fn;
			}
			else
			{
				imageViewer1.Images.Clear();
				lastFile = fn;
				MessageBox.Show("File not found", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)48);
			}
		}
	}

	private void GetImage()
	{
		fn = Conversions.ToString(dgvScans.Rows[((DataGridViewBand)dgvDocs.CurrentRow).Index].Cells[1].Value);
		fullfn = subs.pathPDF + fn;
	}

	private void btnzoomin_Click(object sender, EventArgs e)
	{
		imageViewer1.SizeMode = ImageSizeMode.Zoom;
		imageViewer1.Zoom = checked(imageViewer1.Zoom + 10);
	}

	private void btnzoomout_Click(object sender, EventArgs e)
	{
		imageViewer1.SizeMode = ImageSizeMode.Zoom;
		imageViewer1.Zoom = checked(imageViewer1.Zoom - 10);
	}

	private void RadioButton2_Click(object sender, EventArgs e)
	{
		RadioButton1.Checked = false;
		imageViewer1.SizeMode = ImageSizeMode.FitToHeight;
		subs.pageViewMode = 1;
	}

	private void RadioButton1_Click(object sender, EventArgs e)
	{
		RadioButton2.Checked = false;
		imageViewer1.SizeMode = ImageSizeMode.FitToWidth;
		subs.pageViewMode = 2;
	}

	private void BtnShowBarcodes_Click(object sender, EventArgs e)
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		OpenImage(fullfn);
		lblFound.Text = "";
		((Control)RadioButton1).Visible = false;
		((Control)RadioButton2).Visible = false;
		((Control)btnzoomin).Visible = false;
		((Control)btnzoomout).Visible = false;
		if (subs._image != null)
		{
			subs._reader.Settings.AutomaticRecognition = true;
			subs._reader.Settings.MinConfidence = 95;
			IBarcodeInfo[] array;
			try
			{
				array = subs._reader.ReadBarcodes(subs._image);
				lblFound.Text = array.Length + " barcodes found";
			}
			catch (NotImplementedException ex)
			{
				ProjectData.SetProjectError(ex);
				NotImplementedException ex2 = ex;
				MessageBox.Show(ex2.Message, "Error", (MessageBoxButtons)0, (MessageBoxIcon)16);
				ProjectData.ClearProjectError();
				return;
			}
			DrawBarcodeRectangles(array);
		}
	}

	private void DrawBarcodeRectangles(IBarcodeInfo[] infos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected Obj, but got Unknown
		Bitmap val = (Bitmap)subs._image;
		checked
		{
			if (infos.Length != 0)
			{
				val = new Bitmap(subs._image.Width, subs._image.Height, (PixelFormat)137224);
				Graphics val2 = Graphics.FromImage((Image)(object)val);
				try
				{
					val2.DrawImage(subs._image, 0, 0, subs._image.Width, subs._image.Height);
					Brush blue = Brushes.Blue;
					Pen val3 = new Pen(Color.FromArgb(192, Color.Green), 2f);
					int num = infos.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						IBarcodeInfo barcodeInfo = infos[i];
						val2.FillPolygon((Brush)new SolidBrush(Color.Lime), barcodeInfo.Region.GetPoints());
						val2.DrawPolygon(val3, barcodeInfo.Region.GetPoints());
						SolidBrush val4 = new SolidBrush(Color.Lime);
						if (barcodeInfo.ReadingQuality < 0.75)
						{
							if (barcodeInfo.ReadingQuality >= 0.5)
							{
								val4.Color = Color.Yellow;
							}
							else
							{
								val4.Color = Color.Red;
							}
						}
						val4.Color = Color.FromArgb(192, val4.Color);
						if (barcodeInfo is BarcodeSubsetInfo)
						{
							string name = ((BarcodeSubsetInfo)barcodeInfo).BarcodeSubset.Name;
						}
						else
						{
							string name = barcodeInfo.BarcodeType.ToString();
						}
						blue = Brushes.Black;
						val2.FillRectangle((Brush)(object)val4, (float)barcodeInfo.Region.LeftTop.X, (float)barcodeInfo.Region.LeftTop.Y, val3.Width + 2f, val3.Width + 2f);
						GraphicsPath val5 = new GraphicsPath();
						try
						{
							val2.DrawString(string.Format("[{0}]{1} {2}", Conversions.ToString(i + 1) + " of " + Conversions.ToString(infos.Length), "", barcodeInfo.Value), new Font("Courier New", 24f), blue, (float)barcodeInfo.Region.LeftTop.X, (float)(barcodeInfo.Region.LeftTop.Y + 10));
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			Image image = readerPictureBox.Image;
			readerPictureBox.Image = (Image)(object)val;
			if (image != subs._image)
			{
				image.Dispose();
			}
		}
	}

	private void OpenImage(string fileName)
	{
		CloseImage();
		try
		{
			using (System.IO.File.OpenRead(fileName))
			{
			}
			if (Operators.CompareString(Path.GetExtension(fileName).ToLower(), ".pdf", TextCompare: false) == 0)
			{
				if (BarcodeGlobalSettings.IsDemoVersion)
				{
				}
				subs._image = subs._selectPdfPageForm.SelectImage(fileName);
			}
			else
			{
				subs._imageStream = System.IO.File.OpenRead(fileName);
				subs._image = Image.FromStream(subs._imageStream);
			}
			if (subs._image == null)
			{
				return;
			}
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
		readerPictureBox.Image = subs._image;
		((Control)readerPictureBox).Visible = true;
		((Control)imageViewer1).Visible = false;
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	private void BtnReview_Click(object sender, EventArgs e)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		if (!Directory.Exists(subs.pathReview + "\\AssignedForReview"))
		{
			Directory.CreateDirectory(subs.pathReview + "\\AssignedForReview");
		}
		if ((int)MessageBox.Show("Assign file to review?", "WinRxBatchScan", (MessageBoxButtons)1, (MessageBoxIcon)32) != 2)
		{
			if (!System.IO.File.Exists(subs.pathReview + "\\AssignedForReview\\" + fn))
			{
				FileSystem.FileCopy(subs.pathPDF + fn, subs.pathReview + "\\AssignedForReview\\" + subs.GetFileName(fn));
				MessageBox.Show("File assigned for review. Use the WinAudit program to assign additional barcodes on this page.", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
			}
			else
			{
				MessageBox.Show("File already assigned for review", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
			}
		}
	}

	private void ViewScans_FormClosing(object sender, FormClosingEventArgs e)
	{
		CloseImage();
		imageViewer1.Images.ClearAndDisposeItems();
	}

	private void BtnSearch_Click(object sender, EventArgs e)
	{
		LoadGrid();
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
	}

	public string RAD(object inp)
	{
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(inp)))
		{
			return "Null";
		}
		string text = "'";
		if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(inp)))
		{
			DateTime dateTime = DateTime.FromOADate(Conversions.ToDouble(inp));
			return text + Strings.Format(dateTime, "dd-MMM-yyyy") + text;
		}
		if (Strings.Len(RuntimeHelpers.GetObjectValue(inp)) == 0)
		{
			return "Null";
		}
		return text + Strings.Format(Conversions.ToDate(inp), "dd-MMM-yyyy") + text;
	}
}

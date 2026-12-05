using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Vintasoft.Barcode;
using Vintasoft.Imaging.UI;
using Vintasoft.Imaging.Utils;
using WinRxBatchScan.My;

namespace WinRxBatchScan;

[DesignerGenerated]
public class ViewReview : Form
{
	private IContainer components;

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
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("imageViewer1")]
	private ImageViewer _imageViewer1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("dgvScans")]
	private DataGridView _dgvScans;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("openFileDialog")]
	private OpenFileDialog _openFileDialog;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnMove")]
	private Button _btnMove;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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
	[AccessedThroughProperty("File")]
	private DataGridViewTextBoxColumn _File;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("scanfn")]
	private DataGridViewTextBoxColumn _scanfn;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReprocess")]
	private Button _btnReprocess;

	private BarcodeReader _reader;

	private SelectImageFrameForm _selectImageFrameForm;

	private SelectPdfPageForm _selectPdfPageForm;

	private Stream _imageStream;

	private Image _image;

	private string filePath;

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
			DataGridViewCellEventHandler val = dgvScans_CellEnter;
			DataGridView val2 = _dgvScans;
			if (val2 != null)
			{
				val2.CellEnter -= val;
			}
			_dgvScans = value;
			val2 = _dgvScans;
			if (val2 != null)
			{
				val2.CellEnter += val;
			}
		}
	}

	internal virtual Button btnDelete
	{
		[CompilerGenerated]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnDelete_Click;
			Button val = _btnDelete;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnDelete = value;
			val = _btnDelete;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	protected virtual OpenFileDialog openFileDialog
	{
		[CompilerGenerated]
		get
		{
			return _openFileDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_openFileDialog = value;
		}
	}

	internal virtual Button btnMove
	{
		[CompilerGenerated]
		get
		{
			return _btnMove;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnMove_Click;
			Button val = _btnMove;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnMove = value;
			val = _btnMove;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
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

	internal virtual DataGridViewTextBoxColumn scanfn
	{
		[CompilerGenerated]
		get
		{
			return _scanfn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_scanfn = value;
		}
	}

	internal virtual Button btnReprocess
	{
		[CompilerGenerated]
		get
		{
			return _btnReprocess;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnReprocess_Click;
			Button val = _btnReprocess;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnReprocess = value;
			val = _btnReprocess;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	public ViewReview()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		((Form)this).Load += ViewReview_Load;
		((Control)this).Resize += ViewScans_Resize;
		((Form)this).FormClosing += ViewReview_FormClosing;
		_reader = new BarcodeReader();
		_selectImageFrameForm = new SelectImageFrameForm();
		_selectPdfPageForm = new SelectPdfPageForm();
		filePath = "";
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
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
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
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected Obj, but got Unknown
		//IL_0694: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Expected Obj, but got Unknown
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Expected Obj, but got Unknown
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Expected Obj, but got Unknown
		//IL_07be: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c8: Expected Obj, but got Unknown
		//IL_09ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d8: Expected Obj, but got Unknown
		//IL_09f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Expected Obj, but got Unknown
		WinFormsSystemClipboard clipboard = new WinFormsSystemClipboard();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(ViewReview));
		RadioButton2 = new RadioButton();
		RadioButton1 = new RadioButton();
		Label1 = new Label();
		imageViewer1 = new ImageViewer();
		dgvScans = new DataGridView();
		File = new DataGridViewTextBoxColumn();
		scanfn = new DataGridViewTextBoxColumn();
		btnDelete = new Button();
		openFileDialog = new OpenFileDialog();
		btnMove = new Button();
		Label2 = new Label();
		btnzoomout = new Button();
		btnzoomin = new Button();
		btnReprocess = new Button();
		((ISupportInitialize)dgvScans).BeginInit();
		((Control)this).SuspendLayout();
		((ButtonBase)RadioButton2).AutoSize = true;
		RadioButton2.Checked = true;
		((Control)RadioButton2).ForeColor = Color.White;
		((Control)RadioButton2).Location = new Point(640, 9);
		((Control)RadioButton2).Name = "RadioButton2";
		((Control)RadioButton2).Size = new Size(93, 19);
		((Control)RadioButton2).TabIndex = 19;
		RadioButton2.TabStop = true;
		((ButtonBase)RadioButton2).Text = "Fit To Height";
		((ButtonBase)RadioButton2).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton1).AutoSize = true;
		((Control)RadioButton1).ForeColor = Color.White;
		((Control)RadioButton1).Location = new Point(539, 9);
		((Control)RadioButton1).Name = "RadioButton1";
		((Control)RadioButton1).Size = new Size(90, 19);
		((Control)RadioButton1).TabIndex = 18;
		((ButtonBase)RadioButton1).Text = "Fit To Width";
		((ButtonBase)RadioButton1).UseVisualStyleBackColor = true;
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.White;
		((Control)Label1).Location = new Point(14, 12);
		((Control)Label1).Name = "Label1";
		((Control)Label1).Size = new Size(79, 13);
		((Control)Label1).TabIndex = 17;
		Label1.Text = "Review Files";
		((Control)imageViewer1).BackColor = SystemColors.AppWorkspace;
		imageViewer1.BorderStyle = (BorderStyle)1;
		imageViewer1.Clipboard = clipboard;
		imageViewer1.DisplayMode = ImageViewerDisplayMode.SingleContinuousColumn;
		((Control)imageViewer1).Location = new Point(539, 33);
		imageViewer1.MinImageSizeWhenZoomBufferUsed = 0f;
		imageViewer1.MultipageDisplayMode = ImageViewerMultipageDisplayMode.AllImages;
		((Control)imageViewer1).Name = "imageViewer1";
		imageViewer1.RendererCacheSize = 256f;
		imageViewer1.ShortcutCut = (Shortcut)0;
		imageViewer1.ShortcutDelete = (Shortcut)0;
		imageViewer1.ShortcutInsert = (Shortcut)0;
		imageViewer1.ShortcutSelectAll = (Shortcut)0;
		((Control)imageViewer1).Size = new Size(676, 806);
		imageViewer1.SizeMode = ImageSizeMode.FitToWidth;
		((Control)imageViewer1).TabIndex = 16;
		((Control)imageViewer1).Text = "imageViewer1";
		dgvScans.AllowUserToAddRows = false;
		dgvScans.AllowUserToDeleteRows = false;
		dgvScans.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		dgvScans.Columns.AddRange(new DataGridViewColumn[2]
		{
			(DataGridViewColumn)File,
			(DataGridViewColumn)scanfn
		});
		((Control)dgvScans).Location = new Point(15, 32);
		((Control)dgvScans).Name = "dgvScans";
		dgvScans.ReadOnly = true;
		dgvScans.RowHeadersVisible = false;
		dgvScans.SelectionMode = (DataGridViewSelectionMode)1;
		((Control)dgvScans).Size = new Size(506, 500);
		((Control)dgvScans).TabIndex = 15;
		((DataGridViewColumn)File).HeaderText = "File";
		((DataGridViewColumn)File).Name = "File";
		((DataGridViewColumn)File).ReadOnly = true;
		((DataGridViewColumn)File).Width = 480;
		((DataGridViewColumn)scanfn).HeaderText = "scanfn";
		((DataGridViewColumn)scanfn).Name = "scanfn";
		((DataGridViewColumn)scanfn).ReadOnly = true;
		((DataGridViewColumn)scanfn).Visible = false;
		((Control)btnDelete).ForeColor = Color.Black;
		((Control)btnDelete).Location = new Point(834, 3);
		((Control)btnDelete).Name = "btnDelete";
		((Control)btnDelete).Size = new Size(149, 26);
		((Control)btnDelete).TabIndex = 23;
		((ButtonBase)btnDelete).Text = "Delete Selected File(s)";
		((ButtonBase)btnDelete).UseVisualStyleBackColor = true;
		((FileDialog)openFileDialog).Filter = "All supported (*.pdf;*.bmp;*.jpg;*.jpeg;*.jpe;*.jfif;*.tif;*.tiff;*.png;*.gif;*.tga;*.wmf;*.emf)|*.bmp;*.jpg;*.jpeg;*.jpe;*.jfif;*.tif;*.tiff;*.png;*.gif;*.tga;*.wmf;*.emf;*.pdf";
		((Control)btnMove).ForeColor = Color.Black;
		((Control)btnMove).Location = new Point(990, 3);
		((Control)btnMove).Name = "btnMove";
		((Control)btnMove).Size = new Size(149, 26);
		((Control)btnMove).TabIndex = 39;
		((ButtonBase)btnMove).Text = "Move Selected File(s)";
		((ButtonBase)btnMove).UseVisualStyleBackColor = true;
		Label2.AutoSize = true;
		((Control)Label2).ForeColor = Color.White;
		((Control)Label2).Location = new Point(94, 11);
		((Control)Label2).Name = "Label2";
		((Control)Label2).Size = new Size(362, 15);
		((Control)Label2).TabIndex = 40;
		Label2.Text = "(Use the WinAudit program to assign review files to WinRx records)";
		((Control)Label2).Visible = false;
		((ButtonBase)btnzoomout).BackColor = Color.Transparent;
		((Control)btnzoomout).BackgroundImage = (Image)componentResourceManager.GetObject("btnzoomout.BackgroundImage");
		((Control)btnzoomout).BackgroundImageLayout = (ImageLayout)2;
		((ButtonBase)btnzoomout).FlatAppearance.BorderSize = 0;
		((ButtonBase)btnzoomout).FlatStyle = (FlatStyle)0;
		((Control)btnzoomout).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)btnzoomout).ForeColor = SystemColors.Control;
		((Control)btnzoomout).Location = new Point(751, 4);
		((Control)btnzoomout).Name = "btnzoomout";
		((Control)btnzoomout).Size = new Size(25, 25);
		((Control)btnzoomout).TabIndex = 113;
		((ButtonBase)btnzoomout).UseVisualStyleBackColor = false;
		((ButtonBase)btnzoomin).BackColor = Color.Transparent;
		((Control)btnzoomin).BackgroundImage = (Image)componentResourceManager.GetObject("btnzoomin.BackgroundImage");
		((Control)btnzoomin).BackgroundImageLayout = (ImageLayout)2;
		((ButtonBase)btnzoomin).FlatAppearance.BorderSize = 0;
		((ButtonBase)btnzoomin).FlatStyle = (FlatStyle)0;
		((Control)btnzoomin).Font = new Font("Segoe UI", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)btnzoomin).ForeColor = SystemColors.Control;
		((Control)btnzoomin).Location = new Point(782, 4);
		((Control)btnzoomin).Name = "btnzoomin";
		((Control)btnzoomin).Size = new Size(25, 25);
		((Control)btnzoomin).TabIndex = 112;
		((ButtonBase)btnzoomin).UseVisualStyleBackColor = false;
		((Control)btnReprocess).ForeColor = Color.Black;
		((Control)btnReprocess).Location = new Point(1145, 3);
		((Control)btnReprocess).Name = "btnReprocess";
		((Control)btnReprocess).Size = new Size(149, 26);
		((Control)btnReprocess).TabIndex = 114;
		((ButtonBase)btnReprocess).Text = "Reprocess as single-sided";
		((ButtonBase)btnReprocess).UseVisualStyleBackColor = true;
		((Control)btnReprocess).Visible = false;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(7f, 15f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.LightSlateGray;
		((Form)this).ClientSize = new Size(1449, 909);
		((Control)this).Controls.Add((Control)(object)btnReprocess);
		((Control)this).Controls.Add((Control)(object)btnzoomout);
		((Control)this).Controls.Add((Control)(object)btnzoomin);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)btnMove);
		((Control)this).Controls.Add((Control)(object)btnDelete);
		((Control)this).Controls.Add((Control)(object)RadioButton2);
		((Control)this).Controls.Add((Control)(object)RadioButton1);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)imageViewer1);
		((Control)this).Controls.Add((Control)(object)dgvScans);
		((Control)this).Font = new Font("Segoe UI Semibold", 9f, (FontStyle)1);
		((Control)this).ForeColor = Color.Black;
		((Form)this).Icon = (Icon)componentResourceManager.GetObject("$this.Icon");
		((Control)this).Name = "ViewReview";
		((Form)this).Text = "ViewReview";
		((ISupportInitialize)dgvScans).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void ViewReview_Load(object sender, EventArgs e)
	{
		LoadForm();
	}

	private void LoadForm()
	{
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Expected Obj, but got Unknown
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		//IL_0593: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		((Form)this).WindowState = (FormWindowState)2;
		string searchPattern = "*.pdf";
		checked
		{
			if (Operators.CompareString(subs.viewType, "Orphan", TextCompare: false) == 0)
			{
				((Form)this).Text = "Orphaned PDF Files (Batch scanned PDF files not attached to any WinRx records)";
				filePath = subs.pathPDF;
				searchPattern = "*_*_P*.pdf";
				string[] files = Directory.GetFiles(subs.pathPDF, searchPattern, SearchOption.AllDirectories);
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("FileName", typeof(string));
				int num = 0;
				int num2 = 0;
				string[] array = files;
				foreach (string text in array)
				{
					int length = subs.pathPDF.Length;
					string text2 = text.Substring(length);
					num2 = 0;
					subs.dt.Clear();
					((Component)(object)subs.Adapter1).Dispose();
					subs.Adapter1 = new SqlDataAdapter("SELECT SCFILE FROM SCANS WHERE SCFILE = '" + subs.DblQ(text2) + "'", subs.cn);
					((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
					num2 = ((subs.dt.Rows.Count == 0) ? (num2 + 1) : 0);
					if (num2 > 0)
					{
						((Component)(object)subs.Adapter1).Dispose();
						subs.Adapter1 = new SqlDataAdapter("SELECT DTNAME FROM DOCUMENTS WHERE DTNAME = '" + subs.DblQ(text2) + "'", subs.cn);
						((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
						num2 = ((subs.dt.Rows.Count == 0) ? (num2 + 1) : 0);
					}
					if (num2 > 0)
					{
						dataTable.Rows.Add(text2);
						num++;
					}
				}
				dgvScans.Rows.Clear();
				if (num <= 0)
				{
					((Control)dgvScans).Enabled = false;
					((Form)this).Close();
					return;
				}
				dgvScans.RowCount = num;
				int num3 = 0;
				int num4 = num - 1;
				for (num3 = 0; num3 <= num4; num3++)
				{
					dgvScans.Rows[num3].Cells[0].Value = dataTable.Rows[num3]["FileName"].ToString();
				}
				dgvScans.Sort(dgvScans.Columns[0], ListSortDirection.Descending);
				dgvScans.DefaultCellStyle.SelectionBackColor = Color.LightGreen;
				dgvScans.ClearSelection();
				dgvScans.Rows[0].Selected = true;
				dgvScans.CurrentCell = dgvScans.Rows[0].Cells[0];
				string text3 = Conversions.ToString(dgvScans.Rows[0].Cells[0].Value);
				string text4 = filePath + text3;
				if (System.IO.File.Exists(text4))
				{
					imageViewer1.Images.Add(text4);
					imageViewer1.FocusedIndex = imageViewer1.Images.Count - 1;
				}
			}
			if (Operators.CompareString(subs.viewType, "Review", TextCompare: false) == 0)
			{
				((Form)this).Text = "PDF Review Files (PDF files with no barcodes detected)";
				((Control)Label2).Visible = true;
				filePath = subs.pathReview;
				string[] files2 = Directory.GetFiles(subs.pathReview, searchPattern);
				dgvScans.Rows.Clear();
				if (files2.Length <= 0)
				{
					dgvScans.RowCount = 0;
					MessageBox.Show("No files to review", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
					((Form)this).Close();
					return;
				}
				dgvScans.RowCount = files2.Length;
				int num5 = 0;
				string[] array2 = files2;
				foreach (string attachmentfilepath in array2)
				{
					dgvScans.Rows[num5].Cells[0].Value = subs.GetFileName(attachmentfilepath);
					num5++;
				}
				dgvScans.Sort(dgvScans.Columns[0], ListSortDirection.Descending);
				dgvScans.DefaultCellStyle.SelectionBackColor = Color.LightGreen;
				dgvScans.ClearSelection();
				dgvScans.Rows[0].Selected = true;
				dgvScans.CurrentCell = dgvScans.Rows[0].Cells[0];
			}
			if (Operators.CompareString(subs.viewType, "Odd", TextCompare: false) == 0)
			{
				((Form)this).Text = "PDF batch files with odd total pages";
				((Control)btnReprocess).Visible = true;
				((Control)Label2).Visible = true;
				filePath = subs.pathOddPagesDuplexBatchFiles;
				string[] files3 = Directory.GetFiles(subs.pathOddPagesDuplexBatchFiles, searchPattern);
				dgvScans.Rows.Clear();
				if (files3.Length <= 0)
				{
					dgvScans.RowCount = 0;
					MessageBox.Show("No files to review", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
					((Form)this).Close();
					return;
				}
				dgvScans.RowCount = files3.Length;
				int num6 = 0;
				string[] array3 = files3;
				foreach (string attachmentfilepath2 in array3)
				{
					dgvScans.Rows[num6].Cells[0].Value = subs.GetFileName(attachmentfilepath2);
					num6++;
				}
				dgvScans.Sort(dgvScans.Columns[0], ListSortDirection.Descending);
				dgvScans.DefaultCellStyle.SelectionBackColor = Color.LightGreen;
				dgvScans.ClearSelection();
				dgvScans.Rows[0].Selected = true;
				dgvScans.CurrentCell = dgvScans.Rows[0].Cells[0];
			}
			if (Operators.CompareString(subs.viewType, "Missing", TextCompare: false) == 0)
			{
				((Form)this).Text = "Missing PDF Files";
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add("FileName", typeof(string));
				int num7 = 0;
				try
				{
					subs.cmd.CommandText = "select top 1 * into scanstemp from scans";
					subs.cmd.ExecuteNonQuery();
					subs.cmd.CommandText = "delete from scanstemp";
					subs.cmd.ExecuteNonQuery();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ProjectData.ClearProjectError();
				}
				subs.dt.Clear();
				((Component)(object)subs.Adapter1).Dispose();
				subs.Adapter1 = new SqlDataAdapter("SELECT * FROM SCANS where scdate > '2024-06-22' and scfile like '%batchscan%'", subs.cn);
				((DbDataAdapter)(object)subs.Adapter1).Fill(subs.dt);
				if (subs.dt.Rows.Count > 0)
				{
					foreach (DataRow row in subs.dt.Rows)
					{
						string text5 = subs.pathPDF + row["SCFILE"].ToString();
						if (!System.IO.File.Exists(text5))
						{
							dataTable2.Rows.Add(text5);
							num7++;
							subs.cmd.CommandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("INSERT INTO SCANSTEMP (SCBAR, SCFILE, SCDATE, SCBATCHNUM, SCTYPE, SCSOURCE, SCSOURCEFILE, SCORDER) values ('", row["SCBAR"]), "','"), subs.DblQ(Conversions.ToString(row["SCFILE"]))), "','"), row["SCDATE"]), "','"), row["SCBATCHNUM"]), "','"), row["SCTYPE"]), "','"), row["SCSOURCE"]), "','"), row["SCSOURCEFILE"]), "',"), row["SCORDER"]), ")"));
							subs.cmd.ExecuteNonQuery();
						}
					}
				}
				dgvScans.Rows.Clear();
				if (num7 <= 0)
				{
					((Control)dgvScans).Enabled = false;
					((Form)this).Close();
					return;
				}
				dgvScans.RowCount = num7;
				int num8 = 0;
				int num9 = num7 - 1;
				for (num8 = 0; num8 <= num9; num8++)
				{
					dgvScans.Rows[num8].Cells[0].Value = dataTable2.Rows[num8]["FileName"].ToString();
				}
				dgvScans.Sort(dgvScans.Columns[0], ListSortDirection.Descending);
				dgvScans.DefaultCellStyle.SelectionBackColor = Color.LightGreen;
				dgvScans.ClearSelection();
				dgvScans.Rows[0].Selected = true;
				dgvScans.CurrentCell = dgvScans.Rows[0].Cells[0];
				string text6 = Conversions.ToString(dgvScans.Rows[0].Cells[0].Value);
				string text7 = filePath + text6;
				if (System.IO.File.Exists(text7))
				{
					imageViewer1.Images.Add(text7);
					imageViewer1.FocusedIndex = imageViewer1.Images.Count - 1;
				}
			}
			imageViewer1.SizeMode = ImageSizeMode.FitToHeight;
		}
	}

	private void ViewScans_Resize(object sender, EventArgs e)
	{
		checked
		{
			((Control)imageViewer1).Width = ((Control)this).Width - 590;
			((Control)imageViewer1).Height = ((Control)this).Height - 90;
			((Control)dgvScans).Height = ((Control)this).Height - 90;
		}
	}

	private void dgvScans_CellEnter(object sender, DataGridViewCellEventArgs e)
	{
		LoadCell();
	}

	private void LoadCell()
	{
		string text = Conversions.ToString(dgvScans.Rows[((DataGridViewBand)dgvScans.CurrentRow).Index].Cells[0].Value);
		string text2 = filePath + text;
		if (System.IO.File.Exists(text2))
		{
			imageViewer1.Images.ClearAndDisposeItems();
			imageViewer1.Images.Add(text2);
			imageViewer1.FocusedIndex = 0;
			((Control)btnDelete).Visible = true;
			((Control)btnMove).Visible = true;
		}
		else
		{
			imageViewer1.Images.ClearAndDisposeItems();
			((Control)btnDelete).Visible = false;
			((Control)btnMove).Visible = false;
		}
	}

	private void CloseImage()
	{
		if (_image != null)
		{
			_image.Dispose();
			_image = null;
		}
		if (_imageStream != null)
		{
			_imageStream.Dispose();
			_imageStream = null;
		}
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
	}

	private void RadioButton1_Click(object sender, EventArgs e)
	{
		RadioButton2.Checked = false;
		imageViewer1.SizeMode = ImageSizeMode.FitToWidth;
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Invalid comparison between Unknown and I4
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		if (((BaseCollection)dgvScans.SelectedRows).Count <= 0 || (int)MessageBox.Show("Delete " + ((BaseCollection)dgvScans.SelectedRows).Count + " selected file(s)? This cannot be undone.", "WinRxBatchScan", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
			return;
		}
		string text = DateAndTime.Now.ToString("MM-dd-yyyy HHmmss");
		string path = subs.pathLog + "Delete_log " + text + ".txt";
		foreach (DataGridViewRow item in (BaseCollection)dgvScans.SelectedRows)
		{
			DataGridViewRow val = item;
			string text2 = Conversions.ToString(val.Cells[0].Value);
			string path2 = filePath + text2;
			if (!System.IO.File.Exists(path2))
			{
				continue;
			}
			imageViewer1.Images.ClearAndDisposeItems();
			CloseImage();
			while (true)
			{
				try
				{
					System.IO.File.Delete(path2);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					if ((int)MessageBox.Show("File in use, unable to delete. Try again?", "WinRxBatchScan", (MessageBoxButtons)5, (MessageBoxIcon)32) == 4)
					{
						ProjectData.ClearProjectError();
						continue;
					}
					ProjectData.ClearProjectError();
					return;
				}
				break;
			}
			System.IO.File.AppendAllText(path, text2 + "\r");
			dgvScans.Rows.Remove(dgvScans.SelectedRows[0]);
			dgvScans.ClearSelection();
			if (dgvScans.Rows.Count > 0)
			{
				dgvScans.Rows[0].Selected = true;
				dgvScans.CurrentCell = dgvScans.Rows[0].Cells[0];
				LoadCell();
			}
		}
	}

	private void btnMove_Click(object sender, EventArgs e)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Invalid comparison between Unknown and I4
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected Obj, but got Unknown
		if (((BaseCollection)dgvScans.SelectedRows).Count <= 0)
		{
			return;
		}
		FolderBrowserDialog val = new FolderBrowserDialog();
		string text = "";
		val.Description = "Select a folder";
		if ((int)((CommonDialog)val).ShowDialog() == 1)
		{
			text = val.SelectedPath + "\\";
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0 || (int)MessageBox.Show("Move selected file(s) to: " + text + "?", "WinRxBatchScan", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
			return;
		}
		string text2 = DateAndTime.Now.ToString("MM-dd-yyyy HHmmss");
		string path = subs.pathLog + "Move_log_" + text2 + ".txt";
		foreach (DataGridViewRow item in (BaseCollection)dgvScans.SelectedRows)
		{
			DataGridViewRow val2 = item;
			string text3 = Conversions.ToString(val2.Cells[0].Value);
			string text4 = filePath + text3;
			if (System.IO.File.Exists(text4))
			{
				imageViewer1.Images.ClearAndDisposeItems();
				CloseImage();
				((ServerComputer)MyProject.Computer).FileSystem.MoveFile(text4, text + subs.GetFileName(text4), true);
				System.IO.File.AppendAllText(path, text3 + " moved to: " + text + "\r");
				dgvScans.Rows.Remove(dgvScans.SelectedRows[0]);
				dgvScans.ClearSelection();
				dgvScans.Rows[0].Selected = true;
				dgvScans.CurrentCell = dgvScans.Rows[0].Cells[0];
				LoadCell();
			}
		}
	}

	private void ViewReview_FormClosing(object sender, FormClosingEventArgs e)
	{
		CloseImage();
		imageViewer1.Images.ClearAndDisposeItems();
	}

	private void btnReprocess_Click(object sender, EventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		if (((BaseCollection)dgvScans.SelectedRows).Count <= 0 || (int)MessageBox.Show("Reprocess " + ((BaseCollection)dgvScans.SelectedRows).Count + " selected file(s)?", "WinRxBatchScan", (MessageBoxButtons)4, (MessageBoxIcon)32) != 6)
		{
			return;
		}
		bool flag = MyProject.Forms.MainForm.chkDuplex2.Checked;
		bool duplexMode = subs.duplexMode2;
		subs.duplexMode2 = false;
		MyProject.Forms.MainForm.chkDuplex2.Checked = false;
		foreach (DataGridViewRow item in (BaseCollection)dgvScans.SelectedRows)
		{
			DataGridViewRow val = item;
			string text = Conversions.ToString(val.Cells[0].Value);
			string text2 = filePath + text;
			if (System.IO.File.Exists(text2))
			{
				imageViewer1.Images.ClearAndDisposeItems();
				CloseImage();
				((ServerComputer)MyProject.Computer).FileSystem.MoveFile(text2, subs.pathIncoming + subs.GetFileName(text2), true);
				dgvScans.Rows.Remove(dgvScans.SelectedRows[0]);
				dgvScans.ClearSelection();
				if (dgvScans.Rows.Count > 0)
				{
					dgvScans.Rows[0].Selected = true;
					dgvScans.CurrentCell = dgvScans.Rows[0].Cells[0];
					LoadCell();
				}
			}
		}
		MyProject.Forms.MainForm.TimerCheckPDFs.Enabled = false;
		MyProject.Forms.MainForm.CheckScanJobs();
		MyProject.Forms.MainForm.recognitionProgressBar.Value = 0;
		MyProject.Forms.MainForm.TimerCheckPDFs.Enabled = true;
		subs.duplexMode2 = duplexMode;
		MyProject.Forms.MainForm.chkDuplex2.Checked = flag;
		MessageBox.Show("reprocess done", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)64);
	}
}

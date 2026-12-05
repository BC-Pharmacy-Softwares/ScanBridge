using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Vintasoft.Barcode;

namespace WinRxBatchScan;

public class SelectPdfPageForm : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("buttonOK")]
	private Button _buttonOK;

	private Label label1;

	private ComboBox pages;

	private string _labelText;

	private bool _selected;

	protected virtual Button buttonOK
	{
		[CompilerGenerated]
		get
		{
			return _buttonOK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = buttonOK_Click;
			Button val = _buttonOK;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_buttonOK = value;
			val = _buttonOK;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		buttonOK = new Button();
		label1 = new Label();
		pages = new ComboBox();
		((Control)this).SuspendLayout();
		((Control)buttonOK).Location = new Point(167, 37);
		((Control)buttonOK).Name = "buttonOK";
		((Control)buttonOK).Size = new Size(75, 28);
		((Control)buttonOK).TabIndex = 4;
		((ButtonBase)buttonOK).Text = "Select";
		((ButtonBase)buttonOK).UseVisualStyleBackColor = true;
		label1.AutoSize = true;
		((Control)label1).Location = new Point(7, 10);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(281, 13);
		((Control)label1).TabIndex = 3;
		label1.Text = "This PDF file contains {0} pages with images, select page:";
		pages.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)pages).FormattingEnabled = true;
		((Control)pages).Location = new Point(294, 7);
		((Control)pages).Name = "pages";
		((Control)pages).Size = new Size(86, 21);
		((Control)pages).TabIndex = 5;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(399, 73);
		((Control)this).Controls.Add((Control)(object)pages);
		((Control)this).Controls.Add((Control)(object)buttonOK);
		((Control)this).Controls.Add((Control)(object)label1);
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormPdfPageSelect";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Text = "Select PDF page number";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	public SelectPdfPageForm()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		((Form)this).FormClosing += FormPdfPageSelect_FormClosing;
		components = null;
		InitializeComponent();
		_labelText = label1.Text;
	}

	private void FormPdfPageSelect_FormClosing(object sender, FormClosingEventArgs e)
	{
		((Control)this).Visible = false;
		((CancelEventArgs)(object)e).Cancel = true;
	}

	private void buttonOK_Click(object sender, EventArgs e)
	{
		_selected = true;
		((Form)this).Close();
	}

	private Image GetImageFromPage(PdfImageViewer viewer, int pageIndex)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected Obj, but got Unknown
		string[] imageNames = viewer.GetImageNames(pageIndex);
		ArrayList arrayList = new ArrayList();
		checked
		{
			int num = imageNames.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				try
				{
					arrayList.Add(viewer.GetImage(pageIndex, imageNames[i]));
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					subs.workFileError = true;
					subs.workFileErrorMsg = $"Image '{imageNames[i]}': {ex2.Message}";
					ProjectData.ClearProjectError();
				}
			}
			if (arrayList.Count == 0)
			{
				return null;
			}
			if (arrayList.Count == 1)
			{
				return (Image)arrayList[0];
			}
			int num2 = 5;
			int num3 = 0;
			int num4 = 0;
			int count = arrayList.Count;
			int num5 = count - 1;
			for (int j = 0; j <= num5; j++)
			{
				Image val = (Image)arrayList[j];
				if (num4 < val.Width)
				{
					num4 = val.Width;
				}
				num3 += val.Height;
			}
			num4 += 3;
			num3 += (count + 1) * num2;
			Bitmap val2 = new Bitmap(num4, num3, (PixelFormat)137224);
			Graphics val3 = Graphics.FromImage((Image)(object)val2);
			val3.FillRectangle(Brushes.White, new Rectangle(0, 0, num4, num3));
			int num6 = 1;
			int num7 = count - 1;
			for (int k = 0; k <= num7; k++)
			{
				Image val4 = (Image)arrayList[k];
				val3.DrawImageUnscaled(val4, new Point(1, num6));
				num6 += val4.Height + num2;
				val4.Dispose();
			}
			val3.Dispose();
			return (Image)(object)val2;
		}
	}

	public Image SelectImage(string pdfFileName)
	{
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		PdfImageViewer pdfImageViewer = default;
		Image result;
		try
		{
			pdfImageViewer = new PdfImageViewer(pdfFileName);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			pdfImageViewer.Dispose();
			subs.workFileError = true;
			subs.workFileErrorMsg = ex2.Message;
			result = null;
			ProjectData.ClearProjectError();
			goto IL_0174;
		}
		checked
		{
			try
			{
				pages.Items.Clear();
				int num = pdfImageViewer.PageCount - 1;
				for (int i = 0; i <= num; i++)
				{
					int num2 = pdfImageViewer.GetImageNames(i).Length;
					if (num2 > 0)
					{
						pages.Items.Add((object)(i + 1));
					}
				}
				if (pages.Items.Count == 0)
				{
					pdfImageViewer.Dispose();
					subs.workFileError = true;
					subs.workFileErrorMsg = "Images in PDF file are not found.";
					result = null;
				}
				else
				{
					pages.SelectedIndex = 0;
					if (pages.Items.Count == 1)
					{
						result = GetImageFromPage(pdfImageViewer, 0);
					}
					else
					{
						label1.Text = string.Format(_labelText, pages.Items.Count);
						_selected = false;
						((Form)this).ShowDialog();
						if (_selected)
						{
							Image imageFromPage = GetImageFromPage(pdfImageViewer, Conversions.ToInteger(pages.SelectedItem) - 1);
							result = imageFromPage;
						}
						else
						{
							result = null;
						}
					}
				}
			}
			finally
			{
				pdfImageViewer.Dispose();
			}
			goto IL_0174;
		}
		IL_0174:
		return result;
	}
}

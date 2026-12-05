using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using LogicNP.CryptoLicensing;
using Microsoft.VisualBasic.CompilerServices;

namespace WinRxBatchScan;

[DesignerGenerated]
public class keycode : Form
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtCur")]
	private TextBox _txtCur;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtNew")]
	private TextBox _txtNew;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnPaste")]
	private Button _btnPaste;

	public string FILE_NAME;

	internal virtual TextBox txtCur
	{
		[CompilerGenerated]
		get
		{
			return _txtCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtCur = value;
		}
	}

	internal virtual TextBox txtNew
	{
		[CompilerGenerated]
		get
		{
			return _txtNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtNew = value;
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
			EventHandler eventHandler = btnUpdate_Click;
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

	internal virtual Button btnPaste
	{
		[CompilerGenerated]
		get
		{
			return _btnPaste;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler eventHandler = btnPaste_Click;
			Button val = _btnPaste;
			if (val != null)
			{
				((Control)val).Click -= eventHandler;
			}
			_btnPaste = value;
			val = _btnPaste;
			if (val != null)
			{
				((Control)val).Click += eventHandler;
			}
		}
	}

	public keycode()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		((Control)this).KeyPress += keycode_KeyPress;
		((Form)this).Load += keycode_Load;
		((Control)this).KeyDown += keycode_KeyDown;
		FILE_NAME = "\\winrx\\WinRxBatchScan.licx";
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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected Obj, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		txtCur = new TextBox();
		txtNew = new TextBox();
		btnUpdate = new Button();
		Label1 = new Label();
		Label2 = new Label();
		btnPaste = new Button();
		((Control)this).SuspendLayout();
		((Control)txtCur).Enabled = false;
		((Control)txtCur).Location = new Point(23, 29);
		((Control)txtCur).Name = "txtCur";
		((Control)txtCur).Size = new Size(662, 20);
		((Control)txtCur).TabIndex = 0;
		((Control)txtNew).Location = new Point(23, 85);
		((Control)txtNew).Name = "txtNew";
		((Control)txtNew).Size = new Size(662, 20);
		((Control)txtNew).TabIndex = 1;
		((Control)btnUpdate).Location = new Point(553, 111);
		((Control)btnUpdate).Name = "btnUpdate";
		((Control)btnUpdate).Size = new Size(132, 27);
		((Control)btnUpdate).TabIndex = 2;
		((ButtonBase)btnUpdate).Text = "Update Keycode";
		((ButtonBase)btnUpdate).UseVisualStyleBackColor = true;
		Label1.AutoSize = true;
		((Control)Label1).ForeColor = SystemColors.ButtonHighlight;
		((Control)Label1).Location = new Point(23, 13);
		((Control)Label1).Name = "Label1";
		((Control)Label1).Size = new Size(86, 13);
		((Control)Label1).TabIndex = 3;
		Label1.Text = "Current Keycode";
		Label2.AutoSize = true;
		((Control)Label2).ForeColor = SystemColors.ButtonHighlight;
		((Control)Label2).Location = new Point(23, 69);
		((Control)Label2).Name = "Label2";
		((Control)Label2).Size = new Size(74, 13);
		((Control)Label2).TabIndex = 4;
		Label2.Text = "New Keycode";
		((Control)btnPaste).Location = new Point(23, 111);
		((Control)btnPaste).Name = "btnPaste";
		((Control)btnPaste).Size = new Size(132, 27);
		((Control)btnPaste).TabIndex = 5;
		((ButtonBase)btnPaste).Text = "Paste From Clipboard";
		((ButtonBase)btnPaste).UseVisualStyleBackColor = true;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.LightSlateGray;
		((Form)this).ClientSize = new Size(718, 158);
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)btnPaste);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)btnUpdate);
		((Control)this).Controls.Add((Control)(object)txtNew);
		((Control)this).Controls.Add((Control)(object)txtCur);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Form)this).KeyPreview = true;
		((Control)this).Name = "keycode";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Update WinRxBatchScan Keycode";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void keycode_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void keycode_Load(object sender, EventArgs e)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (File.Exists(FILE_NAME))
		{
			StreamReader streamReader = new StreamReader(FILE_NAME);
			string text = streamReader.ReadLine();
			streamReader.Close();
			txtCur.Text = text;
		}
		else
		{
			MessageBox.Show("License file not found.\r\rhelpcomputersoftware.com", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)48);
			((Form)this).Close();
		}
	}

	private void keycode_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)e.KeyCode == 27)
		{
			((Form)this).Close();
		}
	}

	private void btnPaste_Click(object sender, EventArgs e)
	{
		txtNew.Text = Clipboard.GetText();
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		string validationKey = "AMAAMACMpZ3lndBuneViCJOzYifMYXR4QNdyQ/nNOMh3AGSFYflAsPgaOsbsZf7mUYsAH/sDAAEAAQ==";
		string text = txtNew.Text;
		CryptoLicense cryptoLicense = new CryptoLicense(text, validationKey);
		if (cryptoLicense.Status != LicenseStatus.Valid)
		{
			MessageBox.Show("License validation failed. Invalid keycode.\r\rhelpcomputersoftware.com", "WinRxBatchScan", (MessageBoxButtons)0, (MessageBoxIcon)48);
			return;
		}
		StreamWriter streamWriter = new StreamWriter(FILE_NAME);
		streamWriter.Write(txtNew.Text);
		streamWriter.Close();
		((Form)this).Close();
	}
}

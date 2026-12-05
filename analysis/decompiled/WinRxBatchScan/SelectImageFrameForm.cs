using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace WinRxBatchScan;

public class SelectImageFrameForm : Form
{
	private IContainer components;

	private Label label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("buttonOK")]
	private Button _buttonOK;

	private NumericUpDown frameNumber;

	private string _labelText;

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
			EventHandler eventHandler = button1_Click;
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		label1 = new Label();
		buttonOK = new Button();
		frameNumber = new NumericUpDown();
		((ISupportInitialize)frameNumber).BeginInit();
		((Control)this).SuspendLayout();
		label1.AutoSize = true;
		((Control)label1).Location = new Point(12, 14);
		((Control)label1).Name = "label1";
		((Control)label1).Size = new Size(218, 13);
		((Control)label1).TabIndex = 0;
		label1.Text = "This image contains {0} frames, select frame:";
		((Control)buttonOK).Location = new Point(144, 40);
		((Control)buttonOK).Name = "buttonOK";
		((Control)buttonOK).Size = new Size(75, 23);
		((Control)buttonOK).TabIndex = 1;
		((ButtonBase)buttonOK).Text = "Select";
		((ButtonBase)buttonOK).UseVisualStyleBackColor = true;
		((Control)frameNumber).Location = new Point(254, 12);
		frameNumber.Minimum = new decimal(new int[4] { 1, 0, 0, 0 });
		((Control)frameNumber).Name = "frameNumber";
		((Control)frameNumber).Size = new Size(82, 20);
		((Control)frameNumber).TabIndex = 2;
		frameNumber.Value = new decimal(new int[4] { 1, 0, 0, 0 });
		((Form)this).AcceptButton = (IButtonControl)(object)buttonOK;
		((ContainerControl)this).AutoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).ClientSize = new Size(348, 71);
		((Control)this).Controls.Add((Control)(object)frameNumber);
		((Control)this).Controls.Add((Control)(object)buttonOK);
		((Control)this).Controls.Add((Control)(object)label1);
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Form)this).MaximizeBox = false;
		((Form)this).MinimizeBox = false;
		((Control)this).Name = "FormFrameSelect";
		((Form)this).ShowIcon = false;
		((Form)this).ShowInTaskbar = false;
		((Form)this).StartPosition = (FormStartPosition)4;
		((Form)this).Text = "Frame select";
		((ISupportInitialize)frameNumber).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	public SelectImageFrameForm()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected Obj, but got Unknown
		((Form)this).FormClosing += FormPageSelect_FormClosing;
		components = null;
		InitializeComponent();
		_labelText = label1.Text;
	}

	public void SelectFrame(Image image)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		FrameDimension val = new FrameDimension(image.FrameDimensionsList[0]);
		int frameCount = image.GetFrameCount(val);
		if (frameCount != 1)
		{
			if (decimal.Compare(frameNumber.Value, new decimal(frameCount)) > 0)
			{
				frameNumber.Value = 1m;
			}
			frameNumber.Maximum = new decimal(frameCount);
			label1.Text = string.Format(_labelText, frameCount);
			((Form)this).ShowDialog();
			image.SelectActiveFrame(val, checked(Convert.ToInt32(Math.Truncate(frameNumber.Value)) - 1));
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void FormPageSelect_FormClosing(object sender, FormClosingEventArgs e)
	{
		((Control)this).Visible = false;
		((CancelEventArgs)(object)e).Cancel = true;
	}
}

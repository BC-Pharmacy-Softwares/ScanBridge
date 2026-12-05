using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace WinRxBatchScan;

[StandardModule]
internal sealed class modEmbedFont
{
	public static Font GetFont(Assembly aAssembly, string strFontName, int intFontSize, FontStyle fsFontStyle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected Obj, but got Unknown
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		PrivateFontCollection val = new PrivateFontCollection();
		try
		{
			byte[] array = bRawFontData(aAssembly, strFontName);
			IntPtr intPtr = Marshal.AllocCoTaskMem(array.Length);
			Marshal.Copy(array, 0, intPtr, array.Length);
			val.AddMemoryFont(intPtr, array.Length);
			Marshal.FreeCoTaskMem(intPtr);
			return new Font(((FontCollection)val).Families[0], (float)intFontSize, fsFontStyle);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static byte[] bRawFontData(Assembly aAssembly, string strFontName)
	{
		checked
		{
			using Stream stream = aAssembly.GetManifestResourceStream(strFontName);
			if (stream == null)
			{
				throw new Exception($"Cannot load font() '{strFontName}'");
			}
			byte[] array = new byte[(int)(stream.Length - 1) + 1];
			stream.Read(array, 0, (int)stream.Length);
			return array;
		}
	}
}

using PDFtoImage;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using SkiaSharp;
using ZXing;
using ZXing.Common;

namespace ScanBridge;

internal static class PdfScanner
{
    public const string BlankBackReason = "Blank duplex back detected automatically";

    public static Review Scan(string path, Layout layout, bool omitBlankBacks = false)
    {
        using var input = File.OpenRead(path);
        var pages = new List<Page>();
        foreach (var bitmap in Conversion.ToImages(input, options: new RenderOptions(Dpi: 200)))
        {
            using (bitmap)
            using (var normalized = bitmap.Copy(SKColorType.Bgra8888))
            {
                var number = pages.Count + 1;
                var omit = omitBlankBacks && layout == Layout.Duplex && number % 2 == 0 && IsBlank(normalized);
                pages.Add(new Page(number, omit ? [] : ReadLabels(normalized), omit ? BlankBackReason : null));
            }
        }
        if (pages.Count == 0)
            throw new InvalidDataException("The PDF contains no pages.");
        return Review.Group(pages.ToArray(), layout);
    }

    internal static string[] ReadLabels(SKBitmap image)
    {
        var reader = new BarcodeReaderGeneric
        {
            AutoRotate = true,
            Options = new DecodingOptions
            {
                TryHarder = true,
                PossibleFormats = [BarcodeFormat.CODE_39, BarcodeFormat.CODE_128]
            }
        };
        var labels = new HashSet<string>(StringComparer.Ordinal);
        var supplementalCode39 = new Dictionary<string, int>(StringComparer.Ordinal);
        Decode(image, deskewed: false);
        using var rotationSource = SKImage.FromBitmap(image);
        // Scan each tilt even after a successful read. A shared page can carry
        // a second label at a different angle.
        foreach (var angle in new[] { -4f, 4f, -8f, 8f })
        {
            var radians = MathF.Abs(angle) * MathF.PI / 180;
            var width = (int)MathF.Ceiling(image.Width * MathF.Cos(radians) + image.Height * MathF.Sin(radians)) + 32;
            var height = (int)MathF.Ceiling(image.Height * MathF.Cos(radians) + image.Width * MathF.Sin(radians)) + 32;
            using var rotated = new SKBitmap(width, height, SKColorType.Bgra8888, SKAlphaType.Opaque);
            using var canvas = new SKCanvas(rotated);
            canvas.Clear(SKColors.White);
            canvas.Translate(width / 2f, height / 2f);
            canvas.RotateDegrees(angle);
            canvas.DrawImage(rotationSource, -image.Width / 2f, -image.Height / 2f,
                new SKSamplingOptions(SKFilterMode.Linear));
            Decode(rotated, deskewed: true);
        }
        return labels.Order(StringComparer.Ordinal).ToArray();

        void Decode(SKBitmap bitmap, bool deskewed)
        {
            var source = new RGBLuminanceSource(bitmap.Bytes, bitmap.Width, bitmap.Height,
                RGBLuminanceSource.BitmapFormat.BGRA32);
            foreach (var result in reader.DecodeMultiple(source) ?? [])
            {
                if (!deskewed || result.BarcodeFormat != BarcodeFormat.CODE_39)
                {
                    labels.Add(result.Text);
                    continue;
                }

                // Code 39 does not always carry a checksum. Require agreement
                // across deskew passes before accepting a new rotated result.
                if (result.Text.Length >= 3)
                {
                    var confirmations = supplementalCode39.GetValueOrDefault(result.Text) + 1;
                    supplementalCode39[result.Text] = confirmations;
                    if (confirmations >= 2)
                        labels.Add(result.Text);
                }
            }
        }
    }

    private static bool IsBlank(SKBitmap bitmap)
    {
        var pixels = bitmap.Bytes;
        for (var i = 0; i < pixels.Length; i += 4)
            if (pixels[i] < 225 || pixels[i + 1] < 225 || pixels[i + 2] < 225)
                return false;
        return true;
    }

    public static void Export(string source, int[] pages, string destination)
    {
        var staging = destination + "." + Guid.NewGuid().ToString("N") + ".partial";
        try
        {
            using var original = PdfReader.Open(source, PdfDocumentOpenMode.Import);
            using var output = new PdfDocument();
            foreach (var page in pages)
                output.AddPage(original.Pages[page - 1]);
            output.Save(staging);
            File.Move(staging, destination);
        }
        finally { File.Delete(staging); }
    }

    public static Image Preview(string path, int page)
    {
        using var input = File.OpenRead(path);
        using var bitmap = Conversion.ToImage(input, page: page - 1, options: new RenderOptions(Dpi: 115));
        using var encoded = bitmap.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = encoded.AsStream();
        using var image = Image.FromStream(stream);
        return new Bitmap(image);
    }
}

using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media.Imaging;

namespace SafeExamBrowser.UserInterface.Desktop.Utilities
{
    internal static class ScreenshotImage
    {
        internal static Bitmap Capture(Rectangle bounds)
        {
            var bitmap = new Bitmap(bounds.Width, bounds.Height, PixelFormat.Format24bppRgb);

            try
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.CopyFromScreen(bounds.X, bounds.Y, 0, 0, bounds.Size, CopyPixelOperation.SourceCopy);
                }

                return bitmap;
            }
            catch
            {
                bitmap.Dispose();
                throw;
            }
        }

        internal static byte[] EncodePng(Bitmap bitmap)
        {
            using (var stream = new MemoryStream())
            {
                bitmap.Save(stream, ImageFormat.Png);
                return stream.ToArray();
            }
        }

        internal static byte[] EncodePng(Bitmap bitmap, Rectangle region)
        {
            using (var cropped = bitmap.Clone(region, PixelFormat.Format24bppRgb))
            {
                return EncodePng(cropped);
            }
        }

        internal static BitmapSource CreateClipboardImage(byte[] png)
        {
            using (var stream = new MemoryStream(png, false))
            {
                var image = new BitmapImage();
                image.BeginInit();
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.StreamSource = stream;
                image.EndInit();
                image.Freeze();

                return image;
            }
        }
    }
}

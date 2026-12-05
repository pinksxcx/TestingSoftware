using System.Drawing;
using PixelFormat = System.Drawing.Imaging.PixelFormat;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SafeExamBrowser.UserInterface.Desktop.Utilities;

namespace SafeExamBrowser.UserInterface.Desktop.UnitTests
{
    [TestClass]
    public class ScreenshotImageTests
    {
        [TestMethod]
        public void CroppedPngContainsOnlySelectedPixels()
        {
            using (var bitmap = new Bitmap(4, 3, PixelFormat.Format24bppRgb))
            {
                using (var graphics = Graphics.FromImage(bitmap)) graphics.Clear(System.Drawing.Color.Red);
                bitmap.SetPixel(1, 1, System.Drawing.Color.Lime);
                bitmap.SetPixel(2, 1, System.Drawing.Color.Blue);

                using (var stream = new MemoryStream(ScreenshotImage.EncodePng(bitmap, new Rectangle(1, 1, 2, 1))))
                using (var decoded = new Bitmap(stream))
                {
                    Assert.AreEqual(2, decoded.Width);
                    Assert.AreEqual(1, decoded.Height);
                    Assert.AreEqual(System.Drawing.Color.Lime.ToArgb(), decoded.GetPixel(0, 0).ToArgb());
                    Assert.AreEqual(System.Drawing.Color.Blue.ToArgb(), decoded.GetPixel(1, 0).ToArgb());
                }
            }
        }

        [TestMethod]
        public void ActualScreenCaptureProducesAnEncodableImage()
        {
            using (var bitmap = ScreenshotImage.Capture(new Rectangle(0, 0, 1, 1)))
            using (var stream = new MemoryStream(ScreenshotImage.EncodePng(bitmap)))
            using (var decoded = new Bitmap(stream))
            {
                Assert.AreEqual(1, decoded.Width);
                Assert.AreEqual(1, decoded.Height);
                Assert.AreEqual(255, decoded.GetPixel(0, 0).A);
            }
        }

        [TestMethod]
        public void SavedPngPreservesOpaqueScreenshotPixels()
        {
            using (var bitmap = new Bitmap(2, 2, PixelFormat.Format24bppRgb))
            {
                bitmap.SetPixel(0, 0, System.Drawing.Color.FromArgb(23, 67, 159));
                var png = ScreenshotImage.EncodePng(bitmap);

                using (var stream = new MemoryStream(png))
                using (var decoded = new Bitmap(stream))
                {
                    Assert.AreEqual(255, decoded.GetPixel(0, 0).A);
                    Assert.AreEqual(23, decoded.GetPixel(0, 0).R);
                    Assert.AreEqual(67, decoded.GetPixel(0, 0).G);
                    Assert.AreEqual(159, decoded.GetPixel(0, 0).B);
                }
            }
        }

        [TestMethod]
        public void ClipboardImageRemainsReadableAfterSourceBitmapIsDisposed()
        {
            BitmapSource image;

            using (var bitmap = new Bitmap(2, 2, PixelFormat.Format24bppRgb))
            {
                bitmap.SetPixel(0, 0, System.Drawing.Color.FromArgb(23, 67, 159));
                image = ScreenshotImage.CreateClipboardImage(ScreenshotImage.EncodePng(bitmap));
            }

            var converted = new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0);
            var pixels = new byte[16];
            converted.CopyPixels(pixels, 8, 0);

            Assert.IsTrue(image.IsFrozen);
            Assert.AreEqual(159, pixels[0]);
            Assert.AreEqual(67, pixels[1]);
            Assert.AreEqual(23, pixels[2]);
            Assert.AreEqual(255, pixels[3]);
        }
    }
}

using System.Drawing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SafeExamBrowser.UserInterface.Desktop.Utilities;

namespace SafeExamBrowser.UserInterface.Desktop.UnitTests
{
    [TestClass]
    public class ScreenshotRegionTests
    {
        [TestMethod]
        public void DragMapsToPhysicalScreenshotPixels()
        {
            var result = ScreenshotRegion.FromDrag(10, 20, 110, 70, 1000, 500, 2000, 1000);

            Assert.AreEqual(new Rectangle(20, 40, 200, 100), result);
        }

        [TestMethod]
        public void ReverseDragProducesSameRegion()
        {
            var result = ScreenshotRegion.FromDrag(110, 70, 10, 20, 1000, 500, 2000, 1000);

            Assert.AreEqual(new Rectangle(20, 40, 200, 100), result);
        }

        [TestMethod]
        public void DragClampsToScreenshotEdges()
        {
            var result = ScreenshotRegion.FromDrag(-20, -10, 1200, 800, 1000, 500, 2000, 1000);

            Assert.AreEqual(new Rectangle(0, 0, 2000, 1000), result);
        }

        [TestMethod]
        public void FractionalDpiKeepsAllSelectedPixels()
        {
            var result = ScreenshotRegion.FromDrag(1, 1, 3, 3, 100, 100, 150, 150);

            Assert.AreEqual(new Rectangle(1, 1, 4, 4), result);
        }

        [TestMethod]
        public void ClickWithoutDragDoesNotProduceScreenshot()
        {
            Assert.AreEqual(Rectangle.Empty, ScreenshotRegion.FromDrag(10, 10, 10, 10, 100, 100, 150, 150));
        }

        [TestMethod]
        public void EmptyViewportDoesNotProduceScreenshot()
        {
            Assert.AreEqual(Rectangle.Empty, ScreenshotRegion.FromDrag(1, 1, 10, 10, 0, 100, 150, 150));
        }
    }
}

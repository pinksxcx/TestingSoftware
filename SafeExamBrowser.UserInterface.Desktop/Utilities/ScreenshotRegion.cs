using System;
using System.Drawing;

namespace SafeExamBrowser.UserInterface.Desktop.Utilities
{
    internal static class ScreenshotRegion
    {
        internal static Rectangle FromDrag(double x1, double y1, double x2, double y2,
            double viewportWidth, double viewportHeight, int imageWidth, int imageHeight)
        {
            if (viewportWidth <= 0 || viewportHeight <= 0 || imageWidth <= 0 || imageHeight <= 0 || x1 == x2 || y1 == y2)
            {
                return Rectangle.Empty;
            }

            var left = Math.Max(0, Math.Min(viewportWidth, Math.Min(x1, x2)));
            var top = Math.Max(0, Math.Min(viewportHeight, Math.Min(y1, y2)));
            var right = Math.Max(0, Math.Min(viewportWidth, Math.Max(x1, x2)));
            var bottom = Math.Max(0, Math.Min(viewportHeight, Math.Max(y1, y2)));

            if (right <= left || bottom <= top)
            {
                return Rectangle.Empty;
            }

            return Rectangle.FromLTRB(
                (int)Math.Floor(left * imageWidth / viewportWidth),
                (int)Math.Floor(top * imageHeight / viewportHeight),
                Math.Min(imageWidth, (int)Math.Ceiling(right * imageWidth / viewportWidth)),
                Math.Min(imageHeight, (int)Math.Ceiling(bottom * imageHeight / viewportHeight)));
        }
    }
}

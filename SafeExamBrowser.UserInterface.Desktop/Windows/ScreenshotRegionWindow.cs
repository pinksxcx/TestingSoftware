using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SafeExamBrowser.UserInterface.Desktop.Utilities;
using DrawingRectangle = System.Drawing.Rectangle;
using ShapePath = System.Windows.Shapes.Path;
using ShapeRectangle = System.Windows.Shapes.Rectangle;

namespace SafeExamBrowser.UserInterface.Desktop.Windows
{
    internal sealed class ScreenshotRegionWindow : Window
    {
        private readonly BitmapSource screenshot;
        private readonly ShapePath shade;
        private readonly ShapeRectangle outline;
        private Point? dragStart;
        private Point dragEnd;

        internal DrawingRectangle SelectedRegion { get; private set; }

        internal ScreenshotRegionWindow(BitmapSource screenshot, DrawingRectangle screenBounds)
        {
            this.screenshot = screenshot;
            Title = "Select screenshot area";
            WindowStyle = WindowStyle.None;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.Manual;
            ShowInTaskbar = false;
            Topmost = true;
            Cursor = Cursors.Cross;
            Background = Brushes.Black;

            var surface = new Grid { ClipToBounds = true, Background = Brushes.Transparent };
            surface.Children.Add(new Image { Source = screenshot, Stretch = Stretch.Fill, IsHitTestVisible = false });
            shade = new ShapePath { Fill = new SolidColorBrush(Color.FromArgb(140, 0, 0, 0)), IsHitTestVisible = false };
            surface.Children.Add(shade);
            var canvas = new Canvas { IsHitTestVisible = false };
            outline = new ShapeRectangle { Stroke = SystemColors.HighlightBrush, StrokeThickness = 2, Visibility = Visibility.Collapsed };
            canvas.Children.Add(outline);
            surface.Children.Add(canvas);
            surface.Children.Add(new TextBlock
            {
                Text = "Drag to select an area. Esc or right-click cancels.",
                Foreground = Brushes.White,
                Background = new SolidColorBrush(Color.FromArgb(200, 0, 0, 0)),
                Padding = new Thickness(12, 8, 12, 8),
                Margin = new Thickness(16),
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                IsHitTestVisible = false
            });
            Content = surface;

            SourceInitialized += (s, e) =>
            {
                if (!SetWindowPos(new WindowInteropHelper(this).Handle, new IntPtr(-1),
                    screenBounds.X, screenBounds.Y, screenBounds.Width, screenBounds.Height, 0))
                {
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                }
            };
            SizeChanged += (s, e) => DrawSelection();
            MouseLeftButtonDown += (s, e) =>
            {
                BeginSelection(e.GetPosition(this));
                e.Handled = true;
            };
            MouseMove += (s, e) =>
            {
                if (dragStart.HasValue)
                {
                    dragEnd = e.GetPosition(this);
                    DrawSelection();
                }
            };
            MouseLeftButtonUp += (s, e) =>
            {
                CompleteSelection(e.GetPosition(this));
                e.Handled = true;
            };
            MouseRightButtonDown += (s, e) => { DialogResult = false; e.Handled = true; };
            LostMouseCapture += (s, e) => { dragStart = null; DrawSelection(); };
            KeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    DialogResult = false;
                    e.Handled = true;
                }
            };
        }

        private void BeginSelection(Point point)
        {
            dragStart = point;
            dragEnd = point;
            CaptureMouse();
            DrawSelection();
        }

        private void CompleteSelection(Point point)
        {
            if (!dragStart.HasValue)
            {
                return;
            }

            var start = dragStart.Value;
            dragStart = null;
            ReleaseMouseCapture();
            SelectedRegion = ScreenshotRegion.FromDrag(start.X, start.Y, point.X, point.Y,
                ActualWidth, ActualHeight, screenshot.PixelWidth, screenshot.PixelHeight);

            if (!SelectedRegion.IsEmpty)
            {
                DialogResult = true;
            }
            else
            {
                outline.Visibility = Visibility.Collapsed;
                DrawSelection();
            }
        }

        private void DrawSelection()
        {
            var viewport = new Rect(0, 0, Math.Max(0, ActualWidth), Math.Max(0, ActualHeight));
            var selection = dragStart.HasValue ? Rect.Intersect(new Rect(dragStart.Value, dragEnd), viewport) : Rect.Empty;
            shade.Data = selection.IsEmpty
                ? (Geometry)new RectangleGeometry(viewport)
                : new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(viewport), new RectangleGeometry(selection));
            outline.Visibility = selection.IsEmpty ? Visibility.Collapsed : Visibility.Visible;

            if (!selection.IsEmpty)
            {
                Canvas.SetLeft(outline, selection.Left);
                Canvas.SetTop(outline, selection.Top);
                outline.Width = selection.Width;
                outline.Height = selection.Height;
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(IntPtr window, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
    }
}

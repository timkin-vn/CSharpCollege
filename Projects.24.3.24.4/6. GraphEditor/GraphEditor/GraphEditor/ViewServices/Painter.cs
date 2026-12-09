using GraphEditor.ViewModels;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace GraphEditor.ViewServices
{
    internal class Painter
    {
        private static void DrawShape(Graphics g, RectangleViewModel shape, Pen pen, Brush brush)
        {
            var polygon = shape.Polygon;
            if (polygon == null)
            {
                if (brush != null)
                {
                    g.FillEllipse(brush, shape.Rectangle);
                }

                g.DrawEllipse(pen, shape.Rectangle);
                return;
            }

            if (brush != null)
            {
                g.FillPolygon(brush, polygon);
            }

            g.DrawPolygon(pen, polygon);
        }

        public void Paint(Graphics g, PictureViewModel viewModel, bool isInteractive)
        {
            if (viewModel == null || viewModel.Rectangles == null)
            {
                return;
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;

            foreach (var rectangle in viewModel.Rectangles)
            {
                using (var pen = new Pen(rectangle.BorderColor, 3))
                using (var brush = new SolidBrush(rectangle.FillColor))
                {
                    DrawShape(g, rectangle, pen, brush);
                }
            }

            if (viewModel.SelectedRectangles != null)
            {
                foreach (var rectangle in viewModel.SelectedRectangles)
                {
                    using (var selectPen = new Pen(Color.Red, 2))
                    using (var framePen = new Pen(Color.Red, 1) { DashStyle = DashStyle.Dot })
                    {
                        DrawShape(g, rectangle, selectPen, null);

                        // у непрямоугольных фигур показываем и рамку, по которой меняется размер
                        if (rectangle.Kind != Business.Models.ShapeKind.Rectangle)
                        {
                            g.DrawRectangle(framePen, rectangle.Rectangle);
                        }
                    }
                }
            }

            if (isInteractive && viewModel.SelectionFrame.HasValue)
            {
                using (var framePen = new Pen(Color.DimGray, 1) { DashStyle = DashStyle.Dash })
                using (var frameBrush = new SolidBrush(Color.FromArgb(40, Color.DodgerBlue)))
                {
                    g.FillRectangle(frameBrush, viewModel.SelectionFrame.Value);
                    g.DrawRectangle(framePen, viewModel.SelectionFrame.Value);
                }
            }

            if (isInteractive)
            {
                var pen = Pens.Black;
                var activeBrush = Brushes.Black;
                var inactiveBrush = Brushes.White;

                foreach (var marker in viewModel.Markers)
                {
                    var brush = marker.IsActive ? activeBrush : inactiveBrush;

                    g.FillRectangle(brush, marker.Rectangle);
                    g.DrawRectangle(pen, marker.Rectangle);
                }
            }
        }
    }
}
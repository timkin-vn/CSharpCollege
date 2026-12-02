using GraphEditor.Business.Models;
using GraphEditor.ViewModels;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;

namespace GraphEditor.ViewServices
{
    internal class Painter
    {
        public int BorderThickness { get; set; } = 3;

        public void Paint(Graphics g, PictureViewModel viewModel, bool isInteractive)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (viewModel == null || viewModel.Rectangles == null || !viewModel.Rectangles.Any())
            {
                return;
            }

            foreach (var item in viewModel.Rectangles)
            {
                var r = item.Rectangle;
                if (r.Width <= 0 || r.Height <= 0) continue;

                using (var brush = new SolidBrush(item.FillColor))
                using (var pen = new Pen(item.BorderColor, BorderThickness) { LineJoin = LineJoin.Round })
                {
                    DrawShape(g, brush, pen, r, item.ShapeType);
                }
            }

            if (isInteractive && viewModel.SelectedRectangle != null)
            {
                using (var selPen = new Pen(Color.FromArgb(37, 99, 235), 1.5f) { DashStyle = DashStyle.Dash })
                {
                    var r = viewModel.SelectedRectangle.Rectangle;
                    g.DrawRectangle(selPen, r.X - 3, r.Y - 3, r.Width + 6, r.Height + 6);
                }

                using (var markerPen = new Pen(Color.FromArgb(37, 99, 235), 2))
                {
                    foreach (var marker in viewModel.Markers)
                    {
                        g.FillRectangle(Brushes.White, marker.Rectangle);
                        g.DrawRectangle(markerPen, marker.Rectangle);
                    }
                }
            }
        }

        private void DrawShape(Graphics g, Brush brush, Pen pen, Rectangle r, ShapeType type)
        {
            switch (type)
            {
                case ShapeType.Ellipse:
                    g.FillEllipse(brush, r);
                    if (BorderThickness > 0) g.DrawEllipse(pen, r);
                    break;

                case ShapeType.Triangle:
                    var tri = new[]
                    {
                        new Point(r.Left + r.Width / 2, r.Top),
                        new Point(r.Right, r.Bottom),
                        new Point(r.Left, r.Bottom)
                    };
                    g.FillPolygon(brush, tri);
                    if (BorderThickness > 0) g.DrawPolygon(pen, tri);
                    break;

                case ShapeType.Diamond:
                    var dia = new[]
                    {
                        new Point(r.Left + r.Width / 2, r.Top),
                        new Point(r.Right, r.Top + r.Height / 2),
                        new Point(r.Left + r.Width / 2, r.Bottom),
                        new Point(r.Left, r.Top + r.Height / 2)
                    };
                    g.FillPolygon(brush, dia);
                    if (BorderThickness > 0) g.DrawPolygon(pen, dia);
                    break;

                case ShapeType.Trapezoid:
                    int inset = r.Width / 5;
                    var trap = new[]
                    {
                        new Point(r.Left + inset, r.Top),
                        new Point(r.Right - inset, r.Top),
                        new Point(r.Right, r.Bottom),
                        new Point(r.Left, r.Bottom)
                    };
                    g.FillPolygon(brush, trap);
                    if (BorderThickness > 0) g.DrawPolygon(pen, trap);
                    break;

                case ShapeType.Star:
                    var star = CreateStarPoints(r);
                    g.FillPolygon(brush, star);
                    if (BorderThickness > 0) g.DrawPolygon(pen, star);
                    break;

                default:
                    g.FillRectangle(brush, r);
                    if (BorderThickness > 0) g.DrawRectangle(pen, r);
                    break;
            }
        }

        private PointF[] CreateStarPoints(Rectangle r)
        {
            PointF[] pts = new PointF[10];
            float cx = r.Left + r.Width / 2f;
            float cy = r.Top + r.Height / 2f;
            float rxOuter = r.Width / 2f;
            float ryOuter = r.Height / 2f;
            float rxInner = rxOuter * 0.42f;
            float ryInner = ryOuter * 0.42f;

            double angle = -Math.PI / 2.0;
            double step = Math.PI / 5.0;

            for (int i = 0; i < 10; i++)
            {
                float rx = (i % 2 == 0) ? rxOuter : rxInner;
                float ry = (i % 2 == 0) ? ryOuter : ryInner;
                pts[i] = new PointF(
                    cx + (float)(Math.Cos(angle) * rx),
                    cy + (float)(Math.Sin(angle) * ry)
                );
                angle += step;
            }
            return pts;
        }
    }
}

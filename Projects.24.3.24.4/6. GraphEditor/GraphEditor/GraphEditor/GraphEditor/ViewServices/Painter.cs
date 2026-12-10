using GraphEditor.ViewModels;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphEditor.ViewServices
{
    internal class Painter
    {
        public void Paint(Graphics g, PictureViewModel viewModel, bool isInteractive)
        {
            if (viewModel == null || viewModel.Rectangles == null || !viewModel.Rectangles.Any())
            {
                return;
            }

            Pen pen;
            foreach (var rectangle in viewModel.Rectangles)
            {
                pen = new Pen(rectangle.BorderColor, 3);
                var brush = new SolidBrush(rectangle.FillColor);

                g.FillRectangle(brush, rectangle.Rectangle);
                g.DrawRectangle(pen, rectangle.Rectangle);
            }

            if (isInteractive)
            {
                pen = Pens.Black;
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

        public void Paint(Graphics g, PictureViewModel viewModel, bool isInteractive, bool showGrid, Rectangle bounds)
        {
            if (isInteractive && showGrid)
            {
                using (var gridPen = new Pen(Color.FromArgb(220, 220, 220), 1))
                {
                    const int step = 20;
                    for (int x = 0; x < bounds.Width; x += step)
                    {
                        g.DrawLine(gridPen, x, 0, x, bounds.Height);
                    }
                    for (int y = 0; y < bounds.Height; y += step)
                    {
                        g.DrawLine(gridPen, 0, y, bounds.Width, y);
                    }
                }
            }

            Paint(g, viewModel, isInteractive);
        }
    }
}

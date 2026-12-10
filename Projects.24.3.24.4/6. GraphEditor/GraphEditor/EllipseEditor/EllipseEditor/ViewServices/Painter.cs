using System.Drawing;
using System.Drawing.Drawing2D;
using EllipseEditor.Business.Models;

namespace EllipseEditor.ViewServices
{

    public class Painter
    {
        public void Paint(Graphics g, PictureModel picture, ShapeModel selected)
        {
            Paint(g, picture, selected, false, 0, 0);
        }

        public void Paint(Graphics g, PictureModel picture, ShapeModel selected, bool showGrid, int width, int height)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            if (showGrid && width > 0 && height > 0)
            {
                using (var gridPen = new Pen(Color.FromArgb(230, 230, 230), 1f))
                {
                    const int step = 20;
                    for (int x = 0; x < width; x += step)
                    {
                        g.DrawLine(gridPen, x, 0, x, height);
                    }
                    for (int y = 0; y < height; y += step)
                    {
                        g.DrawLine(gridPen, 0, y, width, y);
                    }
                }
            }

            foreach (var shape in picture.Shapes)
            {
                var ellipse = shape as EllipseModel;
                if (ellipse == null) continue;

                using (var brush = new SolidBrush(ellipse.FillColor))
                {
                    g.FillEllipse(brush, ellipse.X, ellipse.Y, ellipse.Width, ellipse.Height);
                }
                using (var pen = new Pen(Color.Black, 1f))
                {
                    g.DrawEllipse(pen, ellipse.X, ellipse.Y, ellipse.Width, ellipse.Height);
                }

                if (ReferenceEquals(shape, selected))
                {
                    using (var pen = new Pen(Color.Red, 2f) { DashStyle = DashStyle.Dash })
                    {
                        g.DrawRectangle(pen, shape.X, shape.Y, shape.Width, shape.Height);
                    }
                }
            }
        }
    }
}

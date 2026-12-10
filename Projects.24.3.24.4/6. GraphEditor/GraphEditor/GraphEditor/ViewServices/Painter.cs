using GraphEditor.Business.Models;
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

                switch (rectangle.ShapeType)
                {
                    case ShapeType.Rectangle:
                        g.FillRectangle(brush, rectangle.Rectangle);
                        g.DrawRectangle(pen, rectangle.Rectangle);
                        break;

                    case ShapeType.Ellipse:
                        g.FillEllipse(brush, rectangle.Rectangle);
                        g.DrawEllipse(pen, rectangle.Rectangle);
                        break;

                    default:
                        var points = ShapeGeometry.GetPolygon(rectangle.ShapeType, rectangle.Rectangle);
                        g.FillPolygon(brush, points);
                        g.DrawPolygon(pen, points);
                        break;
                }
            }

            if (isInteractive && viewModel.SelectedRectangle != null)
            {
                // Рамка выделения показывает прямоугольник, в который вписана фигура
                using (var framePen = new Pen(Color.Gray) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
                {
                    g.DrawRectangle(framePen, viewModel.SelectedRectangle.Rectangle);
                }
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
    }
}

using Drawing.Models;
using Drawing.ViewServices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Drawing.Services
{
    internal class PictureBuilder
    {
        public RectangleModel SourceBounds { get; } = new RectangleModel
        {
            X = -5,
            Y = -1,
            Width = 19,
            Height = 12,
        };

        public void DrawHarbor(Painter painter)
        {
            using (var outline = new Pen(Color.MidnightBlue, 2))
            using (var beam = new Pen(Color.Gold, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
            using (var roof = new System.Drawing.Drawing2D.HatchBrush(System.Drawing.Drawing2D.HatchStyle.ForwardDiagonal, Color.Maroon, Color.IndianRed))
            {
                painter.DrawRectangle(null, Brushes.LightSkyBlue, Area(-5, -1, 19, 12));
                painter.DrawEllipse(outline, Brushes.Gold, Area(8, 7, 3, 3));
                painter.DrawRectangle(null, Brushes.SteelBlue, Area(-5, -1, 19, 5));
                painter.DrawPolygon(outline, Brushes.SeaGreen, new[] { Point(-5, 1), Point(-3, 4), Point(3, 4), Point(6, 1) });
                painter.DrawRectangle(outline, Brushes.Ivory, Area(-2, 3, 2.5, 5));
                painter.DrawRectangle(outline, Brushes.IndianRed, Area(-2, 5, 2.5, 1));
                painter.DrawRectangle(outline, Brushes.Gold, Area(-1.7, 7, 1.9, 1));
                painter.DrawPolygon(outline, roof, new[] { Point(-2.5, 8), Point(-0.75, 9.5), Point(1, 8) });
                painter.DrawPolygon(outline, Brushes.SaddleBrown, new[] { Point(7, 0.5), Point(6, 2), Point(12, 2), Point(11, 0.5) });
                painter.DrawPolygon(outline, Brushes.WhiteSmoke, new[] { Point(9, 2), Point(9, 5.5), Point(11.5, 2) });
                painter.DrawPie(outline, Brushes.SeaGreen, Area(1, 0, 2, 2), 180, 180);
                painter.DrawPolygon(beam, null, new[] { Point(0.5, 7.6), Point(7.5, 6.5), Point(7.5, 8.7) });
            }
        }

        private static RectangleModel Area(double x, double y, double width, double height)
        {
            return new RectangleModel { X = x, Y = y, Width = width, Height = height };
        }

        private static PointModel Point(double x, double y)
        {
            return new PointModel { X = x, Y = y };
        }

        public void DrawPicture(Painter painter)
        {
            var mainPen = new Pen(Color.Black, 3);
            var wheelBrush = Brushes.LightGray;

            var rect = new RectangleModel { X = -1, Y = 0, Width = 2, Height = 2, };
            painter.DrawEllipse(mainPen, wheelBrush, rect);

            rect.X = 2;
            painter.DrawEllipse(mainPen, wheelBrush, rect);

            rect.X = 5;
            painter.DrawEllipse(mainPen, wheelBrush, rect);

            rect.X = 8;
            painter.DrawEllipse(mainPen, wheelBrush, rect);

            var bodyBrush = Brushes.DarkGray;

            rect = new RectangleModel { X = 0, Y = 2, Width = 12, Height = 4, };
            painter.DrawRectangle(mainPen, bodyBrush, rect);

            rect = new RectangleModel { X = -4, Y = 2, Width = 4, Height = 8, };
            painter.DrawRectangle(mainPen, bodyBrush, rect);

            var windowBrush = Brushes.LightSkyBlue;

            rect = new RectangleModel { X = -2, Y = 6, Width = 1.5, Height = 3, };
            painter.DrawRectangle(mainPen, windowBrush, rect);

            rect = new RectangleModel { X = 11, Y = 2, Width = 2, Height = 4, };
            painter.DrawPie(mainPen, bodyBrush, rect, 270, 180);

            var sweeperBrush = Brushes.Red;
            var sweeperPoints = new[]
            {
                new PointModel { X = 11, Y = 2, },
                new PointModel { X = 12, Y = 2, },
                new PointModel { X = 13, Y = 0.5, },
                new PointModel { X = 11, Y = 0.5, },
            };

            painter.DrawPolygon(mainPen, sweeperBrush, sweeperPoints);

            var pipePoints = new[]
            {
                new PointModel { X = 8.5, Y = 9, },
                new PointModel { X = 10.5, Y = 9, },
                new PointModel { X = 10, Y = 6, },
                new PointModel { X = 9, Y = 6, },
            };

            painter.DrawPolygon(mainPen, bodyBrush, pipePoints);
        }
    }
}

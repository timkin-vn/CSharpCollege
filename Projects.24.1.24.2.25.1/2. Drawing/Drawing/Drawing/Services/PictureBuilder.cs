using Drawing.Models;
using System.Drawing;

namespace Drawing.Services
{
    internal class PictureBuilder
    {
        public RectangleModel SourceBounds { get; } = new RectangleModel
        {
            X = -10,
            Y = -1,
            Width = 20,
            Height = 14,
        };

        public void DrawPicture(Painter painter)
        {
            var outlinePen = new Pen(Color.FromArgb(15, 23, 42), 2.5f);

            // 1. Звезды на фоне
            double[,] stars =
            {
                { -8.5, 11.0, 0.22 }, { -6.2, 5.2, 0.16 }, { -4.8, 11.8, 0.25 },
                { -3.5, 2.5, 0.18 },  { 3.8, 11.5, 0.22 },  { 4.5, 4.0, 0.16 },
                { 7.8, 2.2, 0.24 },   { 8.8, 7.0, 0.18 },   { -7.5, 1.2, 0.20 },
                { 6.2, 6.2, 0.15 },   { -4.2, 7.8, 0.16 },  { 3.2, 7.5, 0.20 }
            };

            for (int i = 0; i < stars.GetLength(0); i++)
            {
                var brush = i % 2 == 0 ? Brushes.White : Brushes.LightSkyBlue;
                double size = stars[i, 2];
                painter.DrawEllipse(brush, null, new RectangleModel
                {
                    X = stars[i, 0],
                    Y = stars[i, 1],
                    Width = size,
                    Height = size
                });
            }

            // 2. Планета с кольцом слева
            var planetBrush = new SolidBrush(Color.FromArgb(139, 92, 246));
            var ringPen = new Pen(Color.FromArgb(196, 181, 253), 3f);

            painter.DrawEllipse(planetBrush, null, new RectangleModel { X = -8.2, Y = 7.8, Width = 2.6, Height = 2.6 });
            painter.DrawEllipse(null, ringPen, new RectangleModel { X = -9.0, Y = 8.6, Width = 4.2, Height = 1.0 });

            // 3. Луна с кратерами справа
            var moonBrush = new SolidBrush(Color.FromArgb(226, 232, 240));
            var craterBrush = new SolidBrush(Color.FromArgb(148, 163, 184));

            painter.DrawEllipse(moonBrush, null, new RectangleModel { X = 6.0, Y = 8.8, Width = 2.4, Height = 2.4 });
            painter.DrawEllipse(craterBrush, null, new RectangleModel { X = 6.5, Y = 10.1, Width = 0.5, Height = 0.5 });
            painter.DrawEllipse(craterBrush, null, new RectangleModel { X = 7.3, Y = 9.4, Width = 0.65, Height = 0.65 });
            painter.DrawEllipse(craterBrush, null, new RectangleModel { X = 6.6, Y = 9.2, Width = 0.35, Height = 0.35 });

            // 4. Реактивное пламя из сопла
            var outerFlameBrush = new SolidBrush(Color.FromArgb(249, 115, 22));
            var innerFlameBrush = new SolidBrush(Color.FromArgb(250, 204, 21));

            var outerFlame = new[]
            {
                new PointModel { X = -0.9, Y = 2.3 },
                new PointModel { X = 0.9, Y = 2.3 },
                new PointModel { X = 0.0, Y = -0.3 }
            };
            painter.DrawPolygon(outerFlameBrush, null, outerFlame);

            var innerFlame = new[]
            {
                new PointModel { X = -0.5, Y = 2.3 },
                new PointModel { X = 0.5, Y = 2.3 },
                new PointModel { X = 0.0, Y = 0.7 }
            };
            painter.DrawPolygon(innerFlameBrush, null, innerFlame);

            // 5. Сопло двигателя
            var nozzleBrush = new SolidBrush(Color.FromArgb(51, 65, 85));
            var nozzlePoints = new[]
            {
                new PointModel { X = -0.7, Y = 2.9 },
                new PointModel { X = 0.7, Y = 2.9 },
                new PointModel { X = 1.0, Y = 2.2 },
                new PointModel { X = -1.0, Y = 2.2 },
            };
            painter.DrawPolygon(nozzleBrush, outlinePen, nozzlePoints);

            // 6. Боковые крылья (стабилизаторы)
            var redBrush = new SolidBrush(Color.FromArgb(220, 38, 38));
            var leftWing = new[]
            {
                new PointModel { X = -1.2, Y = 5.5 },
                new PointModel { X = -2.5, Y = 2.7 },
                new PointModel { X = -1.2, Y = 3.1 },
            };
            painter.DrawPolygon(redBrush, outlinePen, leftWing);

            var rightWing = new[]
            {
                new PointModel { X = 1.2, Y = 5.5 },
                new PointModel { X = 2.5, Y = 2.7 },
                new PointModel { X = 1.2, Y = 3.1 },
            };
            painter.DrawPolygon(redBrush, outlinePen, rightWing);

            // 7. Основной корпус ракеты
            var hullBrush = new SolidBrush(Color.FromArgb(248, 250, 252));
            painter.DrawRectangle(hullBrush, outlinePen, new RectangleModel
            {
                X = -1.2,
                Y = 2.9,
                Width = 2.4,
                Height = 6.2
            });

            // Красная полоса внизу корпуса
            painter.DrawRectangle(redBrush, outlinePen, new RectangleModel
            {
                X = -1.2,
                Y = 2.9,
                Width = 2.4,
                Height = 0.8
            });

            // 8. Носовой обтекатель
            var nosePoints = new[]
            {
                new PointModel { X = -1.2, Y = 9.1 },
                new PointModel { X = 1.2, Y = 9.1 },
                new PointModel { X = 0.0, Y = 11.9 },
            };
            painter.DrawPolygon(redBrush, outlinePen, nosePoints);

            // 9. Два круглых иллюминатора
            var frameBrush = new SolidBrush(Color.FromArgb(71, 85, 105));
            var glassBrush = new SolidBrush(Color.FromArgb(56, 189, 248));

            for (int i = 0; i < 2; i++)
            {
                double wy = 6.9 - i * 1.9;
                painter.DrawEllipse(frameBrush, outlinePen, new RectangleModel
                {
                    X = -0.65,
                    Y = wy,
                    Width = 1.3,
                    Height = 1.3
                });
                painter.DrawEllipse(glassBrush, null, new RectangleModel
                {
                    X = -0.45,
                    Y = wy + 0.2,
                    Width = 0.9,
                    Height = 0.9
                });
            }
        }
    }
}

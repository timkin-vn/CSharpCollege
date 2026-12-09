using DrawingApp.Models;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace DrawingApp.Services
{
    /// <summary>
    /// Строит рисунки. Координаты виртуальные: сцена 900 x 600, ось Y направлена вверх,
    /// у прямоугольника X, Y — левый верхний угол.
    /// </summary>
    public class PictureBuilder
    {
        public RectangleModel SourceBounds { get; } = new RectangleModel
        {
            X = 0,
            Y = 600,
            Width = 900,
            Height = 600
        };

        private readonly Pen _outlinePen = new Pen(Color.FromArgb(40, 40, 40), 2);

        /// <summary>
        /// Все рисунки по порядку. Каждый вызов создаёт фигуры заново, поэтому так можно сбросить перемещения.
        /// </summary>
        public List<SceneModel> CreateScenes()
        {
            return new List<SceneModel>
            {
                CreateHouseScene(),
                CreateSnowmanScene(),
                CreateCarScene(),
                CreateChristmasTreeScene(),
                CreateRocketScene(),
                CreateSailboatScene(),
            };
        }

        public List<ShapeModel> CreateSceneObjects() => CreateHouseScene().Shapes;

        private SceneModel CreateHouseScene()
        {
            var scene = new SceneModel { Name = "Домик", BackColor = Color.FromArgb(200, 230, 255) };
            var shapes = scene.Shapes;
            var roofPen = new Pen(Color.FromArgb(90, 40, 40), 2);

            // Газон
            shapes.Add(Fixed(Rect(0, 170, 900, 170, Color.FromArgb(160, 210, 120), null)));

            // Солнце
            shapes.Add(Ellipse(60, 550, 80, 80, Color.FromArgb(255, 210, 70)));

            // Облака
            shapes.Add(Ellipse(170, 520, 70, 45, Color.White));
            shapes.Add(Ellipse(210, 540, 90, 55, Color.White));

            // Труба
            shapes.Add(Rect(469, 475, 35, 65, Color.FromArgb(160, 110, 90)));

            // Стены дома
            shapes.Add(Rect(280, 380, 270, 210, Color.FromArgb(242, 220, 180)));

            // Крыша
            shapes.Add(Polygon(Color.FromArgb(170, 70, 60), roofPen, 260, 380, 415, 490, 570, 380));

            // Дверь
            shapes.Add(Rect(385, 285, 60, 115, Color.FromArgb(120, 75, 40)));

            // Окна
            shapes.Add(Rect(310, 320, 55, 55, Color.FromArgb(170, 220, 245)));
            shapes.Add(Rect(465, 320, 55, 55, Color.FromArgb(170, 220, 245)));

            // Забор
            for (int x = 600; x < 860; x += 40)
            {
                shapes.Add(Polygon(Color.FromArgb(205, 160, 105), _outlinePen, x, 170, x + 25, 170, x + 25, 255, x + 12.5, 275, x, 255));
            }

            return scene;
        }

        private SceneModel CreateSnowmanScene()
        {
            var scene = new SceneModel { Name = "Снеговик", BackColor = Color.FromArgb(40, 55, 100) };
            var shapes = scene.Shapes;

            // Сугробы
            shapes.Add(Fixed(Rect(0, 160, 900, 160, Color.FromArgb(235, 240, 250), null)));
            shapes.Add(Fixed(Ellipse(-60, 210, 360, 110, Color.FromArgb(235, 240, 250), null)));
            shapes.Add(Fixed(Ellipse(560, 200, 420, 100, Color.FromArgb(235, 240, 250), null)));

            // Луна и снежинки
            shapes.Add(Ellipse(740, 560, 90, 90, Color.FromArgb(250, 245, 200)));
            var random = new Random(7);
            for (int i = 0; i < 30; i++)
            {
                shapes.Add(Fixed(Ellipse(random.Next(0, 890), random.Next(220, 600), 7, 7, Color.White, null)));
            }

            // Три кома
            var snowColor = Color.FromArgb(250, 252, 255);
            shapes.Add(Ellipse(330, 260, 220, 200, snowColor));
            shapes.Add(Ellipse(360, 395, 160, 150, snowColor));
            shapes.Add(Ellipse(385, 500, 110, 110, snowColor));

            // Пуговицы
            shapes.Add(Ellipse(432, 360, 16, 16, Color.Black));
            shapes.Add(Ellipse(432, 320, 16, 16, Color.Black));
            shapes.Add(Ellipse(432, 280, 16, 16, Color.Black));

            // Глаза и нос-морковка
            shapes.Add(Ellipse(412, 470, 12, 12, Color.Black));
            shapes.Add(Ellipse(454, 470, 12, 12, Color.Black));
            shapes.Add(Polygon(Color.FromArgb(240, 130, 30), _outlinePen, 437, 452, 437, 438, 500, 441));

            // Ведро на голове
            shapes.Add(Polygon(Color.FromArgb(120, 130, 150), _outlinePen, 395, 500, 485, 500, 470, 560, 410, 560));

            // Руки-ветки
            var branch = Color.FromArgb(110, 70, 40);
            shapes.Add(Polygon(branch, null, 360, 340, 365, 330, 270, 410, 263, 404));
            shapes.Add(Polygon(branch, null, 520, 330, 525, 340, 615, 410, 622, 402));

            // Шарф
            shapes.Add(Polygon(Color.FromArgb(200, 40, 50), _outlinePen, 380, 405, 500, 405, 500, 390, 380, 390));
            shapes.Add(Polygon(Color.FromArgb(200, 40, 50), _outlinePen, 470, 395, 495, 395, 500, 330, 478, 330));

            return scene;
        }

        private SceneModel CreateCarScene()
        {
            var scene = new SceneModel { Name = "Машина", BackColor = Color.FromArgb(180, 220, 250) };
            var shapes = scene.Shapes;

            // Трава, дорога и разметка
            shapes.Add(Fixed(Rect(0, 230, 900, 230, Color.FromArgb(140, 200, 110), null)));
            shapes.Add(Fixed(Rect(0, 160, 900, 120, Color.FromArgb(90, 90, 95), null)));
            for (int x = 20; x < 900; x += 120)
            {
                shapes.Add(Fixed(Rect(x, 104, 60, 8, Color.White, null)));
            }

            // Солнце и облако
            shapes.Add(Ellipse(720, 560, 100, 100, Color.FromArgb(255, 215, 80)));
            shapes.Add(Ellipse(120, 540, 140, 60, Color.White));
            shapes.Add(Ellipse(190, 560, 110, 70, Color.White));

            // Дерево
            shapes.Add(Rect(95, 330, 30, 100, Color.FromArgb(120, 80, 45)));
            shapes.Add(Ellipse(40, 450, 140, 140, Color.FromArgb(60, 150, 70)));

            // Кузов и кабина
            var bodyColor = Color.FromArgb(220, 50, 50);
            shapes.Add(Polygon(bodyColor, _outlinePen, 280, 150, 660, 150, 660, 215, 620, 235, 280, 235));
            shapes.Add(Polygon(bodyColor, _outlinePen, 340, 235, 380, 310, 540, 310, 590, 235));

            // Окна
            var glass = Color.FromArgb(170, 220, 245);
            shapes.Add(Polygon(glass, _outlinePen, 360, 240, 390, 298, 455, 298, 455, 240));
            shapes.Add(Polygon(glass, _outlinePen, 470, 240, 470, 298, 532, 298, 568, 240));

            // Фары
            shapes.Add(Ellipse(640, 210, 22, 18, Color.FromArgb(255, 240, 150)));
            shapes.Add(Rect(275, 210, 12, 22, Color.FromArgb(255, 120, 60)));

            // Колёса с дисками
            shapes.Add(Ellipse(320, 180, 80, 80, Color.FromArgb(35, 35, 35)));
            shapes.Add(Ellipse(340, 160, 40, 40, Color.Silver));
            shapes.Add(Ellipse(540, 180, 80, 80, Color.FromArgb(35, 35, 35)));
            shapes.Add(Ellipse(560, 160, 40, 40, Color.Silver));

            return scene;
        }

        private SceneModel CreateChristmasTreeScene()
        {
            var scene = new SceneModel { Name = "Ёлка", BackColor = Color.FromArgb(25, 35, 70) };
            var shapes = scene.Shapes;

            // Снег
            shapes.Add(Fixed(Rect(0, 140, 900, 140, Color.FromArgb(235, 240, 250), null)));

            // Звёзды на небе (позади ёлки)
            var random = new Random(3);
            for (int i = 0; i < 25; i++)
            {
                shapes.Add(Fixed(Star(random.Next(10, 890), random.Next(330, 590), 7, 3, 5, Color.FromArgb(255, 250, 200))));
            }
            // Ствол и три яруса
            shapes.Add(Rect(425, 175, 50, 60, Color.FromArgb(110, 70, 40)));
            var green = Color.FromArgb(30, 120, 60);
            shapes.Add(Polygon(green, _outlinePen, 270, 175, 630, 175, 450, 330));
            shapes.Add(Polygon(green, _outlinePen, 305, 280, 595, 280, 450, 420));
            shapes.Add(Polygon(green, _outlinePen, 345, 385, 555, 385, 450, 500));

            // Звезда на верхушке
            shapes.Add(Star(450, 515, 38, 16, 5, Color.Gold));

            // Шары
            var colors = new[] { Color.Red, Color.Gold, Color.DeepSkyBlue, Color.HotPink, Color.Orange, Color.White };
            var balls = new[] { 340, 200, 420, 230, 520, 205, 380, 300, 490, 310, 450, 255, 405, 390, 500, 395, 445, 455 };
            for (int i = 0; i < balls.Length; i += 2)
            {
                shapes.Add(Ellipse(balls[i] - 13, balls[i + 1] + 13, 26, 26, colors[i / 2 % colors.Length]));
            }

            // Подарки
            shapes.Add(Rect(220, 165, 90, 70, Color.FromArgb(200, 40, 60)));
            shapes.Add(Rect(258, 165, 14, 70, Color.Gold));
            shapes.Add(Rect(600, 150, 80, 90, Color.FromArgb(50, 110, 200)));
            shapes.Add(Rect(600, 112, 80, 14, Color.White));


            return scene;
        }

        private SceneModel CreateRocketScene()
        {
            var scene = new SceneModel { Name = "Ракета", BackColor = Color.FromArgb(10, 10, 35) };
            var shapes = scene.Shapes;

            // Звёзды
            var random = new Random(11);
            for (int i = 0; i < 60; i++)
            {
                int size = random.Next(3, 7);
                shapes.Add(Fixed(Ellipse(random.Next(0, 895), random.Next(5, 600), size, size, Color.White, null)));
            }

            // Планета с кольцом и Луна
            shapes.Add(Ellipse(620, 300, 230, 70, Color.FromArgb(230, 190, 120)));
            shapes.Add(Ellipse(670, 360, 130, 130, Color.FromArgb(210, 120, 70)));
            shapes.Add(Ellipse(60, 560, 110, 110, Color.FromArgb(220, 220, 210)));
            shapes.Add(Ellipse(85, 530, 25, 25, Color.FromArgb(180, 180, 170)));
            shapes.Add(Ellipse(125, 500, 18, 18, Color.FromArgb(180, 180, 170)));

            // Пламя
            shapes.Add(Polygon(Color.FromArgb(255, 120, 30), null, 360, 175, 440, 175, 400, 60));
            shapes.Add(Polygon(Color.FromArgb(255, 220, 80), null, 375, 175, 425, 175, 400, 100));

            // Корпус, нос и крылья
            shapes.Add(Rect(350, 430, 100, 255, Color.FromArgb(235, 235, 240)));
            shapes.Add(Polygon(Color.FromArgb(220, 50, 50), _outlinePen, 350, 430, 450, 430, 400, 530));
            shapes.Add(Polygon(Color.FromArgb(220, 50, 50), _outlinePen, 350, 260, 350, 175, 290, 150, 300, 220));
            shapes.Add(Polygon(Color.FromArgb(220, 50, 50), _outlinePen, 450, 260, 450, 175, 510, 150, 500, 220));

            // Иллюминатор
            shapes.Add(Ellipse(370, 390, 60, 60, Color.FromArgb(120, 180, 230)));

            return scene;
        }

        private SceneModel CreateSailboatScene()
        {
            var scene = new SceneModel { Name = "Кораблик", BackColor = Color.FromArgb(150, 210, 245) };
            var shapes = scene.Shapes;

            // Море и волны
            shapes.Add(Fixed(Rect(0, 220, 900, 220, Color.FromArgb(40, 110, 180), null)));
            for (int x = -20; x < 900; x += 90)
            {
                shapes.Add(Fixed(Ellipse(x, 238, 100, 36, Color.FromArgb(40, 110, 180), null)));
            }

            // Солнце и облака
            shapes.Add(Ellipse(80, 560, 110, 110, Color.FromArgb(255, 205, 60)));
            shapes.Add(Ellipse(560, 540, 150, 60, Color.White));
            shapes.Add(Ellipse(640, 565, 120, 70, Color.White));

            // Чайки
            shapes.Add(Polygon(Color.FromArgb(60, 60, 60), null, 250, 470, 275, 485, 300, 470, 275, 478));
            shapes.Add(Polygon(Color.FromArgb(60, 60, 60), null, 320, 500, 340, 512, 360, 500, 340, 506));

            // Корпус, мачта, паруса и флажок
            shapes.Add(Polygon(Color.FromArgb(140, 80, 40), _outlinePen, 300, 250, 640, 250, 580, 170, 360, 170));
            shapes.Add(Rect(462, 520, 12, 270, Color.FromArgb(110, 70, 40)));
            shapes.Add(Polygon(Color.White, _outlinePen, 456, 500, 456, 270, 320, 270));
            shapes.Add(Polygon(Color.FromArgb(250, 240, 220), _outlinePen, 480, 470, 480, 270, 600, 270));
            shapes.Add(Polygon(Color.Red, _outlinePen, 474, 520, 474, 490, 520, 505));

            // Иллюминаторы
            shapes.Add(Ellipse(400, 228, 24, 24, Color.FromArgb(220, 240, 255)));
            shapes.Add(Ellipse(458, 228, 24, 24, Color.FromArgb(220, 240, 255)));
            shapes.Add(Ellipse(516, 228, 24, 24, Color.FromArgb(220, 240, 255)));

            return scene;
        }

        private ShapeModel Rect(double x, double y, double width, double height, Color color) =>
            Rect(x, y, width, height, color, _outlinePen);

        private ShapeModel Rect(double x, double y, double width, double height, Color color, Pen pen) =>
            new ShapeModel
            {
                Type = ShapeType.Rectangle,
                Bounds = new RectangleModel { X = x, Y = y, Width = width, Height = height },
                StrokePen = pen,
                FillBrush = new SolidBrush(color)
            };

        private ShapeModel Ellipse(double x, double y, double width, double height, Color color) =>
            Ellipse(x, y, width, height, color, _outlinePen);

        private ShapeModel Ellipse(double x, double y, double width, double height, Color color, Pen pen) =>
            new ShapeModel
            {
                Type = ShapeType.Ellipse,
                Bounds = new RectangleModel { X = x, Y = y, Width = width, Height = height },
                StrokePen = pen,
                FillBrush = new SolidBrush(color)
            };

        /// <summary>
        /// Многоугольник по парам координат: x1, y1, x2, y2, ...
        /// </summary>
        private ShapeModel Polygon(Color color, Pen pen, params double[] coordinates)
        {
            var points = new PointModel[coordinates.Length / 2];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = new PointModel(coordinates[i * 2], coordinates[i * 2 + 1]);
            }

            return new ShapeModel
            {
                Type = ShapeType.Polygon,
                PolygonPoints = points,
                StrokePen = pen,
                FillBrush = new SolidBrush(color)
            };
        }

        /// <summary>
        /// Звезда с центром (cx, cy): вершины по очереди на внешнем и внутреннем радиусе.
        /// </summary>
        private ShapeModel Star(double cx, double cy, double outerRadius, double innerRadius, int rays, Color color)
        {
            var coordinates = new double[rays * 4];
            for (int i = 0; i < rays * 2; i++)
            {
                double radius = i % 2 == 0 ? outerRadius : innerRadius;
                double angle = Math.PI / 2 + i * Math.PI / rays;
                coordinates[i * 2] = cx + radius * Math.Cos(angle);
                coordinates[i * 2 + 1] = cy + radius * Math.Sin(angle);
            }

            return Polygon(color, null, coordinates);
        }

        private static ShapeModel Fixed(ShapeModel shape)
        {
            shape.IsFixed = true;
            return shape;
        }
    }
}

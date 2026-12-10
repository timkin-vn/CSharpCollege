using GraphEditor.Business.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphEditor.ViewServices
{
    /// <summary>
    /// Вершины многоугольных фигур, вписанных в прямоугольник.
    /// </summary>
    internal static class ShapeGeometry
    {
        public static string GetName(ShapeType shapeType)
        {
            switch (shapeType)
            {
                case ShapeType.Rectangle: return "Прямоугольник";
                case ShapeType.Ellipse: return "Эллипс";
                case ShapeType.Triangle: return "Треугольник";
                case ShapeType.RightTriangle: return "Прямоугольный треугольник";
                case ShapeType.Diamond: return "Ромб";
                case ShapeType.Pentagon: return "Пятиугольник";
                case ShapeType.Hexagon: return "Шестиугольник";
                case ShapeType.Star: return "Звезда";
                default: return shapeType.ToString();
            }
        }

        public static Point[] GetPolygon(ShapeType shapeType, Rectangle r)
        {
            switch (shapeType)
            {
                case ShapeType.Triangle:
                    return new[]
                    {
                        new Point(r.Left + r.Width / 2, r.Top),
                        new Point(r.Right, r.Bottom),
                        new Point(r.Left, r.Bottom),
                    };

                case ShapeType.RightTriangle:
                    return new[]
                    {
                        new Point(r.Left, r.Top),
                        new Point(r.Right, r.Bottom),
                        new Point(r.Left, r.Bottom),
                    };

                case ShapeType.Diamond:
                    return new[]
                    {
                        new Point(r.Left + r.Width / 2, r.Top),
                        new Point(r.Right, r.Top + r.Height / 2),
                        new Point(r.Left + r.Width / 2, r.Bottom),
                        new Point(r.Left, r.Top + r.Height / 2),
                    };

                case ShapeType.Hexagon:
                    return new[]
                    {
                        new Point(r.Left + r.Width / 4, r.Top),
                        new Point(r.Right - r.Width / 4, r.Top),
                        new Point(r.Right, r.Top + r.Height / 2),
                        new Point(r.Right - r.Width / 4, r.Bottom),
                        new Point(r.Left + r.Width / 4, r.Bottom),
                        new Point(r.Left, r.Top + r.Height / 2),
                    };

                case ShapeType.Pentagon:
                    return RegularPolygon(r, 5, 1);

                case ShapeType.Star:
                    return RegularPolygon(r, 10, 0.45);

                default:
                    return new[]
                    {
                        new Point(r.Left, r.Top),
                        new Point(r.Right, r.Top),
                        new Point(r.Right, r.Bottom),
                        new Point(r.Left, r.Bottom),
                    };
            }
        }

        /// <summary>
        /// Правильный многоугольник (или звезда, если innerRatio &lt; 1), растянутый на прямоугольник.
        /// Нечётные вершины лежат на внутреннем радиусе, первая вершина — сверху посередине.
        /// </summary>
        private static Point[] RegularPolygon(Rectangle r, int vertexCount, double innerRatio)
        {
            var points = new Point[vertexCount];
            double rx = r.Width / 2.0;
            double ry = r.Height / 2.0;
            double cx = r.Left + rx;
            double cy = r.Top + ry;

            for (int i = 0; i < vertexCount; i++)
            {
                double ratio = i % 2 == 1 ? innerRatio : 1;
                double angle = -Math.PI / 2 + i * 2 * Math.PI / vertexCount;
                points[i] = new Point(
                    (int)Math.Round(cx + rx * ratio * Math.Cos(angle)),
                    (int)Math.Round(cy + ry * ratio * Math.Sin(angle)));
            }

            return points;
        }
    }
}

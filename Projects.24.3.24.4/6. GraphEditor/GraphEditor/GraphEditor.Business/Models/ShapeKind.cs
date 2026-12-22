using System.Collections.Generic;

namespace GraphEditor.Business.Models
{
    /// <summary>Вид фигуры. Все фигуры вписаны в свой прямоугольник Left/Top/Width/Height.</summary>
    public enum ShapeKind
    {
        Rectangle,
        Ellipse,
        Triangle,
        Rhombus,
        Hexagon,
    }

    public static class ShapeGeometry
    {
        /// <summary>Вершины многоугольника, вписанного в прямоугольник (для прямоугольника — 4 угла, для эллипса — null).</summary>
        public static IList<PointModel> GetPolygon(ShapeKind kind, int left, int top, int width, int height)
        {
            var right = left + width;
            var bottom = top + height;
            var midX = left + width / 2;
            var midY = top + height / 2;

            switch (kind)
            {
                case ShapeKind.Ellipse:
                    return null;

                case ShapeKind.Triangle:
                    return new[] { P(midX, top), P(right, bottom), P(left, bottom) };

                case ShapeKind.Rhombus:
                    return new[] { P(midX, top), P(right, midY), P(midX, bottom), P(left, midY) };

                case ShapeKind.Hexagon:
                    var quarter = width / 4;
                    return new[]
                    {
                        P(left + quarter, top), P(right - quarter, top), P(right, midY),
                        P(right - quarter, bottom), P(left + quarter, bottom), P(left, midY),
                    };

                default:
                    return new[] { P(left, top), P(right, top), P(right, bottom), P(left, bottom) };
            }
        }

        /// <summary>Попадает ли точка внутрь фигуры (а не только в её прямоугольник).</summary>
        public static bool Contains(ShapeKind kind, int left, int top, int width, int height, PointModel loc)
        {
            if (width < 0)
            {
                left += width;
                width = -width;
            }

            if (height < 0)
            {
                top += height;
                height = -height;
            }

            if (loc.X < left || loc.X > left + width || loc.Y < top || loc.Y > top + height)
            {
                return false;
            }

            if (kind == ShapeKind.Rectangle)
            {
                return true;
            }

            if (kind == ShapeKind.Ellipse)
            {
                if (width == 0 || height == 0)
                {
                    return true;
                }

                var dx = (loc.X - (left + width / 2.0)) / (width / 2.0);
                var dy = (loc.Y - (top + height / 2.0)) / (height / 2.0);
                return dx * dx + dy * dy <= 1.0;
            }

            // точка внутри многоугольника: считаем пересечения луча вправо со сторонами
            var polygon = GetPolygon(kind, left, top, width, height);
            var inside = false;
            for (int i = 0, j = polygon.Count - 1; i < polygon.Count; j = i++)
            {
                var a = polygon[i];
                var b = polygon[j];
                if ((a.Y > loc.Y) != (b.Y > loc.Y) &&
                    loc.X < (double)(b.X - a.X) * (loc.Y - a.Y) / (b.Y - a.Y) + a.X)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static PointModel P(int x, int y) => new PointModel { X = x, Y = y };
    }
}

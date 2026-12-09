using System.Drawing;

namespace DrawingApp.Models
{
    public enum ShapeType
    {
        Rectangle,
        Ellipse,
        Polygon
    }

    public class ShapeModel
    {
        public ShapeType Type { get; set; }
        public RectangleModel Bounds { get; set; }
        public PointModel[] PolygonPoints { get; set; }

        public Pen StrokePen { get; set; }
        public Brush FillBrush { get; set; }

        /// <summary>
        /// Неподвижная фигура (земля, море, дорога): её нельзя схватить мышью.
        /// </summary>
        public bool IsFixed { get; set; }

        /// <summary>
        /// Проверка попадания клика в область фигуры (в виртуальных координатах).
        /// </summary>
        public bool ContainsPoint(PointModel point)
        {
            if (IsFixed) return false;

            if (Type == ShapeType.Rectangle)
            {
                if (Bounds == null) return false;
                return point.X >= Bounds.Left && point.X <= Bounds.Right &&
                       point.Y <= Bounds.Top && point.Y >= Bounds.Bottom;
            }
            else if (Type == ShapeType.Ellipse)
            {
                if (Bounds == null || Bounds.Width <= 0 || Bounds.Height <= 0) return false;
                double rx = Bounds.Width / 2;
                double ry = Bounds.Height / 2;
                double dx = (point.X - (Bounds.Left + rx)) / rx;
                double dy = (point.Y - (Bounds.Top - ry)) / ry;
                return dx * dx + dy * dy <= 1;
            }
            else if (Type == ShapeType.Polygon && PolygonPoints != null)
            {
                // Луч вправо от точки: нечётное число пересечений сторон — точка внутри
                bool inside = false;
                for (int i = 0, j = PolygonPoints.Length - 1; i < PolygonPoints.Length; j = i++)
                {
                    var a = PolygonPoints[i];
                    var b = PolygonPoints[j];
                    if ((a.Y > point.Y) != (b.Y > point.Y) &&
                        point.X < (b.X - a.X) * (point.Y - a.Y) / (b.Y - a.Y) + a.X)
                    {
                        inside = !inside;
                    }
                }

                return inside;
            }

            return false;
        }

        /// <summary>
        /// Перемещение фигуры на дельту (dx, dy).
        /// </summary>
        public void Move(double dx, double dy)
        {
            if (Bounds != null)
            {
                Bounds.X += dx;
                Bounds.Y += dy;
            }

            if (PolygonPoints != null)
            {
                foreach (var p in PolygonPoints)
                {
                    p.X += dx;
                    p.Y += dy;
                }
            }
        }
    }
}

using System;
using System.Drawing;
using System.Linq;
using EllipseEditor.Business.Models;

namespace EllipseEditor.Business.Services
{

    public class PictureService
    {
        private static readonly Random _random = new Random();
        private int _nextId = 1;

        public EllipseModel AddEllipse(PictureModel picture, int x, int y, int width, int height)
        {
            var ellipse = new EllipseModel
            {
                Id = _nextId++,
                X = x,
                Y = y,
                Width = width,
                Height = height,
                FillColor = Color.CornflowerBlue
            };
            picture.Shapes.Add(ellipse);
            return ellipse;
        }

        public EllipseModel AddRandomEllipse(PictureModel picture, int canvasWidth, int canvasHeight)
        {
            int maxW = Math.Max(60, canvasWidth - 40);
            int maxH = Math.Max(60, canvasHeight - 40);
            int w = _random.Next(40, Math.Min(180, maxW));
            int h = _random.Next(40, Math.Min(180, maxH));
            int x = _random.Next(20, Math.Max(21, canvasWidth - w - 20));
            int y = _random.Next(20, Math.Max(21, canvasHeight - h - 20));

            var ellipse = new EllipseModel
            {
                Id = _nextId++,
                X = x,
                Y = y,
                Width = w,
                Height = h,
                FillColor = Color.FromArgb(_random.Next(50, 240), _random.Next(50, 240), _random.Next(50, 240))
            };
            picture.Shapes.Add(ellipse);
            return ellipse;
        }

        public ShapeModel Duplicate(PictureModel picture, ShapeModel shape)
        {
            if (shape == null) return null;
            var copy = shape.Clone();
            copy.Id = _nextId++;
            copy.X += 20;
            copy.Y += 20;
            picture.Shapes.Add(copy);
            return copy;
        }

        public void MoveUp(PictureModel picture, ShapeModel shape)
        {
            if (shape == null) return;
            int index = picture.Shapes.IndexOf(shape);
            if (index < 0 || index >= picture.Shapes.Count - 1) return;

            var tmp = picture.Shapes[index];
            picture.Shapes[index] = picture.Shapes[index + 1];
            picture.Shapes[index + 1] = tmp;
        }

        public void MoveDown(PictureModel picture, ShapeModel shape)
        {
            if (shape == null) return;
            int index = picture.Shapes.IndexOf(shape);
            if (index <= 0) return;

            var tmp = picture.Shapes[index];
            picture.Shapes[index] = picture.Shapes[index - 1];
            picture.Shapes[index - 1] = tmp;
        }

        public ShapeModel HitTest(PictureModel picture, int x, int y)
        {
            for (int i = picture.Shapes.Count - 1; i >= 0; i--)
            {
                if (picture.Shapes[i].Contains(x, y))
                    return picture.Shapes[i];
            }
            return null;
        }

        public void Move(ShapeModel shape, int dx, int dy)
        {
            if (shape == null) return;
            shape.X += dx;
            shape.Y += dy;
        }

        public void Resize(ShapeModel shape, int newWidth, int newHeight)
        {
            if (shape == null) return;
            if (newWidth < 5) newWidth = 5;
            if (newHeight < 5) newHeight = 5;
            shape.Width = newWidth;
            shape.Height = newHeight;
        }

        public void SetColor(ShapeModel shape, Color color)
        {
            if (shape == null) return;
            shape.FillColor = color;
        }

        public void Remove(PictureModel picture, ShapeModel shape)
        {
            if (shape == null) return;
            picture.Shapes.Remove(shape);
        }

        public void EnsureNextId(PictureModel picture)
        {
            _nextId = picture.Shapes.Any() ? picture.Shapes.Max(s => s.Id) + 1 : 1;
        }
    }
}

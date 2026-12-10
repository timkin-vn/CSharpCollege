using GraphEditor.Business.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphEditor.Business.Services
{
    public class PictureService
    {
        public PictureModel PictureModel { get; private set; } = new PictureModel();

        public static Color DefaultFillColor { get; set; } = Color.Yellow;

        public static Color DefaultBorderColor { get; set; } = Color.Blue;

        public static ShapeType DefaultShapeType { get; set; } = ShapeType.Rectangle;

        public PictureService()
        {
            PictureModel.Rectangles.Add(new RectangleModel { Left = 150, Top = 50, Width = 200, Height = 100, FillColor = Color.LightSkyBlue, });
            var newRectangle = new RectangleModel { Left = 200, Top = 100, Width = 200, Height = 150, ShapeType = ShapeType.Ellipse, };
            PictureModel.Rectangles.Add(newRectangle);
            PictureModel.SelectedRectangle = newRectangle;
            PictureModel.Rectangles.Add(new RectangleModel { Left = 250, Top = 150, Width = 200, Height = 200, FillColor = Color.DarkMagenta, ShapeType = ShapeType.Star, });
        }

        public void CreateRectangleAndSetCreateMode(PointModel loc)
        {
            var newRectangle = new RectangleModel
            {
                Left = loc.X,
                Top = loc.Y,
                Width = 0,
                Height = 0,
                FillColor = DefaultFillColor,
                BorderColor = DefaultBorderColor,
                ShapeType = DefaultShapeType,
            };

            PictureModel.Rectangles.Add(newRectangle);
            PictureModel.SelectedRectangle = newRectangle;
            newRectangle.EditMode = EditMode.Creating;
        }

        public void FindAndSetMoveMode(PointModel loc)
        {
            var selectedRect = PictureModel.Rectangles.LastOrDefault(r => r.IsInside(loc));
            PictureModel.SelectedRectangle = selectedRect;

            if (selectedRect == null)
            {
                return;
            }

            selectedRect.EditMode = EditMode.Moving;
            selectedRect.Dx = loc.X - selectedRect.Left;
            selectedRect.Dy = loc.Y - selectedRect.Top;
        }

        public void SetResizeMode(EditMode mode)
        {
            PictureModel.SelectedRectangle.EditMode = mode;
        }

        public void ResetMode()
        {
            var selectedRect = PictureModel.SelectedRectangle;

            if (selectedRect == null)
            {
                return;
            }

            selectedRect.Normalize();
            selectedRect.EditMode = EditMode.None;
        }

        public void UpdateMovingPoint(PointModel loc)
        {
            var selectedRect = PictureModel.SelectedRectangle;
            if (selectedRect == null)
            {
                return;
            }

            switch (selectedRect.EditMode)
            {
                case EditMode.Creating:
                case EditMode.ResizeBR:
                    MoveRightSide(selectedRect, loc.X);
                    MoveBottomSide(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeR:
                    MoveRightSide(selectedRect, loc.X);
                    break;

                case EditMode.ResizeL:
                    MoveLeftSide(selectedRect, loc.X);
                    break;

                case EditMode.ResizeT:
                    MoveTopSide(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeB:
                    MoveBottomSide(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeTL:
                    MoveLeftSide(selectedRect, loc.X);
                    MoveTopSide(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeTR:
                    MoveRightSide(selectedRect, loc.X);
                    MoveTopSide(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeBL:
                    MoveLeftSide(selectedRect, loc.X);
                    MoveBottomSide(selectedRect, loc.Y);
                    break;

                case EditMode.Moving:
                    selectedRect.Left = loc.X - selectedRect.Dx;
                    selectedRect.Top = loc.Y - selectedRect.Dy;
                    break;
            }
        }

        // При перетаскивании стороны противоположная сторона остаётся на месте.
        // Ширина и высота могут стать отрицательными (фигуру "вывернули"), в ResetMode это исправляет Normalize.
        private static void MoveLeftSide(RectangleModel rect, int x)
        {
            var right = rect.Right;
            rect.Left = x;
            rect.Width = right - x;
        }

        private static void MoveRightSide(RectangleModel rect, int x)
        {
            rect.Width = x - rect.Left;
        }

        private static void MoveTopSide(RectangleModel rect, int y)
        {
            var bottom = rect.Bottom;
            rect.Top = y;
            rect.Height = bottom - y;
        }

        private static void MoveBottomSide(RectangleModel rect, int y)
        {
            rect.Height = y - rect.Top;
        }

        public void SetShapeType(ShapeType shapeType)
        {
            DefaultShapeType = shapeType;
            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.ShapeType = shapeType;
            }
        }

        public void DeleteRectangle()
        {
            if (PictureModel.SelectedRectangle == null)
            {
                return;
            }

            PictureModel.Rectangles.Remove(PictureModel.SelectedRectangle);
            PictureModel.SelectedRectangle = null;
        }

        public void SetFillColor(Color color)
        {
            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.FillColor = color;
            }
        }

        public void MoveForward()
        {
            if (PictureModel.SelectedRectangle == null)
            {
                return;
            }

            var index = PictureModel.Rectangles.IndexOf(PictureModel.SelectedRectangle);
            if (index < 0 || index == PictureModel.Rectangles.Count - 1)
            {
                return;
            }

            var rect = PictureModel.Rectangles[index];
            PictureModel.Rectangles[index] = PictureModel.Rectangles[index + 1];
            PictureModel.Rectangles[index + 1] = rect;
        }

        public void Save(string fileName)
        {
            new FileService().Save(fileName, PictureModel);
        }

        public void Open(string fileName)
        {
            PictureModel = new FileService().Open(fileName);
        }

        public void CreateNewPicture()
        {
            PictureModel.Rectangles.Clear();
            PictureModel.SelectedRectangle = null;
        }
    }
}

using GraphEditor.Business.Models;
using System.Drawing;
using System.Linq;

namespace GraphEditor.Business.Services
{
    public class PictureService
    {
        public PictureModel PictureModel { get; private set; } = new PictureModel();

        public static Color DefaultFillColor { get; set; } = Color.FromArgb(56, 189, 248);

        public static Color DefaultBorderColor { get; set; } = Color.FromArgb(30, 41, 59);

        public static ShapeType CurrentShapeType { get; set; } = ShapeType.Rectangle;

        public PictureService()
        {
            PictureModel.Rectangles.Add(new RectangleModel
            {
                Left = 100,
                Top = 90,
                Width = 200,
                Height = 130,
                ShapeType = ShapeType.Rectangle,
                FillColor = Color.FromArgb(99, 102, 241),
                BorderColor = Color.FromArgb(49, 46, 129)
            });

            var newRectangle = new RectangleModel
            {
                Left = 220,
                Top = 140,
                Width = 170,
                Height = 170,
                ShapeType = ShapeType.Ellipse,
                FillColor = Color.FromArgb(14, 165, 233),
                BorderColor = Color.FromArgb(12, 74, 110)
            };
            PictureModel.Rectangles.Add(newRectangle);
            PictureModel.SelectedRectangle = newRectangle;

            PictureModel.Rectangles.Add(new RectangleModel
            {
                Left = 360,
                Top = 190,
                Width = 190,
                Height = 170,
                ShapeType = ShapeType.Triangle,
                FillColor = Color.FromArgb(244, 63, 94),
                BorderColor = Color.FromArgb(136, 19, 55)
            });
        }

        public void CreateAndSetCreateMode(PointModel loc)
        {
            var newRectangle = new RectangleModel
            {
                Left = loc.X,
                Top = loc.Y,
                Width = 0,
                Height = 0,
                ShapeType = CurrentShapeType,
                FillColor = DefaultFillColor,
                BorderColor = DefaultBorderColor,
            };

            PictureModel.Rectangles.Add(newRectangle);
            PictureModel.SelectedRectangle = newRectangle;
            newRectangle.EditMode = EditMode.Creating;
        }

        public void CreateNewPicture()
        {
            PictureModel.Rectangles.Clear();
            PictureModel.SelectedRectangle = null;
        }

        public void DeleteRectangle()
        {
            if (PictureModel.SelectedRectangle == null) return;

            PictureModel.Rectangles.Remove(PictureModel.SelectedRectangle);
            PictureModel.SelectedRectangle = null;
        }

        public void DuplicateSelected()
        {
            var src = PictureModel.SelectedRectangle;
            if (src == null) return;

            var copy = new RectangleModel
            {
                Left = src.Left + 25,
                Top = src.Top + 25,
                Width = src.Width,
                Height = src.Height,
                ShapeType = src.ShapeType,
                FillColor = src.FillColor,
                BorderColor = src.BorderColor,
                EditMode = EditMode.None
            };

            PictureModel.Rectangles.Add(copy);
            PictureModel.SelectedRectangle = copy;
        }

        public void NudgeSelected(int dx, int dy)
        {
            if (PictureModel.SelectedRectangle == null) return;
            PictureModel.SelectedRectangle.Left += dx;
            PictureModel.SelectedRectangle.Top += dy;
        }

        public void SetShapeType(ShapeType type)
        {
            CurrentShapeType = type;
            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.ShapeType = type;
            }
        }

        public void MoveForward()
        {
            if (PictureModel.SelectedRectangle == null) return;

            var selectedIndex = PictureModel.Rectangles.IndexOf(PictureModel.SelectedRectangle);
            if (selectedIndex < 0 || selectedIndex == PictureModel.Rectangles.Count - 1) return;

            var rect = PictureModel.Rectangles[selectedIndex + 1];
            PictureModel.Rectangles[selectedIndex + 1] = PictureModel.Rectangles[selectedIndex];
            PictureModel.Rectangles[selectedIndex] = rect;
        }

        public void MoveBackward()
        {
            if (PictureModel.SelectedRectangle == null) return;

            var selectedIndex = PictureModel.Rectangles.IndexOf(PictureModel.SelectedRectangle);
            if (selectedIndex <= 0) return;

            var rect = PictureModel.Rectangles[selectedIndex - 1];
            PictureModel.Rectangles[selectedIndex - 1] = PictureModel.Rectangles[selectedIndex];
            PictureModel.Rectangles[selectedIndex] = rect;
        }

        public void Open(string fileName)
        {
            PictureModel = new FileService().Open(fileName);
        }

        public void ResetMode()
        {
            var selectedRect = PictureModel.SelectedRectangle;
            if (selectedRect != null)
            {
                selectedRect.Normalize();
                selectedRect.EditMode = EditMode.None;
            }
        }

        public void Save(string fileName)
        {
            new FileService().Save(fileName, PictureModel);
        }

        public void SelectAndSetMoveMode(PointModel loc)
        {
            var selectedRect = PictureModel.Rectangles.LastOrDefault(r => r.IsInside(loc));
            PictureModel.SelectedRectangle = selectedRect;

            if (selectedRect == null) return;

            selectedRect.EditMode = EditMode.Moving;
            selectedRect.Dx = loc.X - selectedRect.Left;
            selectedRect.Dy = loc.Y - selectedRect.Top;
        }

        public void SetFillColor(Color color)
        {
            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.FillColor = color;
            }
        }

        public void SetBorderColor(Color color)
        {
            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.BorderColor = color;
            }
        }

        public void SetResizeMode(EditMode mode)
        {
            PictureModel.SelectedRectangle.EditMode = mode;
        }

        public void UpdateMovingPoint(PointModel loc)
        {
            var r = PictureModel.SelectedRectangle;
            if (r == null) return;

            int right = r.Right;
            int bottom = r.Bottom;

            switch (r.EditMode)
            {
                case EditMode.Creating:
                case EditMode.ResizeBR:
                    r.Width = loc.X - r.Left;
                    r.Height = loc.Y - r.Top;
                    break;

                case EditMode.ResizeR:
                    r.Width = loc.X - r.Left;
                    break;

                case EditMode.ResizeB:
                    r.Height = loc.Y - r.Top;
                    break;

                case EditMode.ResizeL:
                    r.Left = loc.X;
                    r.Width = right - loc.X;
                    break;

                case EditMode.ResizeT:
                    r.Top = loc.Y;
                    r.Height = bottom - loc.Y;
                    break;

                case EditMode.ResizeTL:
                    r.Left = loc.X;
                    r.Width = right - loc.X;
                    r.Top = loc.Y;
                    r.Height = bottom - loc.Y;
                    break;

                case EditMode.ResizeTR:
                    r.Width = loc.X - r.Left;
                    r.Top = loc.Y;
                    r.Height = bottom - loc.Y;
                    break;

                case EditMode.ResizeBL:
                    r.Left = loc.X;
                    r.Width = right - loc.X;
                    r.Height = loc.Y - r.Top;
                    break;

                case EditMode.Moving:
                    r.Left = loc.X - r.Dx;
                    r.Top = loc.Y - r.Dy;
                    break;
            }
        }
    }
}

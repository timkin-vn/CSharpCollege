using GraphEditor.Business.Models;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace GraphEditor.Business.Services
{
    public class PictureService
    {
        public PictureModel PictureModel { get; private set; } = new PictureModel();

        public static Color DefaultFillColor { get; set; } = Color.Yellow;

        public static Color DefaultBorderColor { get; set; } = Color.Blue;

        /// <summary>Какую фигуру создаёт кнопка «Создать».</summary>
        public static ShapeKind DefaultShapeKind { get; set; } = ShapeKind.Rectangle;

        private bool _frameKeepsSelection;

        private List<RectangleModel> _selectionBeforeFrame = new List<RectangleModel>();

        public PictureService()
        {
            PictureModel.Rectangles.Add(new RectangleModel { Left = 150, Top = 50, Width = 200, Height = 100, FillColor = Color.LightSkyBlue, Kind = ShapeKind.Ellipse });

            var newRectangle = new RectangleModel { Left = 200, Top = 100, Width = 200, Height = 150 };
            PictureModel.Rectangles.Add(newRectangle);
            PictureModel.SelectedRectangle = newRectangle;
            PictureModel.SelectedRectangles.Add(newRectangle);

            PictureModel.Rectangles.Add(new RectangleModel { Left = 250, Top = 150, Width = 200, Height = 200, FillColor = Color.DarkMagenta, Kind = ShapeKind.Triangle });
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
                Kind = DefaultShapeKind,
            };

            PictureModel.Rectangles.Add(newRectangle);

            PictureModel.SelectedRectangles.Clear();
            PictureModel.SelectedRectangles.Add(newRectangle);
            PictureModel.SelectedRectangle = newRectangle;

            newRectangle.EditMode = EditMode.Creating;
        }

        public void FindAndSetMoveMode(PointModel loc, bool ctrlPressed)
        {
            var selectedRect = PictureModel.Rectangles.LastOrDefault(r => r.IsInside(loc));

            if (selectedRect == null)
            {
                // щелчок по пустому месту начинает выделение рамкой
                if (!ctrlPressed)
                {
                    PictureModel.SelectedRectangle = null;
                    PictureModel.SelectedRectangles.Clear();
                }

                PictureModel.SelectionFrame = new RectangleModel
                {
                    Left = loc.X,
                    Top = loc.Y,
                    Width = 0,
                    Height = 0,
                    EditMode = EditMode.Selecting,
                };
                _frameKeepsSelection = ctrlPressed;
                _selectionBeforeFrame = PictureModel.SelectedRectangles.ToList();
                return;
            }

            if (ctrlPressed)
            {
                if (PictureModel.SelectedRectangles.Contains(selectedRect))
                {
                    PictureModel.SelectedRectangles.Remove(selectedRect);
                    PictureModel.SelectedRectangle = PictureModel.SelectedRectangles.LastOrDefault();
                }
                else
                {
                    PictureModel.SelectedRectangles.Add(selectedRect);
                    PictureModel.SelectedRectangle = selectedRect;
                }
            }
            else if (PictureModel.SelectedRectangles.Contains(selectedRect))
            {
                // щелчок по уже выделенной фигуре сохраняет выделение группы, чтобы её можно было перетащить
                PictureModel.SelectedRectangle = selectedRect;
            }
            else
            {
                PictureModel.SelectedRectangles.Clear();
                PictureModel.SelectedRectangles.Add(selectedRect);
                PictureModel.SelectedRectangle = selectedRect;
            }

            foreach (var rect in PictureModel.SelectedRectangles)
            {
                rect.EditMode = EditMode.Moving;
                rect.Dx = loc.X - rect.Left;
                rect.Dy = loc.Y - rect.Top;
            }
        }

        public void SelectAll()
        {
            PictureModel.SelectedRectangles.Clear();

            foreach (var rect in PictureModel.Rectangles)
            {
                PictureModel.SelectedRectangles.Add(rect);
            }

            PictureModel.SelectedRectangle = PictureModel.Rectangles.LastOrDefault();
        }

        public void SetResizeMode(EditMode mode)
        {
            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.EditMode = mode;
            }
        }

        public void ResetMode()
        {
            PictureModel.SelectionFrame = null;

            foreach (var rect in PictureModel.SelectedRectangles)
            {
                rect.Normalize();
                rect.EditMode = EditMode.None;
            }

            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.Normalize();
                PictureModel.SelectedRectangle.EditMode = EditMode.None;
            }
        }

        public void UpdateMovingPoint(PointModel loc)
        {
            if (PictureModel.SelectionFrame != null)
            {
                UpdateSelectionFrame(loc);
                return;
            }

            if (PictureModel.SelectedRectangle == null)
            {
                return;
            }

            // группа двигается целиком; изменение размера маркером относится только к текущей фигуре
            if (PictureModel.SelectedRectangles.Count > 1 && PictureModel.SelectedRectangle.EditMode == EditMode.Moving)
            {
                foreach (var rect in PictureModel.SelectedRectangles)
                {
                    if (rect.EditMode == EditMode.Moving)
                    {
                        rect.Left = loc.X - rect.Dx;
                        rect.Top = loc.Y - rect.Dy;
                    }
                }

                return;
            }

            var selectedRect = PictureModel.SelectedRectangle;

            switch (selectedRect.EditMode)
            {
                case EditMode.Moving:
                    selectedRect.Left = loc.X - selectedRect.Dx;
                    selectedRect.Top = loc.Y - selectedRect.Dy;
                    break;

                case EditMode.Creating:
                case EditMode.ResizeBR:
                    MoveRightEdge(selectedRect, loc.X);
                    MoveBottomEdge(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeR:
                    MoveRightEdge(selectedRect, loc.X);
                    break;

                case EditMode.ResizeB:
                    MoveBottomEdge(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeL:
                    MoveLeftEdge(selectedRect, loc.X);
                    break;

                case EditMode.ResizeT:
                    MoveTopEdge(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeTL:
                    MoveLeftEdge(selectedRect, loc.X);
                    MoveTopEdge(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeTR:
                    MoveRightEdge(selectedRect, loc.X);
                    MoveTopEdge(selectedRect, loc.Y);
                    break;

                case EditMode.ResizeBL:
                    MoveLeftEdge(selectedRect, loc.X);
                    MoveBottomEdge(selectedRect, loc.Y);
                    break;
            }
        }

        // Правая и нижняя стороны двигаются за курсором, левая и верхняя остаются на месте.
        private static void MoveRightEdge(RectangleModel rect, int x)
        {
            rect.Width = x - rect.Left;
        }

        private static void MoveBottomEdge(RectangleModel rect, int y)
        {
            rect.Height = y - rect.Top;
        }

        // Левая и верхняя стороны двигаются за курсором, правая и нижняя остаются на месте.
        private static void MoveLeftEdge(RectangleModel rect, int x)
        {
            var right = rect.Right;
            rect.Left = x;
            rect.Width = right - x;
        }

        private static void MoveTopEdge(RectangleModel rect, int y)
        {
            var bottom = rect.Bottom;
            rect.Top = y;
            rect.Height = bottom - y;
        }

        private void UpdateSelectionFrame(PointModel loc)
        {
            var frame = PictureModel.SelectionFrame;
            frame.Width = loc.X - frame.Left;
            frame.Height = loc.Y - frame.Top;

            var left = System.Math.Min(frame.Left, frame.Right);
            var right = System.Math.Max(frame.Left, frame.Right);
            var top = System.Math.Min(frame.Top, frame.Bottom);
            var bottom = System.Math.Max(frame.Top, frame.Bottom);

            // выделяются фигуры, которые рамка задевает хотя бы частично
            var inFrame = PictureModel.Rectangles
                .Where(r =>
                    System.Math.Min(r.Left, r.Right) <= right && System.Math.Max(r.Left, r.Right) >= left &&
                    System.Math.Min(r.Top, r.Bottom) <= bottom && System.Math.Max(r.Top, r.Bottom) >= top)
                .ToList();

            PictureModel.SelectedRectangles.Clear();

            if (_frameKeepsSelection)
            {
                foreach (var rect in _selectionBeforeFrame)
                {
                    PictureModel.SelectedRectangles.Add(rect);
                }
            }

            foreach (var rect in inFrame.Where(r => !PictureModel.SelectedRectangles.Contains(r)))
            {
                PictureModel.SelectedRectangles.Add(rect);
            }

            PictureModel.SelectedRectangle = PictureModel.SelectedRectangles.LastOrDefault();
        }

        public void DeleteRectangle()
        {
            if (PictureModel.SelectedRectangles.Count > 0)
            {
                foreach (var rect in PictureModel.SelectedRectangles.ToList())
                {
                    PictureModel.Rectangles.Remove(rect);
                }

                PictureModel.SelectedRectangles.Clear();
                PictureModel.SelectedRectangle = null;
                return;
            }

            if (PictureModel.SelectedRectangle == null)
            {
                return;
            }

            PictureModel.Rectangles.Remove(PictureModel.SelectedRectangle);
            PictureModel.SelectedRectangle = null;
        }

        public void SetFillColor(Color color)
        {
            if (PictureModel.SelectedRectangles.Count > 0)
            {
                foreach (var rect in PictureModel.SelectedRectangles)
                {
                    rect.FillColor = color;
                }

                return;
            }

            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.FillColor = color;
            }
        }

        public void SetShapeKind(ShapeKind kind)
        {
            foreach (var rect in PictureModel.SelectedRectangles)
            {
                rect.Kind = kind;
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

            if (PictureModel.SelectedRectangles == null)
            {
                PictureModel.SelectedRectangles = new List<RectangleModel>();
            }
        }

        public void CreateNewPicture()
        {
            PictureModel.Rectangles.Clear();
            PictureModel.SelectedRectangle = null;
            PictureModel.SelectedRectangles.Clear();
        }
    }
}
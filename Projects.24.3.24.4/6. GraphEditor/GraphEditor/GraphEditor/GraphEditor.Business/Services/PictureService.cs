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

        public PictureService()
        {
            PictureModel.Rectangles.Add(new RectangleModel { Left = 150, Top = 50, Width = 200, Height = 100, FillColor = Color.LightSkyBlue, });
            var newRectangle = new RectangleModel { Left = 200, Top = 100, Width = 200, Height = 150, };
            PictureModel.Rectangles.Add(newRectangle);
            PictureModel.SelectedRectangle = newRectangle;
            PictureModel.Rectangles.Add(new RectangleModel { Left = 250, Top = 150, Width = 200, Height = 200, FillColor = Color.DarkMagenta, });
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
                    selectedRect.Width = loc.X - selectedRect.Left;
                    selectedRect.Height = loc.Y - selectedRect.Top;
                    break;

                case EditMode.ResizeR:
                    selectedRect.Width = loc.X - selectedRect.Left;
                    break;

                case EditMode.ResizeB:
                    selectedRect.Height = loc.Y - selectedRect.Top;
                    break;

                case EditMode.ResizeT:
                    {
                        var bottom = selectedRect.Bottom;
                        selectedRect.Top = loc.Y;
                        selectedRect.Height = bottom - loc.Y;
                    }
                    break;

                case EditMode.ResizeL:
                    {
                        var right = selectedRect.Right;
                        selectedRect.Left = loc.X;
                        selectedRect.Width = right - loc.X;
                    }
                    break;

                case EditMode.ResizeTL:
                    {
                        var right = selectedRect.Right;
                        var bottom = selectedRect.Bottom;
                        selectedRect.Left = loc.X;
                        selectedRect.Top = loc.Y;
                        selectedRect.Width = right - loc.X;
                        selectedRect.Height = bottom - loc.Y;
                    }
                    break;

                case EditMode.ResizeTR:
                    {
                        var bottom = selectedRect.Bottom;
                        selectedRect.Top = loc.Y;
                        selectedRect.Width = loc.X - selectedRect.Left;
                        selectedRect.Height = bottom - loc.Y;
                    }
                    break;

                case EditMode.ResizeBL:
                    {
                        var right = selectedRect.Right;
                        selectedRect.Left = loc.X;
                        selectedRect.Width = right - loc.X;
                        selectedRect.Height = loc.Y - selectedRect.Top;
                    }
                    break;

                case EditMode.Moving:
                    selectedRect.Left = loc.X - selectedRect.Dx;
                    selectedRect.Top = loc.Y - selectedRect.Dy;
                    break;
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

        public void SetBorderColor(Color color)
        {
            if (PictureModel.SelectedRectangle != null)
            {
                PictureModel.SelectedRectangle.BorderColor = color;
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

        public void MoveBackward()
        {
            if (PictureModel.SelectedRectangle == null)
            {
                return;
            }

            var index = PictureModel.Rectangles.IndexOf(PictureModel.SelectedRectangle);
            if (index <= 0)
            {
                return;
            }

            var rect = PictureModel.Rectangles[index];
            PictureModel.Rectangles[index] = PictureModel.Rectangles[index - 1];
            PictureModel.Rectangles[index - 1] = rect;
        }

        public void BringToFront()
        {
            if (PictureModel.SelectedRectangle == null)
            {
                return;
            }

            var rect = PictureModel.SelectedRectangle;
            if (PictureModel.Rectangles.Remove(rect))
            {
                PictureModel.Rectangles.Add(rect);
            }
        }

        public void SendToBack()
        {
            if (PictureModel.SelectedRectangle == null)
            {
                return;
            }

            var rect = PictureModel.SelectedRectangle;
            if (PictureModel.Rectangles.Remove(rect))
            {
                PictureModel.Rectangles.Insert(0, rect);
            }
        }

        public void DuplicateSelected()
        {
            var selected = PictureModel.SelectedRectangle;
            if (selected == null)
            {
                return;
            }

            var copy = new RectangleModel
            {
                Left = selected.Left + 20,
                Top = selected.Top + 20,
                Width = selected.Width,
                Height = selected.Height,
                FillColor = selected.FillColor,
                BorderColor = selected.BorderColor,
            };

            PictureModel.Rectangles.Add(copy);
            PictureModel.SelectedRectangle = copy;
        }

        public void MoveSelectedBy(int dx, int dy)
        {
            if (PictureModel.SelectedRectangle == null)
            {
                return;
            }

            PictureModel.SelectedRectangle.Left += dx;
            PictureModel.SelectedRectangle.Top += dy;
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

using GraphEditor.Business.Models;
using GraphEditor.Business.Services;
using GraphEditor.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GraphEditor.ViewServices
{
    internal class PictureViewService
    {
        private readonly PictureService _businessService = new PictureService();

        private PictureViewModel _viewModel;

        public PictureViewService()
        {
            LoadViewModel();
        }

        public bool CreateMode { get; set; }

        public bool ShowGrid { get; set; }

        public bool CanDelete => !CreateMode && _businessService.PictureModel.SelectedRectangle != null;

        public int RectanglesCount => _businessService.PictureModel.Rectangles.Count;

        public RectangleViewModel SelectedRectangle => _viewModel?.SelectedRectangle;

        public string FileName { get; set; }

        public void Paint(Graphics g)
        {
            new Painter().Paint(g, _viewModel, true);
        }

        public void Paint(Graphics g, Rectangle bounds)
        {
            new Painter().Paint(g, _viewModel, true, ShowGrid, bounds);
        }

        public void MouseDown(Point loc)
        {
            if (CreateMode)
            {
                _businessService.CreateRectangleAndSetCreateMode(ToModel(loc));
                LoadViewModel();
                return;
            }

            if (_viewModel != null)
            {
                var activeMarker = _viewModel.Markers.FirstOrDefault(m => m.IsActive && IsInside(loc, m.Rectangle));
                if (activeMarker != null)
                {
                    _businessService.SetResizeMode(activeMarker.EditMode);
                    LoadViewModel();
                    return;
                }
            }

            _businessService.FindAndSetMoveMode(ToModel(loc));
            LoadViewModel();
        }

        public void MouseMove(Point loc)
        {
            _businessService.UpdateMovingPoint(ToModel(loc));
            LoadViewModel();
        }

        public void MouseUp()
        {
            _businessService.ResetMode();
            CreateMode = false;
            LoadViewModel();
        }

        public Cursor GetCursor(Point loc)
        {
            if (_viewModel == null)
            {
                return Cursors.Default;
            }

            if (CreateMode)
            {
                return Cursors.Cross;
            }

            var activeMarker = _viewModel.Markers.FirstOrDefault(m => m.IsActive && IsInside(loc, m.Rectangle));
            if (activeMarker != null)
            {
                return activeMarker.Cursor;
            }

            var activeRect = _viewModel.Rectangles.FirstOrDefault(m => IsInside(loc, m.Rectangle));
            if (activeRect != null)
            {
                return Cursors.Hand;
            }

            return Cursors.Default;
        }

        public void CreateButtonClicked()
        {
            CreateMode = !CreateMode;
        }

        public void DeleteButtonClicked()
        {
            _businessService.DeleteRectangle();
            LoadViewModel();
        }

        public void DuplicateSelected()
        {
            _businessService.DuplicateSelected();
            LoadViewModel();
        }

        public void MoveSelectedBy(int dx, int dy)
        {
            _businessService.MoveSelectedBy(dx, dy);
            LoadViewModel();
        }

        public void ToggleGrid()
        {
            ShowGrid = !ShowGrid;
        }

        public Color GetCurrentFillColor()
        {
            return _viewModel?.SelectedRectangle?.FillColor ?? PictureService.DefaultFillColor;
        }

        public void SetFillColor(Color color)
        {
            if (_viewModel?.SelectedRectangle == null)
            {
                return;
            }

            _businessService.SetFillColor(color);
            LoadViewModel();
        }

        public Color GetCurrentBorderColor()
        {
            return _viewModel?.SelectedRectangle?.BorderColor ?? PictureService.DefaultBorderColor;
        }

        public void SetBorderColor(Color color)
        {
            if (_viewModel?.SelectedRectangle == null)
            {
                return;
            }

            _businessService.SetBorderColor(color);
            LoadViewModel();
        }

        public void MoveForward()
        {
            _businessService.MoveForward();
            LoadViewModel();
        }

        public void MoveBackward()
        {
            _businessService.MoveBackward();
            LoadViewModel();
        }

        public void BringToFront()
        {
            _businessService.BringToFront();
            LoadViewModel();
        }

        public void SendToBack()
        {
            _businessService.SendToBack();
            LoadViewModel();
        }

        public void Open(string fileName)
        {
            _businessService.Open(fileName);
            FileName = fileName;
            LoadViewModel();
        }

        public void Save(string fileName)
        {
            _businessService.Save(fileName);
            FileName = fileName;
        }

        public void Save()
        {
            _businessService.Save(FileName);
        }

        public void Export(string fileName, Rectangle size, Color backColor)
        {
            using (var bmp = new Bitmap(size.Width, size.Height))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(backColor);
                    new Painter().Paint(g, _viewModel, false);
                }

                bmp.Save(fileName, ImageFormat.Png);
            }
        }

        public void CreateNewPicture()
        {
            _businessService.CreateNewPicture();
            LoadViewModel();
        }

        private void LoadViewModel()
        {
            var model = _businessService.PictureModel;
            _viewModel = new PictureViewModel
            {
                Rectangles = model.Rectangles.Select(r => RectangleViewModel.FromBusiness(r)).ToList(),
            };

            if (model.SelectedRectangle != null)
            {
                var index = model.Rectangles.IndexOf(model.SelectedRectangle);
                _viewModel.SelectedRectangle = _viewModel.Rectangles[index];
            }
        }

        private PointModel ToModel(Point point) => new PointModel { X = point.X, Y = point.Y };

        private bool IsInside(Point loc, Rectangle rect) =>
            loc.X >= rect.X && loc.X <= rect.Right &&
            loc.Y >= rect.Y && loc.Y <= rect.Bottom;
    }
}

using GraphEditor.Business.Models;
using GraphEditor.Business.Services;
using GraphEditor.ViewModels;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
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

        public int BorderThickness { get; set; } = 3;

        public bool CanDelete => !CreateMode && _businessService.PictureModel.SelectedRectangle != null;

        public int TotalRectanglesCount => _businessService.PictureModel.Rectangles.Count;

        public ShapeType ActiveShapeType => _businessService.PictureModel.SelectedRectangle?.ShapeType ?? PictureService.CurrentShapeType;

        public string FileName { get; set; }

        public void CreateButtonClicked() => CreateMode = !CreateMode;

        public void CreateWithShape(ShapeType type)
        {
            _businessService.SetShapeType(type);
            CreateMode = true;
        }

        public void ChangeShapeType(ShapeType type)
        {
            _businessService.SetShapeType(type);
            LoadViewModel();
        }

        public void CreateNewPicture()
        {
            _businessService.CreateNewPicture();
            FileName = string.Empty;
            LoadViewModel();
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

        public void NudgeSelected(int dx, int dy)
        {
            _businessService.NudgeSelected(dx, dy);
            LoadViewModel();
        }

        public void Export(string fileName, Rectangle size, Color backColor)
        {
            using (var bmp = new Bitmap(size.Width, size.Height))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(backColor);
                    var painter = new Painter { BorderThickness = BorderThickness };
                    painter.Paint(g, _viewModel, false);
                }

                bmp.Save(fileName, ImageFormat.Png);
            }
        }

        public Color GetCurrentFillColor() => _viewModel?.SelectedRectangle?.FillColor ?? PictureService.DefaultFillColor;

        public Color GetCurrentBorderColor() => _viewModel?.SelectedRectangle?.BorderColor ?? PictureService.DefaultBorderColor;

        public Cursor GetCursor(Point loc)
        {
            if (_viewModel == null) return Cursors.Default;
            if (CreateMode) return Cursors.Cross;

            var activeMarker = _viewModel.Markers.FirstOrDefault(m => IsInside(loc, m.Rectangle));
            if (activeMarker != null) return activeMarker.Cursor;

            var activeRect = _viewModel.Rectangles.FirstOrDefault(r => IsInside(loc, r.Rectangle));
            if (activeRect != null) return Cursors.Hand;

            return Cursors.Default;
        }

        public void MouseDown(Point loc)
        {
            if (CreateMode)
            {
                _businessService.CreateAndSetCreateMode(ToModel(loc));
                LoadViewModel();
                return;
            }

            if (_viewModel != null)
            {
                var activeMarker = _viewModel.Markers.FirstOrDefault(m => IsInside(loc, m.Rectangle));
                if (activeMarker != null)
                {
                    _businessService.SetResizeMode(activeMarker.EditMode);
                    LoadViewModel();
                    return;
                }
            }

            _businessService.SelectAndSetMoveMode(ToModel(loc));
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

        public void Open(string fileName)
        {
            _businessService.Open(fileName);
            FileName = fileName;
            LoadViewModel();
        }

        public void Paint(Graphics g)
        {
            var painter = new Painter { BorderThickness = BorderThickness };
            painter.Paint(g, _viewModel, true);
        }

        public void Save() => _businessService.Save(FileName);

        public void Save(string fileName)
        {
            _businessService.Save(fileName);
            FileName = fileName;
        }

        public void SetFillColor(Color color)
        {
            if (_viewModel?.SelectedRectangle == null) return;
            _businessService.SetFillColor(color);
            LoadViewModel();
        }

        public void SetBorderColor(Color color)
        {
            if (_viewModel?.SelectedRectangle == null) return;
            _businessService.SetBorderColor(color);
            LoadViewModel();
        }

        private bool IsInside(Point loc, Rectangle rect) =>
            loc.X >= rect.X - 3 && loc.X <= rect.Right + 3 &&
            loc.Y >= rect.Y - 3 && loc.Y <= rect.Bottom + 3;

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
    }
}

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using EllipseEditor.Business.Models;
using EllipseEditor.ViewServices;

namespace EllipseEditor
{
    public partial class EllipseEditorForm : Form
    {
        private readonly PictureViewService _viewService = new PictureViewService();
        private readonly Painter _painter = new Painter();

        private enum Mode { None, Draw, Move, Resize }
        private Mode _mode = Mode.None;
        private Point _startPoint;
        private Point _shapeOrigin;
        private Point _lastMousePosition;
        private EllipseModel _draft;

        public EllipseEditorForm()
        {
            InitializeComponent();
            UpdateStatusBar();
        }

        private void canvasPanel_Paint(object sender, PaintEventArgs e)
        {
            _painter.Paint(e.Graphics, _viewService.Picture, _viewService.Selected, _viewService.ShowGrid, canvasPanel.Width, canvasPanel.Height);
        }

        private void canvasPanel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            _startPoint = e.Location;
            var hit = _viewService.Pick(e.X, e.Y);

            if (hit != null)
            {
                if ((ModifierKeys & Keys.Control) == Keys.Control)
                {
                    _mode = Mode.Resize;
                }
                else
                {
                    _mode = Mode.Move;
                    _shapeOrigin = new Point(hit.X, hit.Y);
                }
            }
            else
            {
                _mode = Mode.Draw;
                _draft = _viewService.AddEllipse(e.X, e.Y, 0, 0);
            }

            UpdateStatusBar();
            canvasPanel.Invalidate();
        }

        private void canvasPanel_MouseMove(object sender, MouseEventArgs e)
        {
            _lastMousePosition = e.Location;

            if (_mode == Mode.None)
            {
                UpdateStatusBar();
                return;
            }

            int dx = e.X - _startPoint.X;
            int dy = e.Y - _startPoint.Y;

            switch (_mode)
            {
                case Mode.Draw:
                    if (_draft != null)
                    {
                        if ((ModifierKeys & Keys.Shift) == Keys.Shift)
                        {
                            int size = Math.Max(Math.Abs(dx), Math.Abs(dy));
                            _draft.X = dx >= 0 ? _startPoint.X : _startPoint.X - size;
                            _draft.Y = dy >= 0 ? _startPoint.Y : _startPoint.Y - size;
                            _draft.Width = size;
                            _draft.Height = size;
                        }
                        else
                        {
                            _draft.X = Math.Min(_startPoint.X, e.X);
                            _draft.Y = Math.Min(_startPoint.Y, e.Y);
                            _draft.Width = Math.Abs(dx);
                            _draft.Height = Math.Abs(dy);
                        }
                    }
                    break;

                case Mode.Move:
                    if (_viewService.Selected != null)
                    {
                        _viewService.Selected.X = _shapeOrigin.X + dx;
                        _viewService.Selected.Y = _shapeOrigin.Y + dy;
                    }
                    break;

                case Mode.Resize:
                    var s = _viewService.Selected;
                    if (s != null)
                        _viewService.ResizeSelected(e.X - s.X, e.Y - s.Y);
                    break;
            }

            UpdateStatusBar();
            canvasPanel.Invalidate();
        }

        private void canvasPanel_MouseUp(object sender, MouseEventArgs e)
        {
            if (_mode == Mode.Draw && _draft != null &&
                (_draft.Width < 5 || _draft.Height < 5))
            {
                _viewService.RemoveSelected();
            }

            _mode = Mode.None;
            _draft = null;
            UpdateStatusBar();
            canvasPanel.Invalidate();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Delete)
            {
                _viewService.RemoveSelected();
                UpdateStatusBar();
                canvasPanel.Invalidate();
                return true;
            }

            if (keyData == (Keys.Control | Keys.D))
            {
                _viewService.DuplicateSelected();
                UpdateStatusBar();
                canvasPanel.Invalidate();
                return true;
            }

            Keys keyCode = keyData & Keys.KeyCode;
            int step = (keyData & Keys.Shift) == Keys.Shift ? 10 : 1;
            switch (keyCode)
            {
                case Keys.Left:
                    _viewService.MoveSelectedBy(-step, 0);
                    UpdateStatusBar();
                    canvasPanel.Invalidate();
                    return true;
                case Keys.Right:
                    _viewService.MoveSelectedBy(step, 0);
                    UpdateStatusBar();
                    canvasPanel.Invalidate();
                    return true;
                case Keys.Up:
                    _viewService.MoveSelectedBy(0, -step);
                    UpdateStatusBar();
                    canvasPanel.Invalidate();
                    return true;
                case Keys.Down:
                    _viewService.MoveSelectedBy(0, step);
                    UpdateStatusBar();
                    canvasPanel.Invalidate();
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void UpdateStatusBar()
        {
            var sel = _viewService.Selected;
            string selInfo = sel == null
                ? "Выделение: нет"
                : string.Format("Выделение: ({0}, {1}) {2}x{3}", sel.X, sel.Y, sel.Width, sel.Height);

            statusLabel.Text = string.Format(
                "Курсор: ({0}, {1})  |  Фигур: {2}  |  {3}  |  Ctrl+D — дублировать, Delete — удалить, Стрелки — сдвиг",
                _lastMousePosition.X, _lastMousePosition.Y, _viewService.Picture.Shapes.Count, selInfo);
        }

        private void newButton_Click(object sender, EventArgs e)
        {
            _viewService.NewPicture();
            UpdateStatusBar();
            canvasPanel.Invalidate();
        }

        private void colorButton_Click(object sender, EventArgs e)
        {
            if (_viewService.Selected == null) return;

            using (var dlg = new ColorDialog())
            {
                dlg.Color = _viewService.Selected.FillColor;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _viewService.ColorSelected(dlg.Color);
                    canvasPanel.Invalidate();
                }
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            _viewService.RemoveSelected();
            UpdateStatusBar();
            canvasPanel.Invalidate();
        }

        private void duplicateButton_Click(object sender, EventArgs e)
        {
            _viewService.DuplicateSelected();
            UpdateStatusBar();
            canvasPanel.Invalidate();
        }

        private void moveUpButton_Click(object sender, EventArgs e)
        {
            _viewService.MoveSelectedUp();
            canvasPanel.Invalidate();
        }

        private void moveDownButton_Click(object sender, EventArgs e)
        {
            _viewService.MoveSelectedDown();
            canvasPanel.Invalidate();
        }

        private void randomButton_Click(object sender, EventArgs e)
        {
            _viewService.AddRandomEllipse(canvasPanel.Width, canvasPanel.Height);
            UpdateStatusBar();
            canvasPanel.Invalidate();
        }

        private void gridCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _viewService.ShowGrid = gridCheckBox.Checked;
            canvasPanel.Invalidate();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "Рисунок (*.epic)|*.epic|Все файлы (*.*)|*.*";
                dlg.DefaultExt = "epic";
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _viewService.Save(dlg.FileName);
                }
            }
        }

        private void openButton_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Рисунок (*.epic)|*.epic|Все файлы (*.*)|*.*";
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _viewService.Load(dlg.FileName);
                    UpdateStatusBar();
                    canvasPanel.Invalidate();
                }
            }
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            using (var dlg = new SaveFileDialog())
            {
                dlg.Filter = "PNG-изображение (*.png)|*.png";
                dlg.DefaultExt = "png";
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    using (var bmp = new Bitmap(canvasPanel.Width, canvasPanel.Height))
                    {
                        using (var g = Graphics.FromImage(bmp))
                        {
                            _painter.Paint(g, _viewService.Picture, null);
                        }
                        bmp.Save(dlg.FileName, ImageFormat.Png);
                    }
                }
            }
        }
    }
}

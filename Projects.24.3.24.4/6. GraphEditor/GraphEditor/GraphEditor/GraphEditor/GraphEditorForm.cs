using GraphEditor.ViewServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GraphEditor
{
    public partial class GraphEditorForm : Form
    {
        private readonly PictureViewService _viewService = new PictureViewService();

        private bool _isMouseDown;

        private Point _lastMousePosition;

        public GraphEditorForm()
        {
            InitializeComponent();
            UpdateViewControls();
        }

        private void GraphEditorForm_Paint(object sender, PaintEventArgs e)
        {
            _viewService.Paint(e.Graphics, ClientRectangle);
        }

        private void GraphEditorForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            _isMouseDown = true;
            _viewService.MouseDown(e.Location);
            UpdateViewControls();
            Refresh();
        }

        private void GraphEditorForm_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            _isMouseDown = false;
            _viewService.MouseUp();
            UpdateViewControls();
            Refresh();
        }

        private void GraphEditorForm_MouseMove(object sender, MouseEventArgs e)
        {
            _lastMousePosition = e.Location;
            Cursor = _viewService.GetCursor(e.Location);

            if (_isMouseDown)
            {
                _viewService.MouseMove(e.Location);
                Refresh();
            }

            UpdateStatusBar();
        }

        private void GraphEditorForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                _viewService.DeleteButtonClicked();
                UpdateViewControls();
                Refresh();
                e.Handled = true;
                return;
            }

            if (e.Control && e.KeyCode == Keys.D)
            {
                _viewService.DuplicateSelected();
                UpdateViewControls();
                Refresh();
                e.Handled = true;
                return;
            }

            int step = e.Shift ? 10 : 1;
            switch (e.KeyCode)
            {
                case Keys.Left:
                    _viewService.MoveSelectedBy(-step, 0);
                    UpdateStatusBar();
                    Refresh();
                    e.Handled = true;
                    break;
                case Keys.Right:
                    _viewService.MoveSelectedBy(step, 0);
                    UpdateStatusBar();
                    Refresh();
                    e.Handled = true;
                    break;
                case Keys.Up:
                    _viewService.MoveSelectedBy(0, -step);
                    UpdateStatusBar();
                    Refresh();
                    e.Handled = true;
                    break;
                case Keys.Down:
                    _viewService.MoveSelectedBy(0, step);
                    UpdateStatusBar();
                    Refresh();
                    e.Handled = true;
                    break;
            }
        }

        private void CreateRectangleToolStripButton_Click(object sender, EventArgs e)
        {
            _viewService.CreateButtonClicked();
            UpdateViewControls();
        }

        private void UpdateViewControls()
        {
            CreateRectangleToolStripButton.Checked = _viewService.CreateMode;
            DeleteRectangleToolStripButton.Enabled = _viewService.CanDelete;
            DuplicateRectangleToolStripButton.Enabled = _viewService.CanDelete;
            GridToolStripButton.Checked = _viewService.ShowGrid;
            Text = string.IsNullOrEmpty(_viewService.FileName) ?
               "Графический редактор" :
               $"Графический редактор | {Path.GetFileName(_viewService.FileName)}";
            UpdateStatusBar();
        }

        private void UpdateStatusBar()
        {
            var sel = _viewService.SelectedRectangle;
            var selInfo = sel == null
                ? "Выделение: нет"
                : $"Выделение: ({sel.Rectangle.X}, {sel.Rectangle.Y}) {sel.Rectangle.Width}x{sel.Rectangle.Height}";

            StatusLabel.Text = $"Курсор: ({_lastMousePosition.X}, {_lastMousePosition.Y})  |  Фигур: {_viewService.RectanglesCount}  |  {selInfo}  |  Ctrl+D — дублировать, Стрелки — сдвиг";
        }

        private void DeleteRectangleToolStripButton_Click(object sender, EventArgs e)
        {
            _viewService.DeleteButtonClicked();
            Refresh();
            UpdateViewControls();
        }

        private void DuplicateRectangleToolStripButton_Click(object sender, EventArgs e)
        {
            _viewService.DuplicateSelected();
            Refresh();
            UpdateViewControls();
        }

        private void GridToolStripButton_Click(object sender, EventArgs e)
        {
            _viewService.ToggleGrid();
            UpdateViewControls();
            Refresh();
        }

        private void FillColorMenuItem_Click(object sender, EventArgs e)
        {
            FillColorDialog.Color = _viewService.GetCurrentFillColor();
            if (FillColorDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            _viewService.SetFillColor(FillColorDialog.Color);
            Refresh();
        }

        private void BorderColorMenuItem_Click(object sender, EventArgs e)
        {
            FillColorDialog.Color = _viewService.GetCurrentBorderColor();
            if (FillColorDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            _viewService.SetBorderColor(FillColorDialog.Color);
            Refresh();
        }

        private void MoveForwardMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.MoveForward();
            Refresh();
        }

        private void MoveBackwardMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.MoveBackward();
            Refresh();
        }

        private void BringToFrontMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.BringToFront();
            Refresh();
        }

        private void SendToBackMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.SendToBack();
            Refresh();
        }

        private void FileCreateMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.CreateNewPicture();
            UpdateViewControls();
            Refresh();
        }

        private void FileOpenMenuItem_Click(object sender, EventArgs e)
        {
            if (FileOpenDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            _viewService.Open(FileOpenDialog.FileName);
            UpdateViewControls();
            Refresh();
        }

        private void FileSaveMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_viewService.FileName))
            {
                DoSaveAs();
            }
            else
            {
                _viewService.Save();
            }
        }

        private void FileSaveAsMenuItem_Click(object sender, EventArgs e)
        {
            DoSaveAs();
        }

        private void DoSaveAs()
        {
            if (FileSaveDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            _viewService.Save(FileSaveDialog.FileName);
            UpdateViewControls();
        }

        private void FileExportMenuItem_Click(object sender, EventArgs e)
        {
            if (FileExportDialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            _viewService.Export(FileExportDialog.FileName, ClientRectangle, BackColor);
        }

        private void FileExitMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

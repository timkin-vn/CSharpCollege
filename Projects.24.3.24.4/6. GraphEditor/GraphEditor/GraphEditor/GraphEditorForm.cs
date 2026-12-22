using GraphEditor.Business.Models;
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

        private static readonly (ShapeKind Kind, string Title)[] ShapeKinds =
        {
            (ShapeKind.Rectangle, "Прямоугольник"),
            (ShapeKind.Ellipse, "Эллипс"),
            (ShapeKind.Triangle, "Треугольник"),
            (ShapeKind.Rhombus, "Ромб"),
            (ShapeKind.Hexagon, "Шестиугольник"),
        };

        public GraphEditorForm()
        {
            InitializeComponent();
            KeyPreview = true;

            foreach (var kind in ShapeKinds)
            {
                ShapeKindToolStripComboBox.Items.Add(kind.Title);
            }

            ShapeKindToolStripComboBox.SelectedIndex = 0;
            KeyDown += GraphEditorForm_KeyDown;
        }

        private void GraphEditorForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.A)
            {
                _viewService.SelectAll();
            }
            else if (e.KeyCode == Keys.Delete && _viewService.CanDelete)
            {
                _viewService.DeleteButtonClicked();
            }
            else
            {
                return;
            }

            e.Handled = true;
            UpdateViewControls();
            Refresh();
        }

        private void GraphEditorForm_Paint(object sender, PaintEventArgs e)
        {
            _viewService.Paint(e.Graphics);
        }

        private void GraphEditorForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            _isMouseDown = true;
            // Ctrl или Shift — добавить фигуру к выделению (или убрать из него)
            _viewService.MouseDown(e.Location, (ModifierKeys & (Keys.Control | Keys.Shift)) != 0);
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
            Cursor = _viewService.GetCursor(e.Location);

            if (!_isMouseDown)
            {
                return;
            }

            _viewService.MouseMove(e.Location);
            Refresh();
        }

        private void CreateRectangleToolStripButton_Click(object sender, EventArgs e)
        {
            _viewService.CreateButtonClicked();
            UpdateViewControls();
        }

        private void ShapeKindToolStripComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ShapeKindToolStripComboBox.SelectedIndex < 0)
            {
                return;
            }

            _viewService.SetShapeKind(ShapeKinds[ShapeKindToolStripComboBox.SelectedIndex].Kind);
            Refresh();
        }

        private void UpdateViewControls()
        {
            CreateRectangleToolStripButton.Checked = _viewService.CreateMode;
            DeleteRectangleToolStripButton.Enabled = _viewService.CanDelete;
            Text = string.IsNullOrEmpty(_viewService.FileName) ?
               "Графический редактор" :
               $"Графический редактор | {Path.GetFileName(_viewService.FileName)}";
        }

        private void DeleteRectangleToolStripButton_Click(object sender, EventArgs e)
        {
            _viewService.DeleteButtonClicked();
            Refresh();
            UpdateViewControls();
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

        private void MoveForwardMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.MoveForward();
            Refresh();
        }

        private void FileCreateMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.CreateNewPicture();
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

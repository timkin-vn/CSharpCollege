using GraphEditor.Business.Models;
using GraphEditor.ViewServices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace GraphEditor
{
    public partial class GraphEditorForm : Form
    {
        private readonly PictureViewService _viewService = new PictureViewService();
        private bool _isMouseDown;

        private Panel _inspectorPanel;
        private Label _layersCountLabel;
        private Panel _fillPreviewBox;
        private Panel _borderPreviewBox;
        private NumericUpDown _borderWidthInput;
        private Button _duplicateBtn;
        private readonly Dictionary<ShapeType, Button> _shapeButtons = new Dictionary<ShapeType, Button>();

        public GraphEditorForm()
        {
            InitializeComponent();
            SetupLightStudioUI();
            UpdateViewControls();
        }

        private void SetupLightStudioUI()
        {
            this.DoubleBuffered = true;
            this.BackColor = Color.White;
            this.ForeColor = Color.FromArgb(24, 24, 27);
            this.Size = new Size(1180, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.KeyPreview = true;

            foreach (Control c in this.Controls)
            {
                if (c is ToolStrip ts)
                {
                    ts.BackColor = Color.FromArgb(248, 250, 252);
                    ts.ForeColor = Color.FromArgb(24, 24, 27);
                }
            }

            // Правая светлая панель свойств
            _inspectorPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 260,
                BackColor = Color.FromArgb(244, 244, 245),
                Padding = new Padding(15)
            };
            _inspectorPanel.Paint += (s, e) =>
            {
                using (var p = new Pen(Color.FromArgb(228, 228, 231), 1))
                {
                    e.Graphics.DrawLine(p, 0, 0, 0, _inspectorPanel.Height);
                }
            };
            this.Controls.Add(_inspectorPanel);

            int y = 16;
            _inspectorPanel.Controls.Add(CreateHeader("СОЗДАТЬ / ВЫБРАТЬ ФИГУРУ", ref y));

            var shapes = new[]
            {
                (ShapeType.Rectangle, "Прямоугольник"),
                (ShapeType.Ellipse,   "Круг / Овал"),
                (ShapeType.Triangle,  "Треугольник"),
                (ShapeType.Diamond,   "Ромб"),
                (ShapeType.Trapezoid, "Трапеция"),
                (ShapeType.Star,      "Звезда")
            };

            for (int i = 0; i < shapes.Length; i++)
            {
                var (type, label) = shapes[i];
                var sBtn = new Button
                {
                    Text = label,
                    Size = new Size(110, 32),
                    Location = new Point(15 + (i % 2) * 116, y + (i / 2) * 38),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = Color.FromArgb(39, 39, 42),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                sBtn.FlatAppearance.BorderSize = 1;
                sBtn.FlatAppearance.BorderColor = Color.FromArgb(212, 212, 216);
                sBtn.Click += (s, e) =>
                {
                    if (_viewService.CanDelete)
                    {
                        _viewService.ChangeShapeType(type);
                    }
                    _viewService.CreateWithShape(type);
                    Refresh();
                    UpdateViewControls();
                };
                _inspectorPanel.Controls.Add(sBtn);
                _shapeButtons[type] = sBtn;
            }
            y += 122;

            _layersCountLabel = new Label
            {
                Location = new Point(15, y),
                Size = new Size(225, 22),
                ForeColor = Color.FromArgb(37, 99, 235),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = "Всего фигур: 3"
            };
            _inspectorPanel.Controls.Add(_layersCountLabel);
            y += 30;

            // Секция: Заливка и контур
            _inspectorPanel.Controls.Add(CreateHeader("ЗАЛИВКА И КОНТУР", ref y));

            var fillBtn = CreateInspectorButton("Цвет заливки...", new Point(15, y), 175);
            fillBtn.Click += FillColorMenuItem_Click;
            _inspectorPanel.Controls.Add(fillBtn);

            _fillPreviewBox = new Panel
            {
                Location = new Point(198, y),
                Size = new Size(42, 32),
                BackColor = Color.DeepSkyBlue,
                BorderStyle = BorderStyle.FixedSingle
            };
            _inspectorPanel.Controls.Add(_fillPreviewBox);
            y += 40;

            var borderBtn = CreateInspectorButton("Цвет контура...", new Point(15, y), 175);
            borderBtn.Click += BorderColorMenuItem_Click;
            _inspectorPanel.Controls.Add(borderBtn);

            _borderPreviewBox = new Panel
            {
                Location = new Point(198, y),
                Size = new Size(42, 32),
                BackColor = Color.Black,
                BorderStyle = BorderStyle.FixedSingle
            };
            _inspectorPanel.Controls.Add(_borderPreviewBox);
            y += 44;

            var thickLbl = new Label
            {
                Text = "Толщина контура (px):",
                Location = new Point(15, y + 4),
                AutoSize = true,
                ForeColor = Color.FromArgb(82, 82, 91),
                Font = new Font("Segoe UI", 9F)
            };
            _inspectorPanel.Controls.Add(thickLbl);

            _borderWidthInput = new NumericUpDown
            {
                Location = new Point(180, y),
                Size = new Size(60, 26),
                Minimum = 0,
                Maximum = 15,
                Value = 3,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            _borderWidthInput.ValueChanged += (s, e) =>
            {
                _viewService.BorderThickness = (int)_borderWidthInput.Value;
                Refresh();
            };
            _inspectorPanel.Controls.Add(_borderWidthInput);
            y += 42;

            // Быстрая палитра
            _inspectorPanel.Controls.Add(CreateHeader("БЫСТРАЯ ПАЛИТРА", ref y));

            Color[] palette =
            {
                Color.FromArgb(239, 68, 68),
                Color.FromArgb(249, 115, 22),
                Color.FromArgb(234, 179, 8),
                Color.FromArgb(34, 197, 94),
                Color.FromArgb(14, 165, 233),
                Color.FromArgb(99, 102, 241),
                Color.FromArgb(168, 85, 247),
                Color.FromArgb(39, 39, 42)
            };

            for (int i = 0; i < palette.Length; i++)
            {
                Color col = palette[i];
                var swatch = new Button
                {
                    BackColor = col,
                    Size = new Size(50, 28),
                    Location = new Point(15 + (i % 4) * 58, y + (i / 4) * 35),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                swatch.FlatAppearance.BorderSize = 1;
                swatch.FlatAppearance.BorderColor = Color.FromArgb(212, 212, 216);
                swatch.Click += (s, e) =>
                {
                    _viewService.SetFillColor(col);
                    Refresh();
                    UpdateViewControls();
                };
                _inspectorPanel.Controls.Add(swatch);
            }
            y += 82;

            // Действия
            _inspectorPanel.Controls.Add(CreateHeader("ДЕЙСТВИЯ", ref y));

            _duplicateBtn = CreateInspectorButton("Дублировать (Ctrl+D)", new Point(15, y), 225);
            _duplicateBtn.BackColor = Color.FromArgb(37, 99, 235);
            _duplicateBtn.ForeColor = Color.White;
            _duplicateBtn.Click += (s, e) =>
            {
                _viewService.DuplicateSelected();
                Refresh();
                UpdateViewControls();
            };
            _inspectorPanel.Controls.Add(_duplicateBtn);
            y += 44;

            var hintLbl = new Label
            {
                Location = new Point(15, y),
                Size = new Size(225, 75),
                ForeColor = Color.FromArgb(113, 113, 122),
                Font = new Font("Segoe UI", 8.5F),
                Text = "Горячие клавиши:\n• Стрелки — сдвиг на 1 px\n• Shift + Стрелки — сдвиг на 10 px\n• Ctrl+D — дублировать\n• Delete — удалить фигуру"
            };
            _inspectorPanel.Controls.Add(hintLbl);

            this.KeyDown += GraphEditorForm_KeyDown;
        }

        private Label CreateHeader(string text, ref int y)
        {
            var lbl = new Label
            {
                Text = text,
                Location = new Point(15, y),
                Size = new Size(225, 20),
                ForeColor = Color.FromArgb(82, 82, 91),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
            y += 24;
            return lbl;
        }

        private Button CreateInspectorButton(string text, Point loc, int width)
        {
            var btn = new Button
            {
                Text = text,
                Location = loc,
                Size = new Size(width, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(24, 24, 27),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(212, 212, 216);
            return btn;
        }
        private void GraphEditorForm_KeyDown(object sender, KeyEventArgs e)
        {
            int step = e.Shift ? 10 : 1;
            if (e.Control && e.KeyCode == Keys.D)
            {
                _viewService.DuplicateSelected();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Delete && _viewService.CanDelete)
            {
                _viewService.DeleteButtonClicked();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Left)
            {
                _viewService.NudgeSelected(-step, 0);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Right)
            {
                _viewService.NudgeSelected(step, 0);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up)
            {
                _viewService.NudgeSelected(0, -step);
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Down)
            {
                _viewService.NudgeSelected(0, step);
                e.Handled = true;
            }
            if (e.Handled)
            {
                Refresh();
                UpdateViewControls();
            }
        }
        private void GraphEditorForm_Paint(object sender, PaintEventArgs e)
        {
            _viewService.Paint(e.Graphics);
        }
        private void GraphEditorForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _isMouseDown = true;
            _viewService.MouseDown(e.Location);
            Refresh();
            UpdateViewControls();
        }
        private void GraphEditorForm_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _isMouseDown = false;
            _viewService.MouseUp();
            Refresh();
            UpdateViewControls();
        }
        private void GraphEditorForm_MouseMove(object sender, MouseEventArgs e)
        {
            Cursor = _viewService.GetCursor(e.Location);
            if (!_isMouseDown) return;
            _viewService.MouseMove(e.Location);
            Refresh();
            UpdateViewControls();
        }
        private void CreateRectangleButton_Click(object sender, EventArgs e)
        {
            _viewService.CreateButtonClicked();
            UpdateViewControls();
        }
        private void UpdateViewControls()
        {
            CreateRectangleButton.Checked = _viewService.CreateMode;
            DeleteRectangleButton.Enabled = _viewService.CanDelete;
            if (_duplicateBtn != null)
            {
                _duplicateBtn.Enabled = _viewService.CanDelete;
                _layersCountLabel.Text = $"Всего фигур: {_viewService.TotalRectanglesCount}";
                _fillPreviewBox.BackColor = _viewService.GetCurrentFillColor();
                _borderPreviewBox.BackColor = _viewService.GetCurrentBorderColor();
                var activeType = _viewService.ActiveShapeType;
                foreach (var kv in _shapeButtons)
                {
                    bool isSelected = kv.Key == activeType;
                    kv.Value.BackColor = isSelected ? Color.FromArgb(37, 99, 235) : Color.White;
                    kv.Value.ForeColor = isSelected ? Color.White : Color.FromArgb(39, 39, 42);
                }
            }
            Text = string.IsNullOrEmpty(_viewService.FileName)
            ? "Vector Studio — Графический редактор"
            : $"Vector Studio | {Path.GetFileName(_viewService.FileName)}";
        }
        private void DeleteRectangleButton_Click(object sender, EventArgs e)
        {
            _viewService.DeleteButtonClicked();
            Refresh();
            UpdateViewControls();
        }
        private void FillColorMenuItem_Click(object sender, EventArgs e)
        {
            FillColorDialog.Color = _viewService.GetCurrentFillColor();
            if (FillColorDialog.ShowDialog() != DialogResult.OK) return;
            _viewService.SetFillColor(FillColorDialog.Color);
            Refresh();
            UpdateViewControls();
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
        private void BorderColorMenuItem_Click(object sender, EventArgs e)
        {
            BorderColorDialog.Color = _viewService.GetCurrentBorderColor();
            if (BorderColorDialog.ShowDialog() != DialogResult.OK) return;
            _viewService.SetBorderColor(BorderColorDialog.Color);
            Refresh();
            UpdateViewControls();
        }
        private void FileCreateMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.CreateNewPicture();
            Refresh();
            UpdateViewControls();
        }
        private void FileOpenMenuItem_Click(object sender, EventArgs e)
        {
            if (FileOpenDialog.ShowDialog() != DialogResult.OK) return;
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
        private void FileSaveAsMenuItem_Click(object sender, EventArgs e) => DoSaveAs();
        private void FileExportMenuItem_Click(object sender, EventArgs e)
        {
            if (FileExportDialog.ShowDialog() != DialogResult.OK) return;
            var exportBounds = new Rectangle(0, 0, ClientSize.Width - _inspectorPanel.Width, ClientSize.Height);
            _viewService.Export(FileExportDialog.FileName, exportBounds, BackColor);
        }
        private void FileExitMenuItem_Click(object sender, EventArgs e) => Close();
        private void DoSaveAs()
        {
            if (FileSaveDialog.ShowDialog() != DialogResult.OK) return;
            _viewService.Save(FileSaveDialog.FileName);
            UpdateViewControls();
        }
    }
}
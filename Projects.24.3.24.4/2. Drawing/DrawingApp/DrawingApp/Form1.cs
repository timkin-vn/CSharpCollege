using DrawingApp.Models;
using DrawingApp.Services;
using DrawingApp.ViewServices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DrawingApp
{
    public partial class Form1 : Form
    {
        private readonly Painter _painter = new Painter();
        private readonly PictureBuilder _builder = new PictureBuilder();
        private readonly ToolStrip _toolStrip = new ToolStrip();
        private readonly List<ToolStripButton> _sceneButtons = new List<ToolStripButton>();

        private List<SceneModel> _scenes;
        private int _sceneIndex;

        private ShapeModel _selectedShape;
        private PointModel _lastMousePosition;
        private bool _isDragging = false;

        private List<ShapeModel> Shapes => _scenes[_sceneIndex].Shapes;

        public Form1()
        {
            InitializeComponent();

            Text = "Рисунки";
            ClientSize = new Size(900, 640);
            BackColor = Color.White;

            DoubleBuffered = true;
            ResizeRedraw = true;

            _scenes = _builder.CreateScenes();
            CreateToolStrip();
            ShowScene(0);

            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
        }

        /// <summary>
        /// Панель сверху: по кнопке на каждый рисунок и кнопка сброса.
        /// </summary>
        private void CreateToolStrip()
        {
            for (int i = 0; i < _scenes.Count; i++)
            {
                int index = i;
                var button = new ToolStripButton(_scenes[i].Name) { CheckOnClick = false };
                button.Click += (s, e) => ShowScene(index);
                _sceneButtons.Add(button);
                _toolStrip.Items.Add(button);
            }

            _toolStrip.Items.Add(new ToolStripSeparator());

            var resetButton = new ToolStripButton("Вернуть фигуры на место");
            resetButton.Click += (s, e) => ResetScene();
            _toolStrip.Items.Add(resetButton);

            _toolStrip.Items.Add(new ToolStripLabel("  Фигуры можно перетаскивать мышью"));

            Controls.Add(_toolStrip);
        }

        private void ShowScene(int index)
        {
            _sceneIndex = index;
            for (int i = 0; i < _sceneButtons.Count; i++)
            {
                _sceneButtons[i].Checked = i == index;
            }

            BackColor = _scenes[index].BackColor;
            Text = $"Рисунки | {_scenes[index].Name}";
            Invalidate();
        }

        private void ResetScene()
        {
            _scenes[_sceneIndex] = _builder.CreateScenes()[_sceneIndex];
            Invalidate();
        }

        /// <summary>
        /// Область рисования — окно без панели инструментов.
        /// </summary>
        private Rectangle DrawingBounds => new Rectangle(
            0,
            _toolStrip.Height,
            ClientSize.Width,
            Math.Max(1, ClientSize.Height - _toolStrip.Height));

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _painter.Scaler == null) return;

            PointModel clickPoint = _painter.Scaler.Unscale(e.Location);

            // Ищем объект сверху вниз
            for (int i = Shapes.Count - 1; i >= 0; i--)
            {
                if (Shapes[i].ContainsPoint(clickPoint))
                {
                    _selectedShape = Shapes[i];
                    _lastMousePosition = clickPoint;
                    _isDragging = true;
                    break;
                }
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isDragging || _selectedShape == null || _painter.Scaler == null) return;

            PointModel currentMousePosition = _painter.Scaler.Unscale(e.Location);

            double dx = currentMousePosition.X - _lastMousePosition.X;
            double dy = currentMousePosition.Y - _lastMousePosition.Y;

            _selectedShape.Move(dx, dy);

            _lastMousePosition = currentMousePosition;

            Invalidate(); // Запрос перерисовки
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = false;
                _selectedShape = null;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Сцена рисуется по центру области, края вне сцены закрашиваются тем же фоном
            _painter.Paint(DrawingBounds, e.Graphics, _builder.SourceBounds, Shapes);
        }
    }
}

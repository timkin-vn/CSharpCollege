using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace GraphEditor
{
    public sealed class GraphForm : Form
    {
        public class Vertex
        {
            public string Label { get; set; }
            public int X { get; set; }
            public int Y { get; set; }
        }

        public class Edge
        {
            public int From { get; set; }
            public int To { get; set; }
            public int Weight { get; set; }
        }

        public class Graph
        {
            public List<Vertex> Vertices { get; set; } = new List<Vertex>();
            public List<Edge> Edges { get; set; } = new List<Edge>();
        }

        private sealed class GraphCanvas : Panel
        {
            public GraphCanvas()
            {
                DoubleBuffered = true;
                SetStyle(ControlStyles.StandardClick | ControlStyles.StandardDoubleClick | ControlStyles.ResizeRedraw, true);
            }
        }

        private const int Radius = 19;
        private readonly Panel _canvas = new GraphCanvas { Dock = DockStyle.Fill, BackColor = Color.White };
        private readonly TextBox _label = new TextBox { Width = 80 };
        private readonly NumericUpDown _weight = new NumericUpDown { Minimum = 1, Maximum = 999, Width = 55 };
        private readonly Label _status = new Label { Dock = DockStyle.Bottom, Height = 24 };
        private readonly CheckBox _addVertex = new CheckBox { Appearance = Appearance.Button, Text = "Добавить вершину", AutoSize = true };
        private Graph _graph = new Graph();
        private int _first = -1;
        private int _second = -1;
        private int _dragging = -1;
        private readonly HashSet<Edge> _path = new HashSet<Edge>();

        public GraphForm()
        {
            Text = "Редактор графов";
            ClientSize = new Size(950, 550);
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(5) };
            Controls.Add(_canvas);
            Controls.Add(_status);
            Controls.Add(toolbar);
            MinimumSize = new Size(540, 330);
            toolbar.Controls.Add(_addVertex);
            _addVertex.CheckedChanged += (sender, args) => UpdateHint();
            AddButton(toolbar, "Удалить вершину", DeleteVertex);
            toolbar.Controls.Add(_label);
            AddButton(toolbar, "Подписать", RenameVertex);
            toolbar.Controls.Add(_weight);
            AddButton(toolbar, "Создать ребро / задать вес", SetEdge);
            AddButton(toolbar, "Удалить ребро", DeleteEdge);
            AddButton(toolbar, "Найти путь (BFS)", FindPath);
            AddButton(toolbar, "Сохранить", () => Transfer(true));
            AddButton(toolbar, "Загрузить", () => Transfer(false));
            _canvas.Paint += PaintGraph;
            _canvas.MouseDown += SelectVertex;
            _canvas.MouseMove += MoveVertex;
            _canvas.MouseUp += (sender, args) => _dragging = -1;
            _canvas.MouseCaptureChanged += (sender, args) => _dragging = -1;
            _canvas.MouseDoubleClick += (sender, args) =>
            {
                if (args.Button != MouseButtons.Left || _addVertex.Checked || Hit(args.Location) >= 0) return;
                AddVertex(args.Location);
            };
            Changed();
        }

        private void AddVertex(Point position)
        {
            var vertex = new Vertex
            {
                Label = "V" + (_graph.Vertices.Count + 1),
                X = position.X,
                Y = position.Y,
            };
            _graph.Vertices.Add(vertex);
            _first = _graph.Vertices.Count - 1;
            _label.Text = vertex.Label;
            Changed();
        }

        private static void AddButton(FlowLayoutPanel toolbar, string text, Action action)
        {
            var button = new Button { Text = text, AutoSize = true };
            button.Click += (sender, args) => action();
            toolbar.Controls.Add(button);
        }

        private int Hit(Point point)
        {
            return _graph.Vertices.FindLastIndex(v => Math.Abs((long)v.X - point.X) <= Radius
                && Math.Abs((long)v.Y - point.Y) <= Radius);
        }

        private void SelectVertex(object sender, MouseEventArgs args)
        {
            var index = Hit(args.Location);
            if (args.Button == MouseButtons.Right)
            {
                _second = index;
                Changed();
                return;
            }
            if (args.Button != MouseButtons.Left) return;
            if (index < 0)
            {
                if (_addVertex.Checked) AddVertex(args.Location);
                return;
            }
            _dragging = _first = index;
            _label.Text = _graph.Vertices[index].Label;
            Changed();
        }

        private void MoveVertex(object sender, MouseEventArgs args)
        {
            if (_dragging < 0 || args.Button != MouseButtons.Left) return;
            var vertex = _graph.Vertices[_dragging];
            vertex.X = Math.Max(0, Math.Min(_canvas.Width - 1, args.X));
            vertex.Y = Math.Max(0, Math.Min(_canvas.Height - 1, args.Y));
            _canvas.Invalidate();
        }

        private void Changed()
        {
            _path.Clear();
            UpdateHint();
            _canvas.Invalidate();
        }

        private void UpdateHint()
        {
            _canvas.Cursor = _addVertex.Checked ? Cursors.Cross : Cursors.Default;
            _status.Text = _addVertex.Checked
                ? "Щёлкните по свободному месту, чтобы добавить вершину."
                : "Добавьте вершины. Левый щелчок выбирает первую вершину, правый — вторую.";
        }

        private void DeleteVertex()
        {
            if (_first < 0) return;
            _graph.Edges.RemoveAll(e => e.From == _first || e.To == _first);
            foreach (var edge in _graph.Edges)
            {
                if (edge.From > _first) edge.From--;
                if (edge.To > _first) edge.To--;
            }
            _graph.Vertices.RemoveAt(_first);
            _first = _second = -1;
            Changed();
        }

        private void RenameVertex()
        {
            if (_first < 0 || string.IsNullOrWhiteSpace(_label.Text)) return;
            _graph.Vertices[_first].Label = _label.Text.Trim();
            Changed();
        }

        private Edge SelectedEdge()
        {
            return _graph.Edges.Find(e => (e.From == _first && e.To == _second)
                || (e.From == _second && e.To == _first));
        }

        private bool HasEndpoints()
        {
            if (_first >= 0 && _second >= 0 && _first != _second) return true;
            _status.Text = "Выберите две разные вершины левой и правой кнопками мыши.";
            return false;
        }

        private void SetEdge()
        {
            if (!HasEndpoints()) return;
            var edge = SelectedEdge();
            if (edge == null)
            {
                edge = new Edge { From = _first, To = _second };
                _graph.Edges.Add(edge);
            }
            edge.Weight = (int)_weight.Value;
            Changed();
        }

        private void DeleteEdge()
        {
            if (!HasEndpoints()) return;
            _graph.Edges.Remove(SelectedEdge());
            Changed();
        }

        private void FindPath()
        {
            Changed();
            if (!HasEndpoints()) return;
            var parents = new Dictionary<int, Edge> { { _first, null } };
            var queue = new Queue<int>();
            queue.Enqueue(_first);
            while (queue.Count > 0 && !parents.ContainsKey(_second))
            {
                var vertex = queue.Dequeue();
                foreach (var edge in _graph.Edges.Where(e => e.From == vertex || e.To == vertex))
                {
                    var next = edge.From == vertex ? edge.To : edge.From;
                    if (parents.ContainsKey(next)) continue;
                    parents.Add(next, edge);
                    queue.Enqueue(next);
                }
            }
            if (!parents.ContainsKey(_second))
            {
                _status.Text = "Путь между выбранными вершинами не найден.";
                return;
            }
            for (var vertex = _second; vertex != _first;)
            {
                var edge = parents[vertex];
                _path.Add(edge);
                vertex = edge.From == vertex ? edge.To : edge.From;
            }
            _status.Text = "Кратчайший путь по числу рёбер: " + _path.Count;
            _canvas.Invalidate();
        }

        private void PaintGraph(object sender, PaintEventArgs args)
        {
            var graphics = args.Graphics;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var highlight = new Pen(Color.DarkOrange, 4))
            {
                foreach (var edge in _graph.Edges)
                {
                    var a = _graph.Vertices[edge.From];
                    var b = _graph.Vertices[edge.To];
                    graphics.DrawLine(_path.Contains(edge) ? highlight : Pens.SlateGray, a.X, a.Y, b.X, b.Y);
                    graphics.DrawString(edge.Weight.ToString(), Font, Brushes.Black, (a.X + b.X) / 2f, (a.Y + b.Y) / 2f);
                }
            }
            for (var i = 0; i < _graph.Vertices.Count; i++)
            {
                var v = _graph.Vertices[i];
                var bounds = new Rectangle(v.X - Radius, v.Y - Radius, Radius * 2, Radius * 2);
                var fill = i == _first ? Brushes.LightSkyBlue : i == _second ? Brushes.PeachPuff : Brushes.WhiteSmoke;
                graphics.FillEllipse(fill, bounds);
                graphics.DrawEllipse(Pens.SlateGray, bounds);
                TextRenderer.DrawText(graphics, v.Label, Font, bounds, Color.Black,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
        }

        private void Transfer(bool save)
        {
            using (FileDialog dialog = save ? (FileDialog)new SaveFileDialog() : new OpenFileDialog())
            {
                dialog.Filter = "Граф XML|*.graph.xml";
                dialog.DefaultExt = "graph.xml";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var serializer = new XmlSerializer(typeof(Graph));
                    if (save)
                    {
                        using (var stream = File.Create(dialog.FileName)) serializer.Serialize(stream, _graph);
                        return;
                    }
                    Graph graph;
                    using (var stream = File.OpenRead(dialog.FileName)) graph = (Graph)serializer.Deserialize(stream);
                    if (graph.Vertices == null || graph.Edges == null ||
                        graph.Vertices.Any(v => v == null || v.X < 0 || v.Y < 0 || v.X > 100000 || v.Y > 100000) ||
                        graph.Edges.Any(e => e == null || e.From < 0 || e.To < 0 || e.From == e.To ||
                            e.From >= graph.Vertices.Count || e.To >= graph.Vertices.Count || e.Weight < 1 || e.Weight > 999))
                        throw new InvalidDataException("Неверные данные графа.");
                    _graph = graph;
                    _first = _second = -1;
                    Changed();
                }
                catch (Exception ex) when (ex is IOException || ex is InvalidOperationException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

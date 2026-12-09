using System.Collections.Generic;
using System.Drawing;

namespace DrawingApp.Models
{
    /// <summary>
    /// Рисунок: название, цвет неба (фона) и список фигур.
    /// </summary>
    public class SceneModel
    {
        public string Name { get; set; }
        public Color BackColor { get; set; } = Color.White;
        public List<ShapeModel> Shapes { get; set; } = new List<ShapeModel>();
    }
}

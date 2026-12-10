using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GraphEditor.Business.Models
{
    /// <summary>
    /// Вид фигуры. Любая фигура вписана в свой прямоугольник, поэтому перемещается и меняет размер одинаково.
    /// </summary>
    public enum ShapeType
    {
        Rectangle,
        Ellipse,
        Triangle,
        RightTriangle,
        Diamond,
        Pentagon,
        Hexagon,
        Star,
    }
}

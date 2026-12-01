using GraphEditor.Business.Models;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GraphEditor.ViewModels
{
    internal class RectangleViewModel
    {
        private const int MarkerSize = 8;

        public Rectangle Rectangle { get; set; }

        public ShapeType ShapeType { get; set; }

        public Color FillColor { get; set; }

        public Color BorderColor { get; set; }

        public IEnumerable<MarkerViewModel> Markers
        {
            get
            {
                int half = MarkerSize / 2;
                int midX = Rectangle.Left + Rectangle.Width / 2 - half;
                int midY = Rectangle.Top + Rectangle.Height / 2 - half;
                int left = Rectangle.Left - half;
                int right = Rectangle.Right - half;
                int top = Rectangle.Top - half;
                int bottom = Rectangle.Bottom - half;

                return new[]
                {
                    new MarkerViewModel { EditMode = EditMode.ResizeTL, Cursor = Cursors.SizeNWSE, Rectangle = new Rectangle(left, top, MarkerSize, MarkerSize) },
                    new MarkerViewModel { EditMode = EditMode.ResizeT,  Cursor = Cursors.SizeNS,   Rectangle = new Rectangle(midX, top, MarkerSize, MarkerSize) },
                    new MarkerViewModel { EditMode = EditMode.ResizeTR, Cursor = Cursors.SizeNESW, Rectangle = new Rectangle(right, top, MarkerSize, MarkerSize) },
                    new MarkerViewModel { EditMode = EditMode.ResizeR,  Cursor = Cursors.SizeWE,   Rectangle = new Rectangle(right, midY, MarkerSize, MarkerSize) },
                    new MarkerViewModel { EditMode = EditMode.ResizeBR, Cursor = Cursors.SizeNWSE, Rectangle = new Rectangle(right, bottom, MarkerSize, MarkerSize) },
                    new MarkerViewModel { EditMode = EditMode.ResizeB,  Cursor = Cursors.SizeNS,   Rectangle = new Rectangle(midX, bottom, MarkerSize, MarkerSize) },
                    new MarkerViewModel { EditMode = EditMode.ResizeBL, Cursor = Cursors.SizeNESW, Rectangle = new Rectangle(left, bottom, MarkerSize, MarkerSize) },
                    new MarkerViewModel { EditMode = EditMode.ResizeL,  Cursor = Cursors.SizeWE,   Rectangle = new Rectangle(left, midY, MarkerSize, MarkerSize) },
                };
            }
        }

        public static RectangleViewModel FromBusiness(RectangleModel model) =>
            new RectangleViewModel
            {
                Rectangle = new Rectangle(model.Left, model.Top, model.Width, model.Height),
                ShapeType = model.ShapeType,
                FillColor = model.FillColor,
                BorderColor = model.BorderColor,
            };
    }
}

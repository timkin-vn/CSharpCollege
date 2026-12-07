using System.Drawing;
using VectorRender2P2.CoreModels;
using VectorRender2P2.RenderingCore;

namespace VectorRender2P2.EngineServices
{
    internal class BlueprintFactory
    {
        private readonly int _mode;
        public ShapeBox SceneLimits { get; }

        public BlueprintFactory(int mode)
        {
            _mode = mode;
            SceneLimits = new ShapeBox { MinX = -5, MinY = -1, SizeW = 20, SizeH = 16 };
        }

        public void ExecuteDraw(SceneCanvas canvas)
        {
            var layoutPen = new Pen(Color.FromArgb(30, 30, 30), 3);
            if (_mode == 1) DrawStructure(canvas, layoutPen);
            else if (_mode == 2) DrawNature(canvas, layoutPen);
            else if (_mode == 3) DrawTransport(canvas, layoutPen);
            else DrawMarine(canvas, layoutPen);
        }

        private void DrawStructure(SceneCanvas c, Pen p)
        {
            c.RenderBlock(p, Brushes.Bisque, new ShapeBox { MinX = 0, MinY = 0, SizeW = 8, SizeH = 6 });
            c.RenderMesh(p, Brushes.Firebrick, new[] {
                new Node2D { Horizontal = -1, Vertical = 6 },
                new Node2D { Horizontal = 4, Vertical = 10 },
                new Node2D { Horizontal = 9, Vertical = 6 }
            });
            c.RenderBlock(p, Brushes.SaddleBrown, new ShapeBox { MinX = 3, MinY = 0, SizeW = 2, SizeH = 3 });
            c.RenderBlock(p, Brushes.LightSkyBlue, new ShapeBox { MinX = 1, MinY = 3, SizeW = 2, SizeH = 2 });
            c.RenderBlock(p, Brushes.LightSkyBlue, new ShapeBox { MinX = 5, MinY = 3, SizeW = 2, SizeH = 2 });
        }

        private void DrawNature(SceneCanvas c, Pen p)
        {
            c.RenderBlock(p, Brushes.SaddleBrown, new ShapeBox { MinX = 3.5, MinY = 0, SizeW = 2, SizeH = 5 });
            c.RenderOval(p, Brushes.ForestGreen, new ShapeBox { MinX = 1, MinY = 4, SizeW = 7, SizeH = 5 });
            c.RenderOval(p, Brushes.ForestGreen, new ShapeBox { MinX = 0, MinY = 7, SizeW = 5, SizeH = 4 });
            c.RenderOval(p, Brushes.ForestGreen, new ShapeBox { MinX = 4, MinY = 7, SizeW = 5, SizeH = 4 });
        }

        private void DrawTransport(SceneCanvas c, Pen p)
        {
            c.RenderBlock(p, Brushes.LightGray, new ShapeBox { MinX = 3, MinY = 2, SizeW = 4, SizeH = 8 });
            c.RenderMesh(p, Brushes.Red, new[] {
                new Node2D { Horizontal = 3, Vertical = 10 },
                new Node2D { Horizontal = 5, Vertical = 13 },
                new Node2D { Horizontal = 7, Vertical = 10 }
            });
            c.RenderMesh(p, Brushes.OrangeRed, new[] {
                new Node2D { Horizontal = 3, Vertical = 2 },
                new Node2D { Horizontal = 2, Vertical = 0 },
                new Node2D { Horizontal = 3.5, Vertical = 2 }
            });
            c.RenderMesh(p, Brushes.OrangeRed, new[] {
                new Node2D { Horizontal = 7, Vertical = 2 },
                new Node2D { Horizontal = 8, Vertical = 0 },
                new Node2D { Horizontal = 6.5, Vertical = 2 }
            });
            c.RenderOval(p, Brushes.SkyBlue, new ShapeBox { MinX = 4, MinY = 6, SizeW = 2, SizeH = 2 });
        }

        private void DrawMarine(SceneCanvas c, Pen p)
        {
            c.RenderMesh(p, Brushes.Peru, new[] {
                new Node2D { Horizontal = 0, Vertical = 2 },
                new Node2D { Horizontal = 10, Vertical = 2 },
                new Node2D { Horizontal = 8, Vertical = 0 },
                new Node2D { Horizontal = 2, Vertical = 0 }
            });
            c.RenderBlock(p, Brushes.SaddleBrown, new ShapeBox { MinX = 4.8, MinY = 2, SizeW = 0.4, SizeH = 8 });
            c.RenderMesh(p, Brushes.White, new[] {
                new Node2D { Horizontal = 5, Vertical = 9.5 },
                new Node2D { Horizontal = 5, Vertical = 3 },
                new Node2D { Horizontal = 9, Vertical = 6.2 }
            });
            c.RenderBlock(null, Brushes.LightBlue, new ShapeBox { MinX = -5, MinY = -1, SizeW = 20, SizeH = 1 });
        }
    }
}

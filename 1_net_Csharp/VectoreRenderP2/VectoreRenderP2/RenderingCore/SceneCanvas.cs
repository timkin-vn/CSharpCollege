using System.Drawing;
using System.Linq;
using VectorRender2P2.CoreModels;
using VectorRender2P2.RenderingCore;
using VectorRender2P2.EngineServices;


namespace VectorRender2P2.RenderingCore
{
    internal class SceneCanvas
    {
        private Graphics _context;
        public ViewportAdapter Adapter { get; private set; }

        public void RenderScene(Rectangle area, Graphics g, int index)
        {
            var creator = new BlueprintFactory(index);
            Adapter = new ViewportAdapter { ScreenFrame = area, VirtualFrame = creator.SceneLimits };
            Adapter.RealignAspects();

            _context = g;
            creator.ExecuteDraw(this);
            _context = null;
        }

        public void RenderOval(Pen p, Brush b, ShapeBox box)
        {
            var rect = Adapter.Transform(box);
            if (b != null) _context.FillEllipse(b, rect);
            if (p != null) _context.DrawEllipse(p, rect);
        }

        public void RenderBlock(Pen p, Brush b, ShapeBox box)
        {
            var rect = Adapter.Transform(box);
            if (b != null) _context.FillRectangle(b, rect);
            if (p != null) _context.DrawRectangle(p, rect);
        }

        public void RenderMesh(Pen p, Brush b, Node2D[] nodes)
        {
            var vertices = nodes.Select(n => Adapter.Transform(n)).ToArray();
            if (b != null) _context.FillPolygon(b, vertices);
            if (p != null) _context.DrawPolygon(p, vertices);
        }
    }
}

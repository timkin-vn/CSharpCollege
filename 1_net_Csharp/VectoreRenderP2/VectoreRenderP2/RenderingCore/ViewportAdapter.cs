using System.Drawing;
using VectorRender2P2.CoreModels;

namespace VectorRender2P2.RenderingCore
{
    internal class ViewportAdapter
    {
        public ShapeBox VirtualFrame { get; set; }
        public Rectangle ScreenFrame { get; set; }

        public void RealignAspects()
        {
            double virtualRatio = VirtualFrame.SizeW / VirtualFrame.SizeH;
            double screenRatio = (double)ScreenFrame.Width / ScreenFrame.Height;

            if (screenRatio > virtualRatio)
            {
                double adjustedWidth = VirtualFrame.SizeH * screenRatio;
                VirtualFrame.MinX -= (adjustedWidth - VirtualFrame.SizeW) * 0.5;
                VirtualFrame.SizeW = adjustedWidth;
            }
            else
            {
                double adjustedHeight = VirtualFrame.SizeW / screenRatio;
                VirtualFrame.MinY -= (adjustedHeight - VirtualFrame.SizeH) * 0.5;
                VirtualFrame.SizeH = adjustedHeight;
            }
        }

        public Point Transform(Node2D node)
        {
            int px = (int)((node.Horizontal - VirtualFrame.MinX) * ScreenFrame.Width / VirtualFrame.SizeW);
            int py = (int)((VirtualFrame.YMax - node.Vertical) * ScreenFrame.Height / VirtualFrame.SizeH);
            return new Point(px, py);
        }

        public Rectangle Transform(ShapeBox box)
        {
            int rx = (int)((box.MinX - VirtualFrame.MinX) * ScreenFrame.Width / VirtualFrame.SizeW);
            int ry = (int)((VirtualFrame.YMax - box.YMax) * ScreenFrame.Height / VirtualFrame.SizeH);
            int rw = (int)(box.SizeW * ScreenFrame.Width / VirtualFrame.SizeW);
            int rh = (int)(box.SizeH * ScreenFrame.Height / VirtualFrame.SizeH);
            return new Rectangle(rx, ry, rw, rh);
        }
    }
}

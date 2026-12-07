namespace VectorRender2P2.CoreModels
{
    internal class ShapeBox
    {
        public Node2D Anchor { get; set; } = new Node2D();
        public Dimension Extents { get; set; } = new Dimension();
        public double MinX { get => Anchor.Horizontal; set => Anchor.Horizontal = value; }
        public double MinY { get => Anchor.Vertical; set => Anchor.Vertical = value; }
        public double SizeW { get => Extents.Width; set => Extents.Width = value; }
        public double SizeH { get => Extents.Height; set => Extents.Height = value; }
        public double XMax => MinX + SizeW;
        public double YMax => MinY + SizeH;
    }
}

using System;
using System.Windows.Forms;
using VectorRender2P2.RenderingCore;

namespace VectorRender2P2
{
    public partial class MainRenderForm : Form
    {
        private int _currentGraphic = 1;

        public MainRenderForm()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += OnWindowKeyDown;
            this.Paint += OnWindowPaint;
            this.Resize += OnWindowResize;
            RefreshHeader();
        }

        private void OnWindowPaint(object sender, PaintEventArgs e)
        {
            var renderer = new SceneCanvas();
            renderer.RenderScene(this.ClientRectangle, e.Graphics, _currentGraphic);
        }

        private void OnWindowResize(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void OnWindowKeyDown(object sender, KeyEventArgs e)
        {
            int targetCode = -1;
            if (e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D4)
                targetCode = (int)e.KeyCode - (int)Keys.D0;
            else if (e.KeyCode >= Keys.NumPad1 && e.KeyCode <= Keys.NumPad4)
                targetCode = (int)e.KeyCode - (int)Keys.NumPad0;

            if (targetCode != -1)
            {
                _currentGraphic = targetCode;
                RefreshHeader();
                this.Invalidate();
            }
        }

        private void RefreshHeader()
        {
            this.Text = $"Векторная модель [{_currentGraphic}] • Нажимайте кнопки 1-4";
        }
    }
}

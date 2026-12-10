using Drawing.ViewServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Drawing
{
    public partial class DrawingForm : Form
    {
        private bool _showHarbor = true;

        public DrawingForm()
        {
            InitializeComponent();
            DoubleBuffered = true;
            var menu = new ContextMenuStrip();
            menu.Items.Add("Маяк", null, (sender, args) => { _showHarbor = true; Invalidate(); });
            menu.Items.Add("Поезд", null, (sender, args) => { _showHarbor = false; Invalidate(); });
            ContextMenuStrip = menu;
            Text = "Рисунок · выбор композиции правой кнопкой мыши";
        }

        private void DrawingForm_Paint(object sender, PaintEventArgs e)
        {
            var painter = new Painter();
            painter.Paint(ClientRectangle, e.Graphics, _showHarbor);
        }

        private void DrawingForm_Resize(object sender, EventArgs e)
        {
            Refresh();
        }
    }
}

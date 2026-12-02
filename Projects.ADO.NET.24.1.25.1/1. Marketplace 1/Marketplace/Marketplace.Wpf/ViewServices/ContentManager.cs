using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Marketplace.Wpf.ViewServices
{
    public class ContentManager
    {
        public MainWindow MainWindow { get; set; }

        public void SetContent(UserControl userControl)
        {
            MainWindow.SetMainContent(userControl);
        }
    }
}

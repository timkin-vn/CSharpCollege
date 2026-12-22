using Marketplace.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Marketplace.Wpf.ViewServices
{
    public class ContentManager
    {
        private MainWindow _mainWindow;

        public MainWindow MainWindow { set => _mainWindow = value; }

        public void SetContent(UserControl userControl)
        {
            _mainWindow.SetMainContent(userControl);
        }

        public Client Client { get; set; }
    }
}

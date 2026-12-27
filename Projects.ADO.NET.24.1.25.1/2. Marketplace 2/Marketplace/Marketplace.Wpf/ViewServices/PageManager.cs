using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using Marketplace.Wpf.Views;

namespace Marketplace.Wpf.ViewServices
{
    public class PageManager
    {
        public SimplePage SimplePage { get; set; }

        public void SetContent(Page page)
        {
            SimplePage.SetContent(page);
        }
    }
}

using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.ViewModels;
using Marketplace.Wpf.Views;
using System.Windows.Controls;

namespace Marketplace.Wpf.ViewServices;

public class ContentManager(IProductService products,IOrderService orders)
{
    public MainWindow MainWindow { private get; set; } = null!;
    public void SetContent(UserControl page) => MainWindow.SetMainContent(page);

    public void OpenShop(Client? client)
    {
        // A fresh view model keeps baskets separate between sessions.
        SetContent(new ShopPage { DataContext=new ShopViewModel(products,orders,client) });
    }
}

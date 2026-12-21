using Marketplace.Wpf.ViewServices;
using Marketplace.Wpf.Views;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;

namespace Marketplace.Wpf.ViewModels;

public class MainWindowViewModel(ContentManager content, StartPage start) : ViewModelBase
{
    public RelayCommand ToMainPage { get; } = new(()=>content.SetContent(start));
}

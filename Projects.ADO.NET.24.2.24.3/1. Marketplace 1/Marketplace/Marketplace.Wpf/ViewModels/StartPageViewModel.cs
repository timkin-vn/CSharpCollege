using Marketplace.Wpf.ViewServices;
using Marketplace.Wpf.Views;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;

namespace Marketplace.Wpf.ViewModels;

public class StartPageViewModel(ContentManager content,ClientLoginPage login,ClientRegistrationPage registration) : ViewModelBase
{
    public RelayCommand ToClientLoginPage { get; } = new(()=>content.SetContent(login));
    public RelayCommand Register { get; } = new(()=>content.SetContent(registration));
    public RelayCommand Admin { get; } = new(()=>content.OpenShop(null));
}

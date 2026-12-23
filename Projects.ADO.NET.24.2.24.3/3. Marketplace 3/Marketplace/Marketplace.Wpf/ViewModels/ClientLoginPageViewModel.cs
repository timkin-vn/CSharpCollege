using Marketplace.Wpf.ViewServices;
using Marketplace.Wpf.Views;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;

namespace Marketplace.Wpf.ViewModels;

public class ClientLoginPageViewModel(ContentManager content,IClientService clients,ClientRegistrationPage registration) : ViewModelBase
{
    internal Func<bool>? CreateNewClientQuestion;
    public string ClientLogin { get; set; } = "";
    public RelayCommand CheckUserLogin => new(Check);

    void Check()
    {
        if(string.IsNullOrWhiteSpace(ClientLogin)) throw new ArgumentException("Введите логин.");
        var client=clients.GetByLogin(ClientLogin.Trim());
        if(client!=null) content.OpenShop(client);
        else if(CreateNewClientQuestion?.Invoke()==true)
        {
            if (registration.DataContext is ClientRegistrationPageViewModel vm) vm.SetLogin(ClientLogin.Trim());
            content.SetContent(registration);
        }
        else return;
        ClientLogin="";
        OnPropertyChanged(nameof(ClientLogin));
    }
}

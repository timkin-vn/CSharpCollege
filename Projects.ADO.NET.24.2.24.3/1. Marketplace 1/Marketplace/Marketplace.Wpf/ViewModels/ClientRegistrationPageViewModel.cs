using Marketplace.Wpf.ViewServices;
using Marketplace.Wpf.Views;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.Contracts.Services;

namespace Marketplace.Wpf.ViewModels;

public class ClientRegistrationPageViewModel(ContentManager content,IClientService clients) : ViewModelBase
{
    public string Login { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Address { get; set; } = "";
    public Action<string>? ErrorMessage { get; set; }
    public RelayCommand CreateClientCommand => new(Create);

    public void SetLogin(string login)
    {
        Login=login;
        FirstName=LastName=Address="";
        OnPropertyChanged(string.Empty);
    }

    void Create()
    {
        if(new[]{Login,FirstName,LastName,Address}.Any(string.IsNullOrWhiteSpace))
        {
            ErrorMessage?.Invoke("Заполните все поля.");
            return;
        }
        if(clients.GetByLogin(Login.Trim())!=null)
        {
            ErrorMessage?.Invoke("Этот логин уже занят.");
            return;
        }
        var client=new Client {Login=Login.Trim(),FirstName=FirstName.Trim(),LastName=LastName.Trim(),Address=Address.Trim()};
        client.Id=clients.Create(client);
        SetLogin("");
        content.OpenShop(client);
    }
}

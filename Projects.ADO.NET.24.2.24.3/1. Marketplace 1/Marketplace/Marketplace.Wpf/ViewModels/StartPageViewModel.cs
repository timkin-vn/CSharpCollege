using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Wpf.ViewModels
{
    public class StartPageViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;

        private readonly ClientLoginPage _clientLoginPage;

        private readonly AdminLoginPage _adminLoginPage;

        private RelayCommand _toClientLoginPage;

        private RelayCommand _toAdminLoginPage;

        public StartPageViewModel() { }

        public StartPageViewModel(ContentManager contentManager, ClientLoginPage clientLoginPage, AdminLoginPage adminLoginPage)
        {
            _contentManager = contentManager;
            _clientLoginPage = clientLoginPage;
            _adminLoginPage = adminLoginPage;
        }

        public RelayCommand ToClientLoginPage => _toClientLoginPage ??
            (_toClientLoginPage = new RelayCommand(() => _contentManager.SetContent(_clientLoginPage)));

        public RelayCommand ToAdminLoginPage => _toAdminLoginPage ??
            (_toAdminLoginPage = new RelayCommand(() => _contentManager.SetContent(_adminLoginPage)));
    }
}

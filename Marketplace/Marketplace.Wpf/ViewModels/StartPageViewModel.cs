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

        private RelayCommand _toClientLoginPage;

        public StartPageViewModel() { }

        public StartPageViewModel(ContentManager contentManager, ClientLoginPage clientLoginPage)
        {
            _contentManager = contentManager;
            _clientLoginPage = clientLoginPage;
        }

        public RelayCommand ToClientLoginPage => _toClientLoginPage ??
            (_toClientLoginPage = new RelayCommand(() => _contentManager.SetContent(_clientLoginPage)));
    }
}

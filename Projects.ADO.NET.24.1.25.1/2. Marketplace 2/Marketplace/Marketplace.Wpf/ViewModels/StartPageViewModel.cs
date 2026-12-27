using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Wpf.ViewModels
{
    public class StartPageViewModel
    {
        private readonly ContentManager _contentManager;

        private readonly UserLoginPage _userLoginPage;
        private readonly AdministratorLoginPage _administratorLoginPage;

        private RelayCommand _toUserLoginPage;
        private RelayCommand _toAdministratorLoginPage;

        public StartPageViewModel() { }

        public StartPageViewModel(ContentManager contentManager, UserLoginPage userLoginPage, AdministratorLoginPage administratorLoginPage)
        {
            _contentManager = contentManager;
            _userLoginPage = userLoginPage;
            _administratorLoginPage = administratorLoginPage;
        }

        public RelayCommand ToUserLoginPage => _toUserLoginPage ??
            (_toUserLoginPage = new RelayCommand(() => _contentManager.SetContent(_userLoginPage)));

        public RelayCommand ToAdministratorLoginPage => _toAdministratorLoginPage ??=
            new RelayCommand(() => _contentManager.SetContent(_administratorLoginPage));
    }
}

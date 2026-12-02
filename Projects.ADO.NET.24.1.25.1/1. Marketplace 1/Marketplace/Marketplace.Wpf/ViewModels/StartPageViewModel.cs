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

        private RelayCommand _toUserLoginPage;

        public StartPageViewModel() { }

        public StartPageViewModel(ContentManager contentManager, UserLoginPage userLoginPage)
        {
            _contentManager = contentManager;
            _userLoginPage = userLoginPage;
        }

        public RelayCommand ToUserLoginPage => _toUserLoginPage ??
            (_toUserLoginPage = new RelayCommand(() => _contentManager.SetContent(_userLoginPage)));
    }
}

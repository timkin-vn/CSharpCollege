using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;

        private readonly StartPage _startPage;

        private RelayCommand _toMainPage;

        public MainWindowViewModel() { }

        public MainWindowViewModel(ContentManager contentManager, StartPage startPage)
        {
            _contentManager = contentManager;
            _startPage = startPage;
        }

        public RelayCommand ToMainPage => _toMainPage ??
            (_toMainPage = new RelayCommand(() => _contentManager.SetContent(_startPage)));
    }
}

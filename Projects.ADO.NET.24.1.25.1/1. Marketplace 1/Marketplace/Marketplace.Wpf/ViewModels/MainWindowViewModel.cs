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

        private RelayCommand _toStartPage;

        public MainWindowViewModel() { }

        public MainWindowViewModel(ContentManager contentManager, StartPage startPage)
        {
            _contentManager = contentManager;
            _startPage = startPage;
        }

        public RelayCommand ToStartPage => _toStartPage ??
            (_toStartPage = new RelayCommand(() => _contentManager.SetContent(_startPage)));
    }
}

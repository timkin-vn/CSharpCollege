using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Marketplace.Wpf.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private readonly ContentManager _contentManager;

        private readonly StartPage _startPage;

        private readonly IServiceProvider _serviceProvider;
        readonly ApplicationData _applicationData;

        private RelayCommand _toStartPage;

        private RelayCommand _orderShow;

        public MainWindowViewModel() { }

        public MainWindowViewModel(ContentManager contentManager, StartPage startPage, IServiceProvider serviceProvider, ApplicationData applicationData)
        {
            _contentManager = contentManager;
            _startPage = startPage;
            _serviceProvider = serviceProvider;
            _applicationData = applicationData;
        }

        public RelayCommand ToStartPage => _toStartPage ??
            (_toStartPage = new RelayCommand(() => _contentManager.SetContent(_startPage)));

        public RelayCommand OrderShow => _orderShow ??= new RelayCommand(() =>
        {
            if(_applicationData == null || _applicationData.Client == null)
            {
                MessageBox.Show("Клиента пока нет, открыть заказ невозможно", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var orderWindow = _serviceProvider.GetRequiredService<OrderWindow>();
            orderWindow.Show();
        });
    }
}

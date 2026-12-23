using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using Marketplace.Wpf.ViewServices;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Marketplace.Wpf.ViewModels
{
    public class OrdersPageViewModel : ViewModelBase
    {
        private readonly IOrderService _orderService;
        private readonly ApplicationData _appData;

        public ObservableCollection<OrderDto> Orders { get; } = new();

        public ICommand RefreshCommand { get; }

        public OrdersPageViewModel(IOrderService orderService, ApplicationData appData)
        {
            _orderService = orderService;
            _appData = appData;

            RefreshCommand = new RelayCommand(LoadOrders);
            LoadOrders();
        }

        public void LoadOrders()
        {
            Orders.Clear();
            if (_appData.Client == null) return;

            var list = _orderService.GetClientOrders(_appData.Client.Id);
            foreach (var order in list)
            {
                Orders.Add(order);
            }
        }
    }
}
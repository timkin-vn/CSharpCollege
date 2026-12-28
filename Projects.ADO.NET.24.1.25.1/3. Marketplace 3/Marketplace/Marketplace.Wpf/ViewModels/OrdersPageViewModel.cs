using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using Marketplace.Wpf.ViewServices;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Marketplace.Wpf.ViewModels
{
    public class OrderCardItem
    {
        public OrderDto Order { get; set; }
        public int Id => Order.Id;
        public DateTime CreatedAt => Order.CreatedAt;
        public decimal TotalCost => Order.TotalCost;
        public System.Collections.Generic.IEnumerable<OrderProductDto> Products => Order.Products;

        public string ClientInfo => Order.Client != null
            ? $"Покупатель: {Order.Client.FirstName} {Order.Client.LastName} (@{Order.Client.Login}) • Адрес: {Order.Client.Address}"
            : $"Покупатель ID: {Order.ClientId}";

        public int CurrentStatusId => Order.Statuses?.LastOrDefault()?.Status?.Id ?? 1;

        public string CurrentStatusName => CurrentStatusId switch
        {
            1 => "Создан",
            2 => "Оплачен",
            3 => "В пути",
            4 => "Доставлен",
            5 => "Отменён",
            _ => "Создан"
        };

        public bool IsStep1Done => CurrentStatusId >= 1 && CurrentStatusId != 5;
        public bool IsStep2Done => CurrentStatusId >= 2 && CurrentStatusId != 5;
        public bool IsStep3Done => CurrentStatusId >= 3 && CurrentStatusId != 5;
        public bool IsStep4Done => CurrentStatusId >= 4 && CurrentStatusId != 5;
        public bool CanAdvance => CurrentStatusId >= 1 && CurrentStatusId < 4;
    }

    public class OrdersPageViewModel : ViewModelBase
    {
        private readonly IOrderService _orderService;
        private readonly IOrderRepository _orderRepository;
        private readonly ApplicationData _appData;

        public ObservableCollection<OrderCardItem> Orders { get; } = new();

        public ICommand RefreshCommand { get; }
        public ICommand NextStatusCommand { get; }

        public OrdersPageViewModel(IOrderService orderService, IOrderRepository orderRepository, ApplicationData appData)
        {
            _orderService = orderService;
            _orderRepository = orderRepository;
            _appData = appData;

            RefreshCommand = new RelayCommand(LoadOrders);

            NextStatusCommand = new ParamCommand(param =>
            {
                if (param is OrderCardItem card && card.CanAdvance)
                {
                    try
                    {
                        int nextStatusId = card.CurrentStatusId + 1;
                        _orderRepository.AddOrderStatus(new OrderStatusDto
                        {
                            OrderId = card.Id,
                            Date = DateTime.UtcNow,
                            Status = new StatusDto { Id = nextStatusId }
                        });
                        LoadOrders();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка смены статуса: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            });

            LoadOrders();
        }

        public void LoadOrders()
        {
            Orders.Clear();
            if (_appData.Client == null) return;

            var list = _orderService.GetClientOrders(_appData.Client.Id);
            foreach (var order in list)
            {
                Orders.Add(new OrderCardItem { Order = order });
            }
        }

        private class ParamCommand : ICommand
        {
            private readonly Action<object?> _execute;
            public ParamCommand(Action<object?> execute) => _execute = execute;
            public event EventHandler? CanExecuteChanged;
            public bool CanExecute(object? parameter) => true;
            public void Execute(object? parameter) => _execute(parameter);
        }
    }
}

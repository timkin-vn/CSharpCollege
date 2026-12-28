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
    public class CartPageViewModel : ViewModelBase
    {
        private readonly IOrderService _orderService;
        private readonly ApplicationData _appData;

        public ObservableCollection<OrderProductDto> Items => _appData.CartItems;

        public decimal TotalCost => Items.Sum(i => i.Price * i.Count);
        public int TotalCount => Items.Sum(i => i.Count);
        public bool IsCartEmpty => !Items.Any();

        public ICommand IncreaseCommand { get; }
        public ICommand DecreaseCommand { get; }
        public ICommand RemoveCommand { get; }
        public ICommand CheckoutCommand { get; }

        public CartPageViewModel(IOrderService orderService, ApplicationData appData)
        {
            _orderService = orderService;
            _appData = appData;

            IncreaseCommand = new ParamCommand(param =>
            {
                if (param is OrderProductDto item)
                {
                    item.Count++;
                    RefreshTotals();
                }
            });

            DecreaseCommand = new ParamCommand(param =>
            {
                if (param is OrderProductDto item)
                {
                    if (item.Count > 1)
                        item.Count--;
                    else
                        Items.Remove(item);

                    RefreshTotals();
                }
            });

            RemoveCommand = new ParamCommand(param =>
            {
                if (param is OrderProductDto item)
                {
                    Items.Remove(item);
                    RefreshTotals();
                }
            });

            CheckoutCommand = new RelayCommand(PlaceOrder);
        }

        private void PlaceOrder()
        {
            if (IsCartEmpty)
            {
                MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_appData.Client == null)
            {
                MessageBox.Show("Сначала войдите в систему.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int orderId = _orderService.PlaceOrder(_appData.Client.Id, Items);
                _appData.ClearCart();
                RefreshTotals();
                MessageBox.Show($"Заказ №{orderId} успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void RefreshTotals()
        {
            var temp = Items.ToList();
            Items.Clear();
            foreach (var i in temp) Items.Add(i);

            OnPropertyChanged(nameof(TotalCost));
            OnPropertyChanged(nameof(TotalCount));
            OnPropertyChanged(nameof(IsCartEmpty));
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

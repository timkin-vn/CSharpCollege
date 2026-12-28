using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Services;
using Marketplace.Wpf.Models;
using Marketplace.Wpf.Views;
using Marketplace.Wpf.ViewServices;

namespace Marketplace.Wpf.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        private readonly IOrderService _orderService;
        private readonly ApplicationData _applicationData;

        public OrderViewModel(IOrderService orderService, ApplicationData applicationData)
        {
            _orderService = orderService;
            _applicationData = applicationData;
        }

        public OrderViewModel()
        {
            
        }

        public ObservableCollection<Order> Orders
        {
            get
            {
                if (_orderService == null || _applicationData == null || _applicationData.Client == null) return new ObservableCollection<Order>();
                return new ObservableCollection<Order>(_orderService.GetOrdersByClientId(_applicationData.Client.Id));
            }
        }

        private TypeCommand<Order> _partCommand;
        public TypeCommand<Order> PartCommand => _partCommand ??= new TypeCommand<Order>(o =>
        {
            var status = o.Statuses.Last().Status.StatusValue;
            var newStatus = status switch
            {
                OrderStatusEnum.Created => OrderStatusEnum.Paid,
                OrderStatusEnum.Paid => OrderStatusEnum.Delivering,
                OrderStatusEnum.Delivering => OrderStatusEnum.Delivered,
                _ => throw new Exception()
            };
            if(status == OrderStatusEnum.Created)
            {
                var dialog = new SelectDialog();
                var result = dialog.ShowDialog();
                if(result == false)
                {
                    _orderService.AddOrderStatus(new OrderStatus
                    {
                        Status = new OrderEnumConverter(OrderStatusEnum.PaymentRefused),
                        Date = DateTime.Now,
                        OrderId = o.Id,
                    });
                    PartCommand.OnCanExecuteChanged();
                    OnPropertyChanged(nameof(Orders));
                    return;
                }
            }
            _orderService.AddOrderStatus(new OrderStatus
            {
                Status = new OrderEnumConverter(newStatus),
                Date = DateTime.Now,
                OrderId = o.Id,
            });
            PartCommand.OnCanExecuteChanged();
            OnPropertyChanged(nameof(Orders));
        }, o =>
        {
            if (o.Statuses.Count() <= 0) return false;
            var last = o.Statuses.Last().Status.StatusValue;
            return last is OrderStatusEnum.Created or OrderStatusEnum.Paid or OrderStatusEnum.Delivering;
        });
    }
}

using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Business.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;

        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
    }
}

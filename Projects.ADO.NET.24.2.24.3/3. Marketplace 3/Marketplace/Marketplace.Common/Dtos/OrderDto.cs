using Marketplace.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class OrderDto
    {
        public int Id { get; set; }

        public int ClientId => Client.Id;

        public ClientDto Client { get; set; } = new();

        public decimal TotalCost { get; set; }

        public DateTime CreatedAt { get; set; }

        public IEnumerable<OrderStatusDto> Status { get; set; } = [];

        public IEnumerable<OrderProductDto> Products { get; set; } = [];
    }
}

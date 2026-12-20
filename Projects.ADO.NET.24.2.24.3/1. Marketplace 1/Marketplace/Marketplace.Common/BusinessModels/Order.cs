using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class Order
    {
        public int Id { get; set; }

        public Client Client { get; set; } = new();

        public decimal TotalCost { get; set; }

        public DateTime CreatedAt { get; set; }

        public IEnumerable<OrderStatus> Status { get; set; } = [];

        public IEnumerable<OrderProduct> Products { get; set; } = [];
    }
}

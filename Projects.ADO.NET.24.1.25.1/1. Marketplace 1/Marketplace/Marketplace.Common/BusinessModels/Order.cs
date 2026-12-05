using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class Order
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public Client? Client { get; set; }

        public DateTime CreatedAt { get; set; }

        public decimal TotalCost { get; set; }

        public IEnumerable<OrderStatus> Statuses { get; set; }

        public IEnumerable<OrderProduct> Products { get; set; }
    }
}

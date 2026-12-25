using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class Order
    {
        public int Id { get; set; }

        public Client Client { get; set; }

        public decimal TotalCost { get; set; }

        public DateTime CreatedAt { get; set; }

        public string DeliveryAddress { get; set; } = string.Empty;

        public string StatusName { get; set; } = string.Empty;

        public Marketplace.Common.BusinessModels.Enums.OrderStatusEnum CurrentStatus { get; set; }

        public DateTime? InvoiceIssuedAt { get; set; }

        public DateTime? PaidAt { get; set; }

        public string ClientName { get; set; } = string.Empty;

        public IEnumerable<OrderStatus> Status { get; set; }

        public IEnumerable<OrderProduct> Products { get; set; }
    }
}

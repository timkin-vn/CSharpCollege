using Marketplace.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class OrderDto
    {
        public int Id { get; set; }

        public ClientDto Client { get; set; }

        public decimal TotalCost { get; set; }

        public DateTime CreatedAt { get; set; }

        public string DeliveryAddress { get; set; } = string.Empty;

        public string StatusName { get; set; } = string.Empty;

        public Marketplace.Common.BusinessModels.Enums.OrderStatusEnum CurrentStatus { get; set; }

        public DateTime? InvoiceIssuedAt { get; set; }

        public DateTime? PaidAt { get; set; }

        public IEnumerable<OrderStatusDto> Status { get; set; }

        public IEnumerable<OrderProductDto> Products { get; set; }
    }
}

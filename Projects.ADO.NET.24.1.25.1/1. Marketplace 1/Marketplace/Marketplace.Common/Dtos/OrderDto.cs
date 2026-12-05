using Marketplace.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class OrderDto
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public ClientDto? Client { get; set; }

        public DateTime CreatedAt { get; set; }

        public decimal TotalCost { get; set; }

        public IEnumerable<OrderStatusDto> Statuses { get; set; }

        public IEnumerable<OrderProductDto> Products { get; set; }
    }
}

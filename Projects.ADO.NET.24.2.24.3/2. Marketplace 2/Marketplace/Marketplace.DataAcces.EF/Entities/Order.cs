using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAcces.EF.Entities
{
    public class Order
    {
        public int Id { get; set; }

        public int ClientId { get; set; }

        public decimal TotalCost { get; set; }

        public DateTime CreatedAt { get; set; }
        public string DeliveryAddress { get; set; } = string.Empty;

        public Client Client { get; set; }

        public List<OrderProduct> Products { get; set; }

        public List<OrderStatus> Statuses { get; set; }
    }
}

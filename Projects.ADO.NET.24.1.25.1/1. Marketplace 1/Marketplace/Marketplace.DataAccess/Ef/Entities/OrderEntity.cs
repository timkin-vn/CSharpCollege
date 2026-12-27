using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Ef.Entities
{
    public class OrderEntity
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public DateTime Created { get; set; }
        public decimal TotalCost { get; set; }

        public ClientEntity? Client { get; set; }
        public List<OrderProductEntity> Products { get; set; } = new();
        public List<OrderStatusEntity> Statuses { get; set; } = new();
    }
}
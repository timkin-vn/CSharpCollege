using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.Ef.Entities
{
    public class OrderProductEntity
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }

        public ProductEntity? Product { get; set; }
    }
}
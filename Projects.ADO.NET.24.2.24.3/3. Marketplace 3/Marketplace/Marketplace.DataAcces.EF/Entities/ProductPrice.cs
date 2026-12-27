using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAcces.EF.Entities
{
    public class ProductPrice
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public decimal Price { get; set; }

        public DateOnly Date { get; set; }

        public Product Product { get; set; } = null!;
    }
}

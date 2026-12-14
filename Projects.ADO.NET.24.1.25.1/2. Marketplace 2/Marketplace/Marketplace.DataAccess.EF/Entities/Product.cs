using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.DataAccess.EF.Entities
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public int CategoryId { get; set; }

        public ProductCategory Category { get; set; }

        public List<ProductCount> ProductCounts { get; set; }

        public List<ProductPrice> ProductPrices { get; set; }
    }
}

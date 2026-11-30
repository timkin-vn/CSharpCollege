using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public ProductCategory Category { get; set; }

        public IEnumerable<ProductPrice> Prices { get; set; }

        public IEnumerable<ProductCount> Counts { get; set; }
    }
}

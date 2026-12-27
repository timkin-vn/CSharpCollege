using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.BusinessModels
{
    public class Product
    {
        public ProductCount? LastCount => Counts.OrderByDescending(c => c.Date).ThenByDescending(c => c.Id).FirstOrDefault();
        public decimal CurrentPrice => Prices.OrderByDescending(p => p.Date).ThenByDescending(p => p.Id).FirstOrDefault()?.Price ?? 0;
        public int Stock => LastCount?.Count ?? 0;
        public bool Available => Stock > 0 && CurrentPrice > 0;
        public int Id { get; set; }
        public int? ExpectedStockId { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public ProductCategory Category { get; set; } = new();

        public IEnumerable<ProductPrice> Prices { get; set; } = [];

        public IEnumerable<ProductCount> Counts { get; set; } = [];
    }
}

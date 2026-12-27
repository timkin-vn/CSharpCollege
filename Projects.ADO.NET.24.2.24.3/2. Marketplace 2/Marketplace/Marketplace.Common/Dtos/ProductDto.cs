using Marketplace.Common.BusinessModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Marketplace.Common.Dtos
{
    public class ProductDto
    {
        public int Id { get; set; }
        public int? ExpectedStockId { get; set; }

        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public ProductCategoryDto Category { get; set; } = new();

        public IEnumerable<ProductPriceDto> Prices { get; set; } = [];

        public IEnumerable<ProductCountDto> Counts { get; set; } = [];
    }
}

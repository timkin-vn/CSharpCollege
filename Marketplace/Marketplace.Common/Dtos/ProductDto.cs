using Marketplace.Common.BusinessModels;
using System.Collections.Generic;

namespace Marketplace.Common.Dtos
{
    public class ProductDto
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Sku { get; set; }

        public string Brand { get; set; }

        public string ImageUrl { get; set; }

        public ProductCategoryDto Category { get; set; }

        public IEnumerable<ProductPriceDto> Prices { get; set; }

        public IEnumerable<ProductCountDto> Counts { get; set; }
    }
}
using System.Collections.Generic;

namespace Marketplace.Common.BusinessModels
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        /// <summary>Артикул товара (SKU) — уникальный идентификатор для каталога.</summary>
        public string Sku { get; set; }

        /// <summary>Бренд производителя.</summary>
        public string Brand { get; set; }

        /// <summary>URL главного изображения товара.</summary>
        public string ImageUrl { get; set; }

        public ProductCategory Category { get; set; }

        public IEnumerable<ProductPrice> Prices { get; set; }

        public IEnumerable<ProductCount> Counts { get; set; }
    }
}
using System.Collections.Generic;

namespace Marketplace.DataAcces.EF.Entities
{
    /// <summary>
    /// Категория товара. Двухуровневая иерархия:
    /// родитель (ParentId = null) → подкатегория (ParentId = Id родителя).
    /// </summary>
    public class ProductCategory
    {
        public int Id { get; set; }

        public string Name { get; set; }

        /// <summary>Id родительской категории. null — категория верхнего уровня.</summary>
        public int? ParentId { get; set; }

        public ProductCategory Parent { get; set; }

        public ICollection<ProductCategory> Children { get; set; } = new List<ProductCategory>();
    }
}

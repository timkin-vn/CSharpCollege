using System.Collections.Generic;

namespace Marketplace.Common.BusinessModels
{
    /// <summary>
    /// Категория товара. Двухуровневая иерархия:
    /// родительская категория (ParentId = null) → подкатегория (ParentId = Id родителя).
    /// </summary>
    public class ProductCategory
    {
        public int Id { get; set; }

        public string Name { get; set; }

        /// <summary>Id родительской категории. null — категория верхнего уровня.</summary>
        public int? ParentId { get; set; }

        /// <summary>Родительская категория (заполняется при загрузке дерева).</summary>
        public ProductCategory Parent { get; set; }

        /// <summary>Подкатегории этой категории.</summary>
        public IEnumerable<ProductCategory> Children { get; set; }

        /// <summary>true — категория верхнего уровня, false — подкатегория.</summary>
        public bool IsRoot => ParentId == null;
    }
}

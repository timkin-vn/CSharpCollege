using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.Common.BusinessModels;

public class ProductFilter
{
    public const int DefaultLowStockThreshold = 5;

    public string? Search { get; set; }

    public int? CategoryId { get; set; }

    public bool? IsActive { get; set; }

    public bool OnlyLowStock { get; set; }

    public int LowStockThreshold { get; set; } = DefaultLowStockThreshold;

    public ProductSortField SortBy { get; set; } = ProductSortField.UpdatedAt;

    public bool Descending { get; set; } = true;
}

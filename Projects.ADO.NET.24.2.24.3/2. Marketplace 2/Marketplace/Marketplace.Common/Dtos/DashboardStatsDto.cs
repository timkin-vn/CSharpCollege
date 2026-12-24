namespace Marketplace.Common.Dtos;

public class DashboardStatsDto
{
    public int CategoriesCount { get; set; }

    public int ProductsCount { get; set; }

    public int ActiveProductsCount { get; set; }

    public int InactiveProductsCount { get; set; }

    public IEnumerable<ProductDto> LowStockProducts { get; set; } = new List<ProductDto>();

    public IEnumerable<ProductDto> RecentlyAddedProducts { get; set; } = new List<ProductDto>();

    public IEnumerable<ProductDto> RecentlyUpdatedProducts { get; set; } = new List<ProductDto>();
}

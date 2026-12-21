namespace Marketplace.Common.BusinessModels;

public class DashboardStats
{
    public int CategoriesCount { get; set; }

    public int ProductsCount { get; set; }

    public int ActiveProductsCount { get; set; }

    public int InactiveProductsCount { get; set; }

    public int LowStockThreshold { get; set; }

    public IEnumerable<Product> LowStockProducts { get; set; } = new List<Product>();

    public IEnumerable<Product> RecentlyAddedProducts { get; set; } = new List<Product>();

    public IEnumerable<Product> RecentlyUpdatedProducts { get; set; } = new List<Product>();
}

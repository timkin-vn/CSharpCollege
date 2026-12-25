using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.Wpf.ViewModels
{
    public record SortOption(string Title, ProductSortField Field, bool Descending);

    public record ProductCard(Product Product, string? Image);

    public record HomePage(string Greeting, IReadOnlyList<ProductCard> NewProducts);

    public class CatalogPage
    {
        public string Search { get; set; } = string.Empty;

        public IReadOnlyList<ProductCategory> Categories { get; set; } = new List<ProductCategory>();

        public ProductCategory? Category { get; set; }

        public IReadOnlyList<SortOption> SortOptions { get; } = new[]
        {
            new SortOption("Название А–Я", ProductSortField.Name, false),
            new SortOption("Название Я–А", ProductSortField.Name, true),
            new SortOption("Сначала дешёвые", ProductSortField.Price, false),
            new SortOption("Сначала дорогие", ProductSortField.Price, true),
        };

        public SortOption? Sort { get; set; }

        public IReadOnlyList<ProductCard> Products { get; set; } = new List<ProductCard>();

        public bool IsEmpty => Products.Count == 0;
    }

    public record CategoriesPage(IReadOnlyList<ProductCategory> Categories);

    public class ProductPage
    {
        public Product Product { get; set; } = new();

        public IReadOnlyList<string> Images { get; set; } = new List<string>();

        public string Quantity { get; set; } = "1";

        public bool InStock => Product.CurrentCount > 0;

        public string Availability => InStock ? $"В наличии: {Product.CurrentCount} шт." : "Нет в наличии";
    }

    public record CartPage(IReadOnlyList<CartItem> Items)
    {
        public bool IsEmpty => Items.Count == 0;

        public bool HasItems => Items.Count > 0;

        public decimal Total => Items.Sum(i => i.Total);
    }

    public class CheckoutPage
    {
        public IReadOnlyList<CartItem> Items { get; set; } = new List<CartItem>();

        public string Address { get; set; } = string.Empty;

        public decimal Total => Items.Sum(i => i.Total);
    }

    public record ProfilePage(ClientProfile Profile);

    public record OrdersPage(IReadOnlyList<Order> Orders)
    {
        public bool IsEmpty => Orders.Count == 0;
    }

    public record OrderPage(Order Order);
}

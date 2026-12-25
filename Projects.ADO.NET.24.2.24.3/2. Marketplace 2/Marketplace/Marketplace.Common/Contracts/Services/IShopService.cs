using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;

namespace Marketplace.Common.Contracts.Services;

public interface IShopService
{
    IReadOnlyList<ProductCategory> GetCategories();

    IReadOnlyList<Product> GetProducts(string? search, int? categoryId, ProductSortField sortBy, bool descending);

    Product? GetProduct(int productId);

    IReadOnlyList<CartItem> GetCart();

    bool AddToCart(int productId, int count);

    void SetCartCount(int productId, int count);

    void RemoveFromCart(int productId);

    void AcceptCurrentPrices();

    int PlaceOrder(string deliveryAddress, decimal expectedTotal);

    IReadOnlyList<Order> GetOrders();

    Order GetOrder(int orderId);
}

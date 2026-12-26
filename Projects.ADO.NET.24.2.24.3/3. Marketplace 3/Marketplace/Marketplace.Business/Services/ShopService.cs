using Marketplace.Business.Mapping;
using Marketplace.Common.BusinessModels;
using Marketplace.Common.BusinessModels.Enums;
using Marketplace.Common.Contracts.Repositories;
using Marketplace.Common.Contracts.Services;
using Marketplace.Common.Dtos;
using Marketplace.Common.Exceptions;

namespace Marketplace.Business.Services;

public class ShopService : IShopService
{
    private readonly IClientSession _session;
    private readonly ICartRepository _cart;
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly IProductMediaRepository _media;

    public ShopService(IClientSession session, ICartRepository cart, IOrderRepository orders,
        IProductRepository products, ICategoryRepository categories, IProductMediaRepository media)
    {
        _session = session;
        _cart = cart;
        _orders = orders;
        _products = products;
        _categories = categories;
        _media = media;
    }

    public IReadOnlyList<ProductCategory> GetCategories() =>
        _categories.GetAll(null, true).Select(c => CategoryMapper.FromDto(c)!).ToList();

    public IReadOnlyList<Product> GetProducts(string? search, int? categoryId, ProductSortField sortBy, bool descending)
    {
        var active = GetCategories().Select(c => c.Id).ToHashSet();
        var filter = new ProductFilter
        {
            Search = search,
            CategoryId = categoryId,
            IsActive = true,
            SortBy = sortBy,
            Descending = descending,
        };
        var products = _products.GetProducts(filter)
            .Where(p => active.Contains(p.Category.Id))
            .Select(p => ProductMapper.FromDto(p)!)
            .ToList();
        foreach (var product in products)
        {
            product.Images = GetImages(product.Id);
        }

        return products;
    }

    // Главное фото идёт первым.
    private List<ProductImage> GetImages(int productId) =>
        _media.GetImages(productId).Select(ProductMediaMapper.FromDto)
            .OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).ToList();

    public Product? GetProduct(int productId)
    {
        var product = ProductMapper.FromDto(_products.GetProductById(productId));
        if (product == null || !product.IsActive || GetCategories().All(c => c.Id != product.Category.Id))
        {
            return null;
        }

        product.Images = GetImages(productId);
        product.Characteristics = _media.GetCharacteristics(productId).Select(ProductMediaMapper.FromDto).ToList();
        return product;
    }

    public IReadOnlyList<CartItem> GetCart() => _cart.GetItems(_session.RequireClientId());

    public bool AddToCart(int productId, int count)
    {
        var clientId = _session.RequireClientId();
        var product = GetProduct(productId)
            ?? throw new ServiceValidationException("Товар недоступен.");
        var inCart = _cart.GetItems(clientId).FirstOrDefault(i => i.ProductId == productId)?.Count ?? 0;
        CheckCount(count, product.CurrentCount - inCart);
        return _cart.Add(clientId, productId, count, product.CurrentPrice);
    }

    public void SetCartCount(int productId, int count)
    {
        var clientId = _session.RequireClientId();
        var item = _cart.GetItems(clientId).FirstOrDefault(i => i.ProductId == productId)
            ?? throw new ServiceValidationException("Товара нет в корзине.");
        CheckCount(count, item.Stock);
        _cart.SetCount(clientId, productId, count);
    }

    public void RemoveFromCart(int productId) => _cart.Remove(_session.RequireClientId(), productId);

    public void AcceptCurrentPrices() => _cart.AcceptCurrentPrices(_session.RequireClientId());

    public int PlaceOrder(string deliveryAddress, decimal expectedTotal)
    {
        var clientId = _session.RequireClientId();
        var address = (deliveryAddress ?? string.Empty).Trim();
        if (address.Length is < 5 or > 300)
        {
            throw new ServiceValidationException("Укажите адрес доставки (от 5 до 300 символов).");
        }

        return _cart.PlaceOrder(clientId, address, expectedTotal);
    }

    public IReadOnlyList<Order> GetOrders() =>
        _orders.GetOrdersByClientId(_session.RequireClientId()).Select(ToModel).ToList();

    public Order GetOrder(int orderId)
    {
        var clientId = _session.RequireClientId();
        var order = _orders.GetOrder(orderId);
        if (order == null || order.Client.Id != clientId)
        {
            throw new UnauthorizedAccessException("Заказ не найден.");
        }

        return ToModel(order);
    }

    private static void CheckCount(int count, int available)
    {
        if (count < 1)
        {
            throw new ServiceValidationException("Количество должно быть не меньше 1.");
        }

        if (count > available)
        {
            throw new ServiceValidationException($"Недостаточно товара. Можно добавить: {Math.Max(available, 0)} шт.");
        }
    }

    internal static Order ToModel(OrderDto dto) => new()
    {
        Id = dto.Id,
        CreatedAt = dto.CreatedAt,
        TotalCost = dto.TotalCost,
        DeliveryAddress = dto.DeliveryAddress,
        StatusName = dto.StatusName,
        CurrentStatus = dto.CurrentStatus,
        InvoiceIssuedAt = dto.InvoiceIssuedAt,
        PaidAt = dto.PaidAt,
        ClientName = $"{dto.Client?.FirstName} {dto.Client?.LastName} ({dto.Client?.Login})",
        Products = (dto.Products ?? Enumerable.Empty<OrderProductDto>()).Select(p => new OrderProduct
        {
            Id = p.Id,
            OrderId = p.OrderId,
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Price = p.Price,
            Count = p.Count,
            Discount = p.Discount,
        }).ToList(),
    };
}

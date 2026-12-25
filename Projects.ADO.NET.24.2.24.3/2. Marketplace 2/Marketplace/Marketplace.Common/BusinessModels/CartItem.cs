namespace Marketplace.Common.BusinessModels;

public class CartItem
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    /// <summary>Цена, зафиксированная в момент добавления в корзину.</summary>
    public decimal Price { get; set; }

    public decimal CurrentPrice { get; set; }

    public int Count { get; set; }

    public int Stock { get; set; }

    public bool IsAvailable { get; set; }

    public decimal Total => Price * Count;

    public bool PriceChanged => Price != CurrentPrice;

    public string Warning =>
        !IsAvailable ? "Товар снят с продажи" :
        Count > Stock ? $"В наличии только {Stock} шт." :
        PriceChanged ? $"Цена изменилась: сейчас {CurrentPrice:N2} ₽" : string.Empty;
}

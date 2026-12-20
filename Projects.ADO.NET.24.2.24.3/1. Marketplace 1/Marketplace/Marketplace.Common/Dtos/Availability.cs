namespace Marketplace.Common.Dtos;

public sealed class Availability
{
    public int Stock { get; set; }
    public decimal Price { get; set; }

    public int Remaining(OrderProductDto item)
    {
        if (item.Price != Price || Price <= 0)
            throw new InvalidOperationException("Цена изменилась. Обновите корзину и проверьте сумму.");
        if (item.Count <= 0 || item.Count > Stock)
            throw new InvalidOperationException("Недостаточно товара на складе. Проверьте корзину.");
        return Stock - item.Count;
    }
}

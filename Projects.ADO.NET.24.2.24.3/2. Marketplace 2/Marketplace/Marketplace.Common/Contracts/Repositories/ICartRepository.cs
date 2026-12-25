using Marketplace.Common.BusinessModels;

namespace Marketplace.Common.Contracts.Repositories;

public interface ICartRepository
{
    IReadOnlyList<CartItem> GetItems(int clientId);

    /// <summary>Добавляет количество и фиксирует цену. Возвращает true, если цена уже лежащей позиции изменилась.</summary>
    bool Add(int clientId, int productId, int count, decimal price);

    void SetCount(int clientId, int productId, int count);

    void Remove(int clientId, int productId);

    void AcceptCurrentPrices(int clientId);

    /// <summary>Создаёт заказ из корзины в одной транзакции и возвращает его Id.</summary>
    int PlaceOrder(int clientId, string deliveryAddress, decimal expectedTotal);
}

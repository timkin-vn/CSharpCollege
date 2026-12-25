namespace Marketplace.Common.BusinessModels;

/// <summary>Скидка по сумме выкупленных (оплаченных) заказов.</summary>
public static class LoyaltyProgram
{
    public static int Percent(decimal redeemed) =>
        redeemed >= 100_000 ? 10 :
        redeemed >= 50_000 ? 5 :
        redeemed >= 10_000 ? 3 : 0;

    public static decimal UnitDiscount(decimal price, int percent) => Math.Round(price * percent / 100m, 2);

    public static decimal Total(IEnumerable<CartItem> items, int percent) =>
        items.Sum(i => (i.Price - UnitDiscount(i.Price, percent)) * i.Count);
}

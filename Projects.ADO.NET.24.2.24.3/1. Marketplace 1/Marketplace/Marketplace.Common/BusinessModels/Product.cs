namespace Marketplace.Common.BusinessModels;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ProductCategory Category { get; set; } = new ProductCategory();

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public IEnumerable<ProductPrice> Prices { get; set; } = new List<ProductPrice>();

    public IEnumerable<ProductCount> Counts { get; set; } = new List<ProductCount>();

    public IEnumerable<ProductImage> Images { get; set; } = new List<ProductImage>();

    public IEnumerable<ProductCharacteristic> Characteristics { get; set; } = new List<ProductCharacteristic>();

    /// <summary>Текущая цена = последняя запись в истории цен.</summary>
    public decimal CurrentPrice =>
        Prices?.OrderByDescending(p => p.Date).ThenByDescending(p => p.Id).FirstOrDefault()?.Price ?? 0m;

    /// <summary>Текущий остаток = последняя запись в истории остатков.</summary>
    public int CurrentCount =>
        Counts?.OrderByDescending(c => c.Date).ThenByDescending(c => c.Id).FirstOrDefault()?.Count ?? 0;
}

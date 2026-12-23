namespace Marketplace.Common.Dtos;

public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Sku { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ProductCategoryDto Category { get; set; } = new ProductCategoryDto();

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public IEnumerable<ProductPriceDto> Prices { get; set; } = new List<ProductPriceDto>();

    public IEnumerable<ProductCountDto> Counts { get; set; } = new List<ProductCountDto>();

    public IEnumerable<ProductImageDto> Images { get; set; } = new List<ProductImageDto>();

    public IEnumerable<ProductCharacteristicDto> Characteristics { get; set; } = new List<ProductCharacteristicDto>();
}

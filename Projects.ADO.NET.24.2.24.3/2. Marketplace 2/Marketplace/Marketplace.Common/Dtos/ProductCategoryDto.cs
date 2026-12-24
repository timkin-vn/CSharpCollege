namespace Marketplace.Common.Dtos;

public class ProductCategoryDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? ImagePath { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }

    public int ProductsCount { get; set; }
}

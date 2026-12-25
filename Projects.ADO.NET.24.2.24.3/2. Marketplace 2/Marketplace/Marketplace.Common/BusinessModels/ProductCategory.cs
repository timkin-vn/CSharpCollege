namespace Marketplace.Common.BusinessModels;

public class ProductCategory
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Относительный путь к файлу в папке Uploads (например, categories/abc.png).</summary>
    public string? ImagePath { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }

    /// <summary>Заполняется при чтении списка категорий.</summary>
    public int ProductsCount { get; set; }
}

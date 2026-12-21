namespace Marketplace.Common.BusinessModels;

public class ProductImage
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    /// <summary>Относительный путь к файлу в папке Uploads.</summary>
    public string Path { get; set; } = string.Empty;

    public bool IsMain { get; set; }

    public int SortOrder { get; set; }
}

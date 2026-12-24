namespace Marketplace.Common.Dtos;

public class ProductImageDto
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public string Path { get; set; } = string.Empty;

    public bool IsMain { get; set; }

    public int SortOrder { get; set; }
}

using Marketplace.Common.BusinessModels;
using Marketplace.Common.Dtos;

namespace Marketplace.Business.Mapping;

public static class CategoryMapper
{
    public static ProductCategory? FromDto(ProductCategoryDto? dto)
    {
        if (dto == null)
        {
            return null;
        }

        return new ProductCategory
        {
            Id = dto.Id,
            Name = dto.Name,
            Description = dto.Description,
            ImagePath = dto.ImagePath,
            IsActive = dto.IsActive,
            SortOrder = dto.SortOrder,
            ProductsCount = dto.ProductsCount,
        };
    }

    public static ProductCategoryDto ToDto(ProductCategory category)
    {
        return new ProductCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImagePath = category.ImagePath,
            IsActive = category.IsActive,
            SortOrder = category.SortOrder,
            ProductsCount = category.ProductsCount,
        };
    }
}

public static class ProductMapper
{
    public static Product? FromDto(ProductDto? dto)
    {
        if (dto == null)
        {
            return null;
        }

        return new Product
        {
            Id = dto.Id,
            Name = dto.Name,
            Sku = dto.Sku,
            Description = dto.Description,
            Category = CategoryMapper.FromDto(dto.Category) ?? new ProductCategory(),
            IsActive = dto.IsActive,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            Prices = (dto.Prices ?? Enumerable.Empty<ProductPriceDto>()).Select(pp => new ProductPrice
            {
                Id = pp.Id,
                ProductId = pp.ProductId,
                Price = pp.Price,
                Date = pp.Date,
            }).ToList(),
            Counts = (dto.Counts ?? Enumerable.Empty<ProductCountDto>()).Select(pc => new ProductCount
            {
                Id = pc.Id,
                ProductId = pc.ProductId,
                Count = pc.Count,
                Date = pc.Date,
                ChangeReason = pc.ChangeReason,
            }).ToList(),
            Images = (dto.Images ?? Enumerable.Empty<ProductImageDto>()).Select(ProductMediaMapper.FromDto).ToList(),
            Characteristics = (dto.Characteristics ?? Enumerable.Empty<ProductCharacteristicDto>())
                .Select(ProductMediaMapper.FromDto).ToList(),
        };
    }

    /// <summary>Переносит только основные поля товара. Цены, остатки и медиа сохраняются отдельными вызовами.</summary>
    public static ProductDto ToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Description = product.Description,
            Category = CategoryMapper.ToDto(product.Category),
            IsActive = product.IsActive,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt,
        };
    }
}

public static class ProductMediaMapper
{
    public static ProductImage FromDto(ProductImageDto dto) => new ProductImage
    {
        Id = dto.Id,
        ProductId = dto.ProductId,
        Path = dto.Path,
        IsMain = dto.IsMain,
        SortOrder = dto.SortOrder,
    };

    public static ProductImageDto ToDto(ProductImage model) => new ProductImageDto
    {
        Id = model.Id,
        ProductId = model.ProductId,
        Path = model.Path,
        IsMain = model.IsMain,
        SortOrder = model.SortOrder,
    };

    public static ProductCharacteristic FromDto(ProductCharacteristicDto dto) => new ProductCharacteristic
    {
        Id = dto.Id,
        ProductId = dto.ProductId,
        Name = dto.Name,
        Value = dto.Value,
        SortOrder = dto.SortOrder,
    };

    public static ProductCharacteristicDto ToDto(ProductCharacteristic model) => new ProductCharacteristicDto
    {
        Id = model.Id,
        ProductId = model.ProductId,
        Name = model.Name,
        Value = model.Value,
        SortOrder = model.SortOrder,
    };
}

using NovaStore.Modules.Catalog.Application.DTOs.Products;
using NovaStore.Modules.Catalog.Domain.Entities;

namespace NovaStore.Modules.Catalog.Application.Features.Products;

internal static class ProductMappings
{
    public static ProductDto ToDto(this Product product)
    {
        return new ProductDto(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Slug,
            product.Description,
            product.Status,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }

    public static ProductDetailsDto ToDetailsDto(this Product product)
    {
        var variants = product.Variants
            .OrderBy(variant => variant.SKU, StringComparer.OrdinalIgnoreCase)
            .Select(variant => variant.ToDto())
            .ToList();

        var images = product.Images
            .OrderBy(image => image.SortOrder)
            .ThenBy(image => image.Id)
            .Select(image => image.ToDto())
            .ToList();

        return new ProductDetailsDto(
            product.Id,
            product.CategoryId,
            product.Name,
            product.Slug,
            product.Description,
            product.Status,
            product.CreatedAtUtc,
            product.UpdatedAtUtc,
            variants,
            images);
    }

    public static ProductVariantDto ToDto(this ProductVariant variant)
    {
        var options = variant.Options
            .OrderBy(option => option.Name, StringComparer.OrdinalIgnoreCase)
            .Select(option => new ProductVariantOptionDto(
                option.Id,
                option.Name,
                option.Value))
            .ToList();

        return new ProductVariantDto(
            variant.Id,
            variant.ProductId,
            variant.SKU,
            variant.Price,
            variant.CompareAtPrice,
            variant.IsActive,
            options);
    }

    public static ProductImageDto ToDto(this ProductImage image)
    {
        return new ProductImageDto(
            image.Id,
            image.ProductId,
            image.ImageUrl,
            image.SortOrder,
            image.IsPrimary);
    }
}

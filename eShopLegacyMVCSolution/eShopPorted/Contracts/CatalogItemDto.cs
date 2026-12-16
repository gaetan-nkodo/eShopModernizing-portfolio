#nullable enable

namespace eShopPorted.Contracts;

public sealed record CatalogItemDto(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    string? PictureUri,
    int CatalogTypeId,
    int CatalogBrandId,
    int AvailableStock);
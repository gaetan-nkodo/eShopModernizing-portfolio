#nullable enable

using System;
using eShopPorted.Models;
using eShopPorted.Services;

namespace eShopPorted.Contracts;

public static class CatalogPageMapper
{
    public static CatalogPageDto ToDto(KeysetPage<CatalogItem> page)
    {
        var items = page.Items
            .Select(i => new CatalogItemDto(
                i.Id,
                i.Name,
                i.Description,
                i.Price,
                BuildPictureUri(i.PictureFileName),
                i.CatalogTypeId,
                i.CatalogBrandId,
                i.AvailableStock))
            .ToList();

        var nextCursor = page.HasMore
            ? CatalogCursor.Encode(page.Items[^1].Id)
            : null;

        return new CatalogPageDto(items, nextCursor);
    }

    private static string BuildPictureUri(string? pictureFileName)
    {
        var fileName = string.IsNullOrWhiteSpace(pictureFileName)
            ? CatalogItem.DefaultPictureName
            : pictureFileName;

        return $"/Pics/{Uri.EscapeDataString(fileName)}";
    }
}
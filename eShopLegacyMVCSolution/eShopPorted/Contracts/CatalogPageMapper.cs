using System;
using eShopPorted.Models;
using eShopPorted.Services;

namespace eShopPorted.Contracts;

public static class CatalogPageMapper
{
    public static CatalogPageDto ToDto(KeysetPage<CatalogItem> page)
    {
        var items = page.Items
            .Select(i => new CatalogItemDto(i.Id))
            .ToList();

        var nextCursor = page.HasMore
            ? CatalogCursor.Encode(page.Items[^1].Id)
            : null;

        return new CatalogPageDto(items, nextCursor);
    }
}
#nullable enable

using eShopPorted.Contracts;
using eShopPorted.Models;
using eShopPorted.Services;
using System.Linq;
using Xunit;

namespace eShopPorted.Tests;

public class CatalogPageMapperTests
{
    [Fact]
    public void ToDto_when_HasMore_sets_NextCursor_to_last_item_id()
    {
        var page = new KeysetPage<CatalogItem>(
            [new CatalogItem { Id = 1 }, new CatalogItem { Id = 2 }],
            hasMore: true);

        var dto = CatalogPageMapper.ToDto(page);

        Assert.NotNull(dto.NextCursor);
        Assert.True(CatalogCursor.TryDecode(dto.NextCursor, out var lastId));
        Assert.Equal(2, lastId);
    }

    [Fact]
    public void ToDto_when_no_more_items_leaves_NextCursor_null()
    {
        var page = new KeysetPage<CatalogItem>(
            [new CatalogItem { Id = 1 }, new CatalogItem { Id = 2 }],
            hasMore: false);

        var dto = CatalogPageMapper.ToDto(page);

        Assert.Null(dto.NextCursor);
        Assert.Equal([1, 2], dto.Items.Select(i => i.Id));
    }
}
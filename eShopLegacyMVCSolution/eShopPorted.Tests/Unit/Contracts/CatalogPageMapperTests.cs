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

    [Fact]
    public void ToDto_maps_public_fields_of_item()
    {
        var item = new CatalogItem
        {
            Id = 7,
            Name = "Roslyn Red Sheet",
            Description = "Sheet",
            Price = 12.5m,
            PictureFileName = "7.png",
            PictureUri = "http://localhost/pics/7",
            CatalogTypeId = 2,
            CatalogBrandId = 3,
            AvailableStock = 100,
            RestockThreshold = 10,
            MaxStockThreshold = 200,
            OnReorder = true
        };

        var dto = CatalogPageMapper.ToDto(new KeysetPage<CatalogItem>([item], hasMore: false));

        var expected = new CatalogItemDto(
            7, "Roslyn Red Sheet", "Sheet", 12.5m, "/Pics/7.png", 2, 3, 100);
        Assert.Equal(expected, Assert.Single(dto.Items));
    }

    [Theory]
    [InlineData("3.png", "/Pics/3.png")]
    [InlineData("dummy.png", "/Pics/dummy.png")]
    [InlineData("a b.png", "/Pics/a%20b.png")]
    [InlineData(null, "/Pics/dummy.png")]
    [InlineData("  ", "/Pics/dummy.png")]
    public void ToDto_builds_picture_uri_from_picture_file_name(string? fileName, string expected)
    {
        var item = new CatalogItem { Id = 3, Name = "x", PictureFileName = fileName! };

        var dto = CatalogPageMapper.ToDto(new KeysetPage<CatalogItem>([item], hasMore: false));

        Assert.Equal(expected, Assert.Single(dto.Items).PictureUri);
    }
}
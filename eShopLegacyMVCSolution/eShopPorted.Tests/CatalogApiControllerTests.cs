#nullable enable

using eShopPorted.Contracts;
using eShopPorted.Controllers;
using eShopPorted.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Xunit;

namespace eShopPorted.Tests;

public class CatalogApiControllerTests
{
    private readonly CatalogApiController controller = new(new CatalogServiceMock());

    [Fact]
    public void Get_without_cursor_returns_first_page()
    {
        var page = GetPage(cursor: null, limit: 5);

        Assert.Equal(5, page.Items.Count);
        Assert.NotNull(page.NextCursor);
    }

    [Fact]
    public void Get_with_cursor_returns_following_items_without_overlap()
    {
        var first = GetPage(cursor: null, limit: 5);

        var second = GetPage(first.NextCursor, limit: 5);

        Assert.NotEmpty(second.Items);
        Assert.True(second.Items[0].Id > first.Items[^1].Id);
        Assert.Empty(first.Items.Select(i => i.Id).Intersect(second.Items.Select(i => i.Id)));
    }

    [Theory]
    [InlineData("!!!")]
    [InlineData("bm90LWpzb24")]
    [InlineData("e30")]
    public void Get_with_invalid_cursor_returns_400_problem_details(string cursor)
    {
        var result = controller.Get(cursor, limit: 5);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        var problem = Assert.IsType<ProblemDetails>(objectResult.Value);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(101)]
    public void Get_with_out_of_range_limit_returns_400_problem_details(int limit)
    {
        var result = controller.Get(cursor: null, limit: limit);

        var objectResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, objectResult.StatusCode);
        Assert.IsType<ProblemDetails>(objectResult.Value);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Get_with_limit_on_the_boundaries_returns_200(int limit)
    {
        var result = controller.Get(cursor: null, limit: limit);

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var page = Assert.IsType<CatalogPageDto>(ok.Value);
        Assert.NotEmpty(page.Items);
    }

    private CatalogPageDto GetPage(string? cursor, int limit)
    {
        var result = controller.Get(cursor, limit);
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        return Assert.IsType<CatalogPageDto>(ok.Value);
    }
}
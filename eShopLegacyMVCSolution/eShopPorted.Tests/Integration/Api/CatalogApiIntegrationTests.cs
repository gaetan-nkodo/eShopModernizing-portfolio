#nullable enable

using eShopPorted.Contracts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace eShopPorted.Tests;

public class CatalogApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
        => builder.UseSetting("UseMockData", "true");
}

public class CatalogApiIntegrationTests : IClassFixture<CatalogApiFactory>
{
    private readonly HttpClient client;

    public CatalogApiIntegrationTests(CatalogApiFactory factory)
        => client = factory.CreateClient();

    [Fact]
    public async Task Get_first_page_returns_three_items_and_next_cursor()
    {
        var response = await client.GetAsync("/api/catalog?limit=3");

        response.EnsureSuccessStatusCode();
        var page = await response.Content.ReadFromJsonAsync<CatalogPageDto>();
        Assert.NotNull(page);
        Assert.Equal([1, 2, 3], page.Items.Select(i => i.Id));
        Assert.NotNull(page.NextCursor);
    }

    [Fact]
    public async Task Get_second_page_continues_after_cursor_without_overlap()
    {
        var first = await client.GetFromJsonAsync<CatalogPageDto>("/api/catalog?limit=3");
        var cursor = Uri.EscapeDataString(first!.NextCursor!);

        var second = await client.GetFromJsonAsync<CatalogPageDto>($"/api/catalog?limit=3&cursor={cursor}");

        Assert.Equal([4, 5, 6], second!.Items.Select(i => i.Id));
    }

    [Fact]
    public async Task Get_with_maximum_limit_returns_all_items_and_no_next_cursor()
    {
        var page = await client.GetFromJsonAsync<CatalogPageDto>("/api/catalog?limit=100");

        Assert.Equal(12, page!.Items.Count);
        Assert.Null(page.NextCursor);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(101)]
    public async Task Get_with_invalid_limit_returns_problem_details_400(int limit)
    {
        var response = await client.GetAsync($"/api/catalog?limit={limit}");

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Invalid limit", problem!.Title);
    }

    [Fact]
    public async Task Get_with_malformed_cursor_returns_problem_details_400()
    {
        var response = await client.GetAsync("/api/catalog?cursor=!!!");

        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal("Invalid cursor", problem!.Title);
    }

    [Fact]
    public async Task Picture_uri_returned_by_api_is_served_as_png()
    {
        var page = await client.GetFromJsonAsync<CatalogPageDto>("/api/catalog?limit=1");

        var response = await client.GetAsync(page!.Items[0].PictureUri);

        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/png", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task OpenApi_document_describes_catalog_responses()
    {
        var response = await client.GetAsync("/openapi/v1.json");

        response.EnsureSuccessStatusCode();
        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var responses = doc.RootElement
            .GetProperty("paths").GetProperty("/api/catalog")
            .GetProperty("get").GetProperty("responses");
        Assert.True(responses.TryGetProperty("200", out _));
        Assert.True(responses.TryGetProperty("400", out var badRequest));
        Assert.True(badRequest.GetProperty("content").TryGetProperty("application/problem+json", out _));
    }

    [Fact]
    public async Task OpenApi_document_is_version_3_1()
    {
        var response = await client.GetAsync("/openapi/v1.json");

        response.EnsureSuccessStatusCode();
        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        var version = doc.RootElement.GetProperty("openapi").GetString();
        Assert.StartsWith("3.1", version);
    }
}
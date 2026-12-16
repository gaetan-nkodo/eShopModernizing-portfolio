#nullable enable

using eShopPorted.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace eShopPorted.Tests;

public class CatalogApiSqlServerTests : IClassFixture<SqlServerFixture>
{
    private readonly SqlServerFixture fixture;

    public CatalogApiSqlServerTests(SqlServerFixture fixture) => this.fixture = fixture;

    [Fact]
    public async Task Walking_all_pages_returns_every_row_once_in_id_order()
    {
        var client = fixture.Factory.CreateClient();
        var ids = new List<int>();
        string? cursor = null;
        var pages = 0;

        do
        {
            var url = cursor is null
                ? "/api/catalog?limit=5"
                : $"/api/catalog?limit=5&cursor={Uri.EscapeDataString(cursor)}";
            var page = await client.GetFromJsonAsync<CatalogPageDto>(url);
            ids.AddRange(page!.Items.Select(i => i.Id));
            cursor = page.NextCursor;
            pages++;
        }
        while (cursor is not null && pages < 100);

        Assert.Equal(fixture.ExpectedIds, ids);
    }
}
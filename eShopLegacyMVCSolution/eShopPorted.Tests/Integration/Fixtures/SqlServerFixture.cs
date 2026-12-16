using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using eShopPorted.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;
using Xunit;

namespace eShopPorted.Tests;

public class SqlServerApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("UseMockData", "false");
        builder.UseSetting("ConnectionStrings:DefaultConnection", connectionString);
    }
}

public sealed class SqlServerFixture : IAsyncLifetime
{
    public const int SeededItems = 23;

    private readonly MsSqlContainer container =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-CU14-ubuntu-22.04").Build();

    public SqlServerApiFactory Factory { get; private set; } = null!;
    public IReadOnlyList<int> ExpectedIds { get; private set; } = [];

    public async Task InitializeAsync()
    {
        await container.StartAsync();
        var connectionString = container.GetConnectionString();

        var options = new DbContextOptionsBuilder<CatalogDBContext>()
            .UseSqlServer(connectionString).Options;
        await using var db = new CatalogDBContext(options);
        await db.Database.MigrateAsync();

        var brand = new CatalogBrand { Brand = "Contoso" };
        var type = new CatalogType { Type = "Mug" };
        db.CatalogItems.AddRange(Enumerable.Range(1, SeededItems).Select(i => new CatalogItem
        {
            Name = $"Item {i}",
            Description = $"Description {i}",
            Price = i,
            CatalogBrand = brand,
            CatalogType = type,
            AvailableStock = 10,
            RestockThreshold = 2,
            MaxStockThreshold = 100
        }));
        await db.SaveChangesAsync();

        ExpectedIds = await db.CatalogItems.OrderBy(i => i.Id).Select(i => i.Id).ToListAsync();
        Factory = new SqlServerApiFactory(connectionString);
    }

    public async Task DisposeAsync()
    {
        if (Factory is not null) await Factory.DisposeAsync();
        await container.DisposeAsync();
    }
}
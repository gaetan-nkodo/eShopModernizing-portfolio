using System;
using eShopPorted.Controllers;
using eShopPorted.Models;
using eShopPorted.Models.Infrastructure;
using eShopPorted.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Xunit;

namespace eShopPorted.Tests
{
    public class CatalogControllerWithEfServiceTests : IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly CatalogController controller;
        private readonly DbContextOptions<CatalogDBContext> options;

        public CatalogControllerWithEfServiceTests()
        {
            connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            options = new DbContextOptionsBuilder<CatalogDBContext>()
                .UseSqlite(connection)
                .Options;

            using (var context = new CatalogDBContext(options))
            {
                context.Database.EnsureCreated();
            }

            controller = new CatalogController(new CatalogService(new CatalogDBContext(options)));
        }

        [Fact]
        public void DeleteConfirmed_with_unknown_id_redirects_to_Index()
        {
            var result = Assert.IsType<RedirectToActionResult>(controller.DeleteConfirmed(int.MaxValue));

            Assert.Equal("Index", result.ActionName);
        }

        [Fact]
        public void DeleteConfirmed_with_known_id_removes_the_item()
        {
            var id = PreconfiguredData.GetPreconfiguredCatalogItems().First().Id;

            var result = Assert.IsType<RedirectToActionResult>(controller.DeleteConfirmed(id));

            Assert.Equal("Index", result.ActionName);
            using (var service = new CatalogService(new CatalogDBContext(options)))
            {
                Assert.Null(service.FindCatalogItem(id));
            }
        }

        public void Dispose()
        {
            controller.Dispose();
            connection.Dispose();
        }
    }
}
using eShopPorted.Models;
using eShopPorted.Models.Infrastructure;
using eShopPorted.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace eShopPorted.Tests
{
    public abstract class CatalogServiceContractTests
    {
        protected abstract ICatalogService CreateService();

        protected static int FirstSeededId()
        {
            return PreconfiguredData.GetPreconfiguredCatalogItems().First().Id;
        }

        private static CatalogItem NewItem(string name)
        {
            var brand = PreconfiguredData.GetPreconfiguredCatalogBrands().First();
            var type = PreconfiguredData.GetPreconfiguredCatalogTypes().First();
            return new CatalogItem
            {
                Name = name,
                Description = "test",
                Price = 10m,
                CatalogBrandId = brand.Id,
                CatalogTypeId = type.Id
            };
        }

        [Fact]
        public void First_page_has_at_most_ten_items_ordered_by_id()
        {
            using (var service = CreateService())
            {
                var page = service.GetCatalogItemsPaginated(10, 0);
                var ids = page.Data.Select(i => i.Id).ToList();

                Assert.True(page.TotalItems > 0);
                Assert.Equal((int)Math.Min(10, page.TotalItems), ids.Count);
                Assert.Equal(ids.OrderBy(i => i).ToList(), ids);
            }
        }

        [Fact]
        public void Consecutive_pages_do_not_overlap()
        {
            using (var service = CreateService())
            {
                var first = service.GetCatalogItemsPaginated(5, 0).Data.Select(i => i.Id).ToList();
                var second = service.GetCatalogItemsPaginated(5, 1).Data.Select(i => i.Id).ToList();

                Assert.Empty(first.Intersect(second));
            }
        }

        [Fact]
        public void Find_unknown_id_returns_null()
        {
            using (var service = CreateService())
            {
                Assert.Null(service.FindCatalogItem(int.MaxValue));
            }
        }

        [Fact]
        public void Created_item_can_be_found_and_increases_the_total()
        {
            long before;
            int newId;
            using (var service = CreateService())
            {
                before = service.GetCatalogItemsPaginated(10, 0).TotalItems;
                var item = NewItem("Created by test");
                service.CreateCatalogItem(item);
                newId = item.Id;
            }

            using (var service = CreateService())
            {
                Assert.True(newId > 0);
                Assert.Equal("Created by test", service.FindCatalogItem(newId).Name);
                Assert.Equal(before + 1, service.GetCatalogItemsPaginated(10, 0).TotalItems);
            }
        }

        [Fact]
        public void Update_replaces_the_stored_values()
        {
            var id = FirstSeededId();
            using (var service = CreateService())
            {
                var modified = NewItem("Updated by test");
                modified.Id = id;
                service.UpdateCatalogItem(modified);
            }

            using (var service = CreateService())
            {
                Assert.Equal("Updated by test", service.FindCatalogItem(id).Name);
            }
        }

        [Fact]
        public void Removed_item_can_no_longer_be_found()
        {
            var id = FirstSeededId();
            using (var service = CreateService())
            {
                service.RemoveCatalogItem(service.FindCatalogItem(id));
            }

            using (var service = CreateService())
            {
                Assert.Null(service.FindCatalogItem(id));
            }
        }

        [Fact]
        public void Keyset_first_page_returns_limit_items_ordered_by_id_and_reports_more()
        {
            using (var service = CreateService())
            {
                var page = service.GetCatalogItemsAfter(null, 5);
                var ids = page.Items.Select(i => i.Id).ToList();

                Assert.Equal(5, ids.Count);
                Assert.Equal(ids.OrderBy(i => i).ToList(), ids);
                Assert.True(page.HasMore);
            }
        }

        [Fact]
        public void Keyset_next_page_starts_strictly_after_the_given_id_without_overlap()
        {
            using (var service = CreateService())
            {
                var first = service.GetCatalogItemsAfter(null, 5);
                var lastId = first.Items.Last().Id;

                var second = service.GetCatalogItemsAfter(lastId, 5);

                Assert.NotEmpty(second.Items);
                Assert.All(second.Items, i => Assert.True(i.Id > lastId));
                Assert.Empty(first.Items.Select(i => i.Id).Intersect(second.Items.Select(i => i.Id)));
            }
        }

        [Fact]
        public void Keyset_walking_all_pages_returns_every_item_exactly_once_in_order()
        {
            using (var service = CreateService())
            {
                var total = service.GetCatalogItemsPaginated(1, 0).TotalItems;
                var seen = new List<int>();
                int? cursor = null;

                for (var guard = 0; guard < 1000; guard++)
                {
                    var page = service.GetCatalogItemsAfter(cursor, 4);
                    seen.AddRange(page.Items.Select(i => i.Id));
                    if (!page.HasMore)
                    {
                        break;
                    }
                    cursor = page.Items.Last().Id;
                }

                Assert.Equal(total, (long)seen.Count);
                Assert.Equal(seen.Count, seen.Distinct().Count());
                Assert.Equal(seen.OrderBy(i => i).ToList(), seen);
            }
        }

        [Fact]
        public void Keyset_last_page_reports_no_more_and_empty_after_the_last_id()
        {
            using (var service = CreateService())
            {
                var total = (int)service.GetCatalogItemsPaginated(1, 0).TotalItems;
                var penultimateId = service.GetCatalogItemsPaginated(1, total - 2).Data.Single().Id;
                var lastId = service.GetCatalogItemsPaginated(1, total - 1).Data.Single().Id;

                var lastPage = service.GetCatalogItemsAfter(penultimateId, 1);
                var afterEnd = service.GetCatalogItemsAfter(lastId, 5);

                Assert.Equal(lastId, lastPage.Items.Single().Id);
                Assert.False(lastPage.HasMore);
                Assert.Empty(afterEnd.Items);
                Assert.False(afterEnd.HasMore);
            }
        }
    }

    public class CatalogServiceMockContractTests : CatalogServiceContractTests
    {
        private readonly CatalogServiceMock mock = new CatalogServiceMock();

        protected override ICatalogService CreateService()
        {
            return mock;
        }

        [Fact]
        public void Find_does_not_load_brand_and_type_before_a_pagination()
        {
            var item = mock.FindCatalogItem(FirstSeededId());

            Assert.NotNull(item);
            Assert.Null(item.CatalogBrand);
            Assert.Null(item.CatalogType);
        }

        [Fact]
        public void Removing_null_is_silently_ignored()
        {
            var error = Record.Exception(() => mock.RemoveCatalogItem(null));

            Assert.Null(error);
        }
    }

    public class CatalogServiceEfContractTests : CatalogServiceContractTests, IDisposable
    {
        private readonly SqliteConnection connection;
        private readonly DbContextOptions<CatalogDBContext> options;

        public CatalogServiceEfContractTests()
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
        }

        protected override ICatalogService CreateService()
        {
            return new CatalogService(new CatalogDBContext(options));
        }

        [Fact]
        public void Find_loads_brand_and_type()
        {
            using (var service = CreateService())
            {
                var item = service.FindCatalogItem(FirstSeededId());

                Assert.NotNull(item.CatalogBrand);
                Assert.NotNull(item.CatalogType);
            }
        }

        [Fact]
        public void Removing_null_throws_ArgumentNullException()
        {
            using (var service = CreateService())
            {
                Assert.Throws<ArgumentNullException>(() => service.RemoveCatalogItem(null));
            }
        }

        public void Dispose()
        {
            connection.Dispose();
        }
    }

}
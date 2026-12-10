using System.Linq;
using eShopPorted.Controllers;
using eShopPorted.Models;
using eShopPorted.Models.Infrastructure;
using eShopPorted.Services;
using eShopPorted.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Xunit;

namespace eShopPorted.Tests
{
    public class CatalogControllerTests
    {
        private readonly CatalogServiceMock service = new CatalogServiceMock();
        private readonly CatalogController controller;

        public CatalogControllerTests()
        {
            controller = new CatalogController(service);
        }

        private static int FirstSeededId()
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

        private long TotalItems()
        {
            return service.GetCatalogItemsPaginated(10, 0).TotalItems;
        }

        [Fact]
        public void Index_returns_the_first_page_with_default_paging()
        {
            var result = Assert.IsType<ViewResult>(controller.Index());
            var model = Assert.IsType<PaginatedItemsViewModel<CatalogItem>>(result.Model);

            Assert.Equal(0, model.ActualPage);
            Assert.Equal(10, model.ItemsPerPage);
        }

        [Fact]
        public void Index_builds_the_picture_uri_from_the_item_id()
        {
            var result = Assert.IsType<ViewResult>(controller.Index());
            var model = Assert.IsType<PaginatedItemsViewModel<CatalogItem>>(result.Model);

            Assert.All(model.Data, item => Assert.Equal("/Pics/" + item.Id + ".png", item.PictureUri));
        }

        [Fact]
        public void Details_without_id_returns_BadRequest()
        {
            Assert.IsType<BadRequestResult>(controller.Details(null));
        }

        [Fact]
        public void Details_with_unknown_id_returns_NotFound()
        {
            Assert.IsType<NotFoundResult>(controller.Details(int.MaxValue));
        }

        [Fact]
        public void Details_with_known_id_returns_the_item_with_its_picture_uri()
        {
            var id = FirstSeededId();

            var result = Assert.IsType<ViewResult>(controller.Details(id));
            var item = Assert.IsType<CatalogItem>(result.Model);

            Assert.Equal(id, item.Id);
            Assert.Equal("/Pics/" + id + ".png", item.PictureUri);
        }

        [Fact]
        public void Create_with_valid_model_adds_the_item_and_redirects_to_Index()
        {
            var before = TotalItems();

            var result = Assert.IsType<RedirectToActionResult>(controller.Create(NewItem("Created by controller test")));

            Assert.Equal("Index", result.ActionName);
            Assert.Equal(before + 1, TotalItems());
        }

        [Fact]
        public void Create_with_invalid_model_returns_the_form_and_adds_nothing()
        {
            var before = TotalItems();
            var item = NewItem(null);
            controller.ModelState.AddModelError("Name", "Required");

            var result = Assert.IsType<ViewResult>(controller.Create(item));

            Assert.Same(item, result.Model);
            Assert.Equal(before, TotalItems());
            Assert.IsType<SelectList>(controller.ViewData["CatalogBrandId"]);
            Assert.IsType<SelectList>(controller.ViewData["CatalogTypeId"]);
        }

        [Fact]
        public void DeleteConfirmed_removes_the_item_and_redirects_to_Index()
        {
            var id = FirstSeededId();
            var before = TotalItems();

            var result = Assert.IsType<RedirectToActionResult>(controller.DeleteConfirmed(id));

            Assert.Equal("Index", result.ActionName);
            Assert.Null(service.FindCatalogItem(id));
            Assert.Equal(before - 1, TotalItems());
        }

        [Fact]
        public void DeleteConfirmed_with_unknown_id_redirects_when_the_service_is_the_mock()
        {
            Assert.IsType<RedirectToActionResult>(controller.DeleteConfirmed(int.MaxValue));
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(-1, 0)]
        [InlineData(10, -1)]
        public void Index_with_invalid_paging_returns_BadRequest(int pageSize, int pageIndex)
        {
            Assert.IsType<BadRequestResult>(controller.Index(pageSize, pageIndex));
        }
    }
}
using System.Collections.Generic;
using eShopPorted.Controllers;
using eShopPorted.Services;
using Microsoft.AspNetCore.Mvc;
using Xunit;

namespace eShopPorted.Tests
{
    public class FilesControllerTests
    {
        [Fact]
        public void Index_returns_the_brands_as_a_list_of_BrandDTO()
        {
            var controller = new FilesController(new CatalogServiceMock());

            var result = Assert.IsType<OkObjectResult>(controller.Index());
            var brands = Assert.IsAssignableFrom<IEnumerable<FilesController.BrandDTO>>(result.Value);

            Assert.NotEmpty(brands);
            Assert.All(brands, b => Assert.False(string.IsNullOrEmpty(b.Brand)));
        }
    }
}
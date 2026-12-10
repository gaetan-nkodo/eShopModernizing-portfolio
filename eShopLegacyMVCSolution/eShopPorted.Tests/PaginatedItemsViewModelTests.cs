using System;
using System.Linq;
using eShopPorted.ViewModel;
using Xunit;

namespace eShopPorted.Tests
{
    public class PaginatedItemsViewModelTests
    {
        [Theory]
        [InlineData(25, 10, 3)]
        [InlineData(20, 10, 2)]
        [InlineData(1, 10, 1)]
        [InlineData(0, 10, 0)]
        public void TotalPages_is_the_division_rounded_up(long count, int pageSize, int expected)
        {
            var vm = new PaginatedItemsViewModel<string>(0, pageSize, count, Enumerable.Empty<string>());

            Assert.Equal(expected, vm.TotalPages);
        }

        [Fact]
        public void Constructor_keeps_the_values_it_receives()
        {
            var data = new[] { "a", "b" };

            var vm = new PaginatedItemsViewModel<string>(2, 10, 25, data);

            Assert.Equal(2, vm.ActualPage);
            Assert.Equal(10, vm.ItemsPerPage);
            Assert.Equal(25, vm.TotalItems);
            Assert.Same(data, vm.Data);
        }

        [Fact]
        public void PageSize_zero_currently_throws_DivideByZeroException()
        {
            Assert.Throws<DivideByZeroException>(
                () => new PaginatedItemsViewModel<string>(0, 0, 10, Enumerable.Empty<string>()));
        }
    }
}
#nullable enable

using eShopPorted.Contracts;
using Xunit;

namespace eShopPorted.Tests
{
    public class CatalogCursorTests
    {
        [Fact]
        public void Encode_then_TryDecode_returns_the_same_id()
        {
            var token = CatalogCursor.Encode(42);

            var ok = CatalogCursor.TryDecode(token, out var id);

            Assert.True(ok);
            Assert.Equal(42, id);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData("!!!")]
        [InlineData("bm90LWpzb24")]
        [InlineData("e30")]
        [InlineData("eyJpZCI6LTF9")]
        [InlineData("eyJpZCI6ImFiYyJ9")]
        public void TryDecode_returns_false_for_invalid_cursor(string? cursor)
        {
            var ok = CatalogCursor.TryDecode(cursor, out var lastId);

            Assert.False(ok);
            Assert.Equal(0, lastId);
        }
    }
}
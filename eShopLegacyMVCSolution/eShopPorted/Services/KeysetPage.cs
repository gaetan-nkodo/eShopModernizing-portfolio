using System.Collections.Generic;

namespace eShopPorted.Services
{
    public class KeysetPage<T>
    {
        public KeysetPage(IReadOnlyList<T> items, bool hasMore)
        {
            Items = items;
            HasMore = hasMore;
        }

        public IReadOnlyList<T> Items { get; }
        public bool HasMore { get; }
    }
}
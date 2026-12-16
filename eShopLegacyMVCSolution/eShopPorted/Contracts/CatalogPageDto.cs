#nullable enable

using System.Collections.Generic;

namespace eShopPorted.Contracts;

public sealed record CatalogPageDto(IReadOnlyList<CatalogItemDto> Items, string? NextCursor);
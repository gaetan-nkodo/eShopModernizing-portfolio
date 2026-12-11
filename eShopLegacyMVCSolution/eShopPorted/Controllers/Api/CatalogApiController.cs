#nullable enable

using System;
using eShopPorted.Contracts;
using eShopPorted.Services;
using Microsoft.AspNetCore.Mvc;

namespace eShopPorted.Controllers;

[ApiController]
[Route("api/catalog")]
public class CatalogApiController(ICatalogService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<CatalogPageDto> Get(string? cursor = null, int limit = 10)
    {
        int? afterId = null;

        if (cursor is not null)
        {
            if (!CatalogCursor.TryDecode(cursor, out var decoded))
            {
                return Problem(
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid cursor",
                    detail: "The cursor is malformed or has expired. Restart from the first page.");
            }

            afterId = decoded;
        }

        var page = service.GetCatalogItemsAfter(afterId, limit);
        return Ok(CatalogPageMapper.ToDto(page));
    }
}
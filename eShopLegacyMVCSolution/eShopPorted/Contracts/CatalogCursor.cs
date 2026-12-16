#nullable enable

using System;
using System.Buffers.Text;
using System.Text.Json;

namespace eShopPorted.Contracts;

public static class CatalogCursor
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private sealed record Payload(int Id);

    public static string Encode(int lastId)
    {
        var json = JsonSerializer.SerializeToUtf8Bytes(new Payload(lastId), Options);
        return Base64Url.EncodeToString(json);
    }

    public static bool TryDecode(string? cursor, out int lastId)
    {
        lastId = 0;

        if (string.IsNullOrWhiteSpace(cursor))
        {
            return false;
        }

        try
        {
            var bytes = Base64Url.DecodeFromChars(cursor);
            var payload = JsonSerializer.Deserialize<Payload>(bytes, Options);

            if (payload is null || payload.Id <= 0)
            {
                return false;
            }

            lastId = payload.Id;
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Monk.Coupons.Api.Application.Serialization;

public static class CouponDetailsDeserializer
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters =
        {
            new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: true)
        }
    };

    public static T Deserialize<T>(string json, string errorMessage)
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, Options)
                   ?? throw new InvalidOperationException(errorMessage);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(errorMessage, ex);
        }
    }
}
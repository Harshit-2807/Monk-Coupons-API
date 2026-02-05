using System.Text.Json.Serialization;

namespace Monk.Coupons.Api.Application.Strategies.Models;

public sealed class BxGyCouponDetails
{
    [JsonPropertyName("buy_products")]
    public IReadOnlyList<BxGyProduct> BuyProducts { get; init; } = [];

    [JsonPropertyName("get_products")]
    public IReadOnlyList<BxGyProduct> GetProducts { get; init; } = [];

    [JsonPropertyName("repetition_limit")]
    public int RepetitionLimit { get; init; }
}

public sealed class BxGyProduct
{
    [JsonPropertyName("product_id")]
    public int ProductId { get; init; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; init; }
}
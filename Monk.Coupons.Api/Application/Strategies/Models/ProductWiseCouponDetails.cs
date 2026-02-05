using System.Text.Json.Serialization;

namespace Monk.Coupons.Api.Application.Strategies.Models;

public sealed class ProductWiseCouponDetails
{
    [JsonPropertyName("product_id")]
    public int ProductId { get; init; }
    [JsonPropertyName("discount")]
    public decimal DiscountPercentage { get; init; }
}
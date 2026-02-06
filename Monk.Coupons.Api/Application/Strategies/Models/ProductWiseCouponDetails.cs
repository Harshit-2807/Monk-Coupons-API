using System.Text.Json.Serialization;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies.Models;

public sealed class ProductWiseCouponDetails
{
    [JsonPropertyName("product_id")]
    public int ProductId { get; init; }
    [JsonPropertyName("discount_kind")]
    public DiscountKind DiscountKind { get; init; }
    [JsonPropertyName("discount_value")]
    public decimal DiscountValue { get; init; } 
    [JsonPropertyName("max_discount_cap")]
    public decimal? MaxDiscountCap { get; init; }
}
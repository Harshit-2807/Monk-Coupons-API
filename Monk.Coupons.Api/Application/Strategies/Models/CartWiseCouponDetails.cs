using System.Text.Json.Serialization;

namespace Monk.Coupons.Api.Application.Strategies.Models;

public class CartWiseCouponDetails
{
    [JsonPropertyName( "threshold")]
    public decimal Threshold { get; init; }
    [JsonPropertyName( "discount")]
    public decimal DiscountPercentage { get; init; }
}
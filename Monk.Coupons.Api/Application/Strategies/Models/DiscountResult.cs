namespace Monk.Coupons.Api.Application.Strategies.Models;

public sealed class DiscountResult
{
    public decimal TotalDiscount { get; init; }
    public bool IsApplicable { get; init; }
}
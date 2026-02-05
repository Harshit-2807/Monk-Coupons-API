namespace Monk.Coupons.Api.Controllers.Models.Cart;

public class ApplyCouponResponse
{
    public IReadOnlyList<AppliedCartItemResponse> Items { get; init; } = [];
    public decimal TotalPrice { get; init; }
    public decimal TotalDiscount { get; init; }
    public decimal FinalPrice { get; init; }
}
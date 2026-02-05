using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Controllers.Models.Cart;

public sealed class ApplicableCouponResponse
{
    public Guid CouponId { get; init; }
    public CouponType Type { get; init; }
    public decimal Discount { get; init; }
}
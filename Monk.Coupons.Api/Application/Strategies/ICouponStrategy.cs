using Monk.Coupons.Api.Application.Strategies.Context;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public interface ICouponStrategy
{
    CouponType SupportedType { get; }
    ICouponContext PrepareContext(Cart cart, Coupon coupon);
    bool IsApplicable(ICouponContext context);
    DiscountResult CalculateDiscount(ICouponContext context);
    Cart Apply(ICouponContext context);
}
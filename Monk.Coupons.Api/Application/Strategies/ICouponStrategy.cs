using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public interface ICouponStrategy
{
    CouponType SupportedType { get; }
    bool IsApplicable(Cart cart, Coupon coupon);
    DiscountResult CalculateDiscount(Cart cart, Coupon coupon);
    Cart Apply(Cart cart, Coupon coupon);
}
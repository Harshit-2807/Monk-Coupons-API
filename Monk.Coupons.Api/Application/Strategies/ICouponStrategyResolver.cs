using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public interface ICouponStrategyResolver
{
    ICouponStrategy Resolve(CouponType couponType);
}
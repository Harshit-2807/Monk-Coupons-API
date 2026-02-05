using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public sealed class CouponStrategyResolver : ICouponStrategyResolver
{
    private readonly IReadOnlyDictionary<CouponType, ICouponStrategy> _strategies;

    public CouponStrategyResolver(IEnumerable<ICouponStrategy> strategies)
    {
        _strategies = strategies.ToDictionary(
            strategy => strategy.SupportedType,
            strategy => strategy);
    }

    public ICouponStrategy Resolve(CouponType couponType)
    {
        return _strategies[couponType] ??
               throw new NotSupportedException($"No coupon strategy registered for type '{couponType}'.");
    }
}
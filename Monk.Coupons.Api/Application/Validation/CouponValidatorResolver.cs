using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Validation;

public sealed class CouponValidatorResolver(IEnumerable<ICouponValidator> validators)
{
    public ICouponValidator Resolve(CouponType couponType)
    {
        return validators.FirstOrDefault(validator => validator.SupportedType == couponType)
            ?? throw new NotSupportedException($"No coupon validator registered for type '{couponType}'.");
    }
}
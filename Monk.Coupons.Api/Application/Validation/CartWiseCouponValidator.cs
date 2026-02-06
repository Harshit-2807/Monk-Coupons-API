using Monk.Coupons.Api.Application.Serialization;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Validation;

public sealed class CartWiseCouponValidator : ICouponValidator
{
    public CouponType SupportedType => CouponType.CartWise;

    public void Validate(string detailsJson)
    {
        var details =
            CouponDetailsDeserializer.Deserialize<CartWiseCouponDetails>(detailsJson, "Invalid coupon details.");

        if (details.Threshold <= 0)
            throw new InvalidOperationException("Threshold must be greater than zero");

        if (details.DiscountValue <= 0)
            throw new InvalidOperationException("Discount value must be greater than zero");

        if (details.DiscountKind == DiscountKind.Percentage && details.DiscountValue > 100)
            throw new InvalidOperationException("Percentage discount cannot exceed 100");

        if (!details.MaxDiscountCap.HasValue) return;
        
        if (details.MaxDiscountCap.Value <= 0)
            throw new InvalidOperationException("Max discount cap must be greater than zero");
        if (details.DiscountKind == DiscountKind.Flat && details.MaxDiscountCap.Value < details.DiscountValue)
            throw new InvalidOperationException($"Max discount cap cannot be less than flat discount value");
    }
}
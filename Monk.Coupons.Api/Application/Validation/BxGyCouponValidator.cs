using Monk.Coupons.Api.Application.Serialization;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Validation;

public sealed class BxGyCouponValidator : ICouponValidator
{
    public CouponType SupportedType => CouponType.BxGy;

    public void Validate(string detailsJson)
    {
        var details =
            CouponDetailsDeserializer.Deserialize<BxGyCouponDetails>(detailsJson, "Invalid BxGy coupon details.");

        if (!details.BuyProducts.Any())
            throw new InvalidOperationException("Buy products cannot be empty");

        if (!details.GetProducts.Any())
            throw new InvalidOperationException("Get products cannot be empty");

        if (details.RepetitionLimit <= 0)
            throw new InvalidOperationException("Repetition limit must be greater than zero");

        ValidateProducts(details.BuyProducts, "buy");
        ValidateProducts(details.GetProducts, "get");

        ValidateNoOverlap(details);
    }

    private static void ValidateProducts(IEnumerable<BxGyProduct> products, string kind)
    {
        foreach (var product in products)
        {
            if (product.ProductId <= 0)
                throw new InvalidOperationException(
                    $"{kind} productId must be greater than zero");

            if (product.Quantity <= 0)
                throw new InvalidOperationException(
                    $"{kind} product quantity must be greater than zero");
        }
    }

    private static void ValidateNoOverlap(BxGyCouponDetails details)
    {
        var buyIds = details.BuyProducts.Select(p => p.ProductId).ToHashSet();
        var getIds = details.GetProducts.Select(p => p.ProductId);

        if (getIds.Any(id => buyIds.Contains(id)))
            throw new InvalidOperationException("Buy and get products cannot overlap");
    }
}
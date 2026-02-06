using Monk.Coupons.Api.Application.Strategies;
using Monk.Coupons.Api.Controllers.Models.Cart;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Interfaces;

namespace Monk.Coupons.Api.Application.Services;

public sealed class CouponEvaluationService(
    ICouponRepository couponRepository,
    ICouponStrategyResolver strategyResolver)
{
    public async Task<IReadOnlyList<ApplicableCouponResponse>> GetApplicableCouponsAsync(
        ApplicableCouponsRequest request, CancellationToken cancellationToken = default)
    {
        var cart = new Cart
        {
            Items = request.Items.Select(item => new CartItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList()
        };

        var coupons = await couponRepository.GetAllAsync(cancellationToken);

        var results = new List<ApplicableCouponResponse>();

        foreach (var coupon in coupons.Where(c => c.IsActive))
        {
            var strategy = strategyResolver.Resolve(coupon.Type);
            var context = strategy.PrepareContext(cart, coupon);

            var discountResult = strategy.CalculateDiscount(context);
            if (!discountResult.IsApplicable || discountResult.TotalDiscount <= 0)
                continue;

            results.Add(new ApplicableCouponResponse
            {
                CouponId = coupon.Id,
                Type = coupon.Type,
                Discount = discountResult.TotalDiscount
            });
        }

        return results;
    }
}
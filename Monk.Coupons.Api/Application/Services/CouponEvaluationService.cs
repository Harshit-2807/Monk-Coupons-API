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

        return (from coupon in coupons.Where(c => c.IsActive)
            let strategy = strategyResolver.Resolve(coupon.Type)
            let discountResult = strategy.CalculateDiscount(cart, coupon)
            where discountResult.IsApplicable && discountResult.TotalDiscount > 0
            select new ApplicableCouponResponse
                { CouponId = coupon.Id, Type = coupon.Type, Discount = discountResult.TotalDiscount }).ToList();
    }
}
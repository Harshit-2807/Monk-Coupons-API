using Monk.Coupons.Api.Application.Strategies;
using Monk.Coupons.Api.Controllers.Models.Cart;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Interfaces;

namespace Monk.Coupons.Api.Application.Services;

public sealed class ApplyCouponService(ICouponRepository couponRepository, ICouponStrategyResolver strategyResolver)
{
    public async Task<ApplyCouponResponse> ApplyAsync(
        Guid couponId,
        ApplicableCouponsRequest request,
        CancellationToken cancellationToken = default)
    {
        var coupon = await couponRepository.GetByIdAsync(couponId, cancellationToken)
                     ?? throw new InvalidOperationException("Coupon not found");

        var cart = new Cart
        {
            Items = request.Items.Select(item => new CartItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Price
            }).ToList()
        };
        var strategy = strategyResolver.Resolve(coupon.Type);
        var context = strategy.PrepareContext(cart, coupon);

        var discountResult = strategy.CalculateDiscount(context);
        if (!discountResult.IsApplicable || discountResult.TotalDiscount <= 0)
            throw new InvalidOperationException("Coupon is not applicable to the cart");

        var updatedCart = strategy.Apply(context);
        var totalPrice = updatedCart.Items.Sum(item => item.Price * item.Quantity);
        var totalDiscount = updatedCart.Items.Sum(item => item.TotalDiscount);

        return new ApplyCouponResponse
        {
            Items = updatedCart.Items.Select(item => new AppliedCartItemResponse
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Price,
                TotalDiscount = item.TotalDiscount
            }).ToList(),
            TotalPrice = totalPrice,
            TotalDiscount = totalDiscount,
            FinalPrice = totalPrice - totalDiscount
        };
    }
}
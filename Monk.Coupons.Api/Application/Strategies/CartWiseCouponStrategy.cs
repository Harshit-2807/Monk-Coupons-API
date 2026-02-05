using System.Text.Json;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public sealed class CartWiseCouponStrategy : ICouponStrategy
{
    public CouponType SupportedType => CouponType.CartWise;

    public bool IsApplicable(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);
        var cartTotal = cart.Items.Sum(item => item.Price * item.Quantity);

        return cartTotal >= details.Threshold;
    }

    public DiscountResult CalculateDiscount(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);
        var cartTotal = cart.Items.Sum(item => item.Price * item.Quantity);

        if (cartTotal < details.Threshold)
        {
            return new DiscountResult
            {
                IsApplicable = false,
                TotalDiscount = 0
            };
        }

        var discount = cartTotal * details.DiscountPercentage / 100;
        return new DiscountResult
        {
            IsApplicable = true,
            TotalDiscount = discount
        };
    }

    public Cart Apply(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);
        var cartTotal = cart.Items.Sum(item => item.Price * item.Quantity);

        if (cartTotal < details.Threshold)
            return cart;
        
        var discount = cartTotal * (details.DiscountPercentage / 100);
        var discountRatio = discount / cartTotal;

        foreach (var item in cart.Items)
        {
            var itemTotal = item.Price * item.Quantity;
            item.TotalDiscount = Math.Round(itemTotal * discountRatio, 2);
        }

        return cart;
    }

    private static CartWiseCouponDetails DeserializeDetails(string json)
    {
        return JsonSerializer.Deserialize<CartWiseCouponDetails>(json)
               ?? throw new InvalidOperationException("Invalid cart-wise coupon details.");
    }
}
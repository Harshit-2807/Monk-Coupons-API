using System.Text.Json;
using Monk.Coupons.Api.Application.Strategies.Base;
using Monk.Coupons.Api.Application.Strategies.Context;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public sealed class CartWiseCouponStrategy : CouponStrategyBase<CartWiseCouponDetails>
{
    public override CouponType SupportedType => CouponType.CartWise;

    protected override bool IsApplicable(CouponContext<CartWiseCouponDetails> context)
    {
        var cartTotal = context.Cart.Items.Sum(item => item.Price * item.Quantity);

        return cartTotal >= context.Details.Threshold;
    }

    protected override DiscountResult CalculateDiscount(CouponContext<CartWiseCouponDetails> context)
    {
        var cartTotal = context.Cart.Items.Sum(item => item.Price * item.Quantity);

        if (cartTotal < context.Details.Threshold)
        {
            return new DiscountResult
            {
                IsApplicable = false,
                TotalDiscount = 0
            };
        }

        var discount = CalculateRawDiscount(context.Details, cartTotal);

        return new DiscountResult
        {
            IsApplicable = discount > 0,
            TotalDiscount = discount
        };
    }

    protected override Cart Apply(CouponContext<CartWiseCouponDetails> context)
    {
        var cartTotal = context.Cart.Items.Sum(item => item.Price * item.Quantity);
        
        if(cartTotal < context.Details.Threshold)
            return context.Cart;
        
        var totalDiscount = CalculateRawDiscount(context.Details, cartTotal);
        var ratio = totalDiscount / cartTotal;
        
        foreach(var item in context.Cart.Items)
            item.TotalDiscount = Math.Round(item.Price * item.Quantity * ratio, 2);
        
        return context.Cart;
    }

    protected override CartWiseCouponDetails Deserialize(string json)
    {
        return JsonSerializer.Deserialize<CartWiseCouponDetails>(json)
               ?? throw new InvalidOperationException("Invalid cart-wise coupon details.");
    }

    private static decimal CalculateRawDiscount(CartWiseCouponDetails details, decimal cartTotal)
    {
        var discount = details.DiscountKind switch
        {
            DiscountKind.Percentage => cartTotal * details.DiscountValue / 100,
            DiscountKind.Flat => details.DiscountValue,
            _ => 0
        };

        if (details.MaxDiscountCap.HasValue)
            discount = Math.Min(discount, details.MaxDiscountCap.Value);

        return Math.Round(discount, 2);
    }
}
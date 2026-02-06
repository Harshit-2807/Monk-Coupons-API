using System.Text.Json;
using Monk.Coupons.Api.Application.Serialization;
using Monk.Coupons.Api.Application.Strategies.Base;
using Monk.Coupons.Api.Application.Strategies.Context;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public sealed class ProductWiseCouponStrategy : CouponStrategyBase<ProductWiseCouponDetails>
{
    public override CouponType SupportedType => CouponType.ProductWise;

    protected override bool IsApplicable(CouponContext<ProductWiseCouponDetails> context)
    {
        return context.Cart.Items.Any(item => item.ProductId == context.Details.ProductId);
    }

    protected override DiscountResult CalculateDiscount(CouponContext<ProductWiseCouponDetails> context)
    {
        var targetItems = context.Cart.Items
            .Where(item => item.ProductId == context.Details.ProductId)
            .ToList();
        if (targetItems.Count == 0)
            return new DiscountResult { IsApplicable = false, TotalDiscount = 0 };

        var targetTotal = targetItems.Sum(item => item.Price * item.Quantity);

        var discount = CalculateRawDiscount(context.Details, targetTotal);
        return new DiscountResult
        {
            IsApplicable = discount > 0,
            TotalDiscount = discount
        };
    }

    protected override Cart Apply(CouponContext<ProductWiseCouponDetails> context)
    {
        var targetItems = context.Cart.Items
            .Where(item => item.ProductId == context.Details.ProductId)
            .ToList();
        
        if (targetItems.Count == 0)
            return context.Cart;
        
        var targetTotal = targetItems.Sum(item => item.Price * item.Quantity);

        var totalDiscount = CalculateRawDiscount(context.Details, targetTotal);
        var ratio = totalDiscount / targetTotal;
        foreach (var item in targetItems)
            item.TotalDiscount = Math.Round(item.Price * item.Quantity * ratio, 2);

        return context.Cart;
    }

    protected override ProductWiseCouponDetails Deserialize(string json)
    {
        return CouponDetailsDeserializer.Deserialize<ProductWiseCouponDetails>(json, "Invalid product-wise coupon details.");
    }

    private static decimal CalculateRawDiscount(
        ProductWiseCouponDetails details,
        decimal targetTotal)
    {
        decimal discount = details.DiscountKind switch
        {
            DiscountKind.Percentage =>
                targetTotal * details.DiscountValue / 100,

            DiscountKind.Flat =>
                details.DiscountValue,

            _ => 0
        };

        if (details.MaxDiscountCap.HasValue)
        {
            discount = Math.Min(
                discount,
                details.MaxDiscountCap.Value);
        }

        return Math.Round(discount, 2);
    }
}
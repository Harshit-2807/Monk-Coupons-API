using System.Text.Json;
using Monk.Coupons.Api.Application.Serialization;
using Monk.Coupons.Api.Application.Strategies.Base;
using Monk.Coupons.Api.Application.Strategies.Context;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public sealed class BxGyCouponStrategy : CouponStrategyBase<BxGyCouponDetails>
{
    public override CouponType SupportedType => CouponType.BxGy;

    protected override bool IsApplicable(CouponContext<BxGyCouponDetails> context)
    {
        return CalculateApplicableTimes(context) > 0;
    }

    protected override DiscountResult CalculateDiscount(CouponContext<BxGyCouponDetails> context)
    {
        var applicableTimes = CalculateApplicableTimes(context);
        if (applicableTimes <= 0)
        {
            return new DiscountResult
            {
                IsApplicable = false,
                TotalDiscount = 0
            };
        }

        var freeItems = GetFreeItems(context, applicableTimes);
        var totalDiscount = freeItems.Sum(i => i.Price);
        return new DiscountResult
        {
            IsApplicable = totalDiscount > 0,
            TotalDiscount = totalDiscount
        };
    }

    protected override Cart Apply(CouponContext<BxGyCouponDetails> context)
    {
        var applicableTimes = CalculateApplicableTimes(context);

        if (applicableTimes <= 0)
            return context.Cart;

        var freeItems = GetFreeItems(context, applicableTimes);

        foreach (var item in freeItems)
            item.TotalDiscount += item.Price;

        return context.Cart;
    }

    protected override BxGyCouponDetails Deserialize(string json)
    {
        return CouponDetailsDeserializer.Deserialize<BxGyCouponDetails>(json, "Invalid BxGy coupon details.");
    }

    //---------------helpers---------------
    private static int CalculateApplicableTimes(CouponContext<BxGyCouponDetails> context)
    {
        var details = context.Details;

        var buyCounts = context.Details.BuyProducts.Select(bp =>
        {
            var cartQty = context.Cart.Items.Where(i => i.ProductId == bp.ProductId).Sum(i => i.Quantity);
            return cartQty / bp.Quantity;
        });

        var maxTimes = buyCounts.Min();
        return Math.Min(maxTimes, details.RepetitionLimit);
    }

    private static List<CartItem> GetFreeItems(CouponContext<BxGyCouponDetails> context, int applicableTimes)
    {
        var eligibleItems = context.Cart.Items
            .Where(i => context.Details.GetProducts.Any(gp => gp.ProductId == i.ProductId))
            .SelectMany(i => Enumerable.Repeat(i, i.Quantity))
            .OrderBy(i => i.Price)
            .ToList();
        var freeCount = context.Details.GetProducts.Sum(gp => gp.Quantity) * applicableTimes;
        return eligibleItems.Take(freeCount).ToList();
    }
}
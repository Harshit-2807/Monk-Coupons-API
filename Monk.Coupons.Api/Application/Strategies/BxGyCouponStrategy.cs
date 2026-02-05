using System.Text.Json;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public sealed class BxGyCouponStrategy : ICouponStrategy
{
    public CouponType SupportedType => CouponType.BxGy;

    public bool IsApplicable(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);

        var totalBuyCount = details.BuyProducts.Sum(bp =>
            Math.Min(cart.Items.Where(i => i.ProductId == bp.ProductId).Sum(i => i.Quantity),
                bp.Quantity * details.RepetitionLimit));

        return totalBuyCount >= details.BuyProducts.Sum(bp => bp.Quantity);
    }

    public DiscountResult CalculateDiscount(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);

        var applicableTimes = CalculateApplicableTimes(cart, details);
        if (applicableTimes <= 0)
        {
            return new DiscountResult
            {
                IsApplicable = false,
                TotalDiscount = 0
            };
        }

        var freeItems = GetFreeItems(cart, details, applicableTimes);
        var totalDiscount = freeItems.Sum(i => i.Price);
        return new DiscountResult
        {
            IsApplicable = true,
            TotalDiscount = totalDiscount
        };
    }

    public Cart Apply(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);
        var applicableTimes = CalculateApplicableTimes(cart, details);

        if (applicableTimes <= 0)
            return cart;

        var freeItems = GetFreeItems(cart, details, applicableTimes);

        foreach (var item in freeItems)
            item.TotalDiscount += item.Price;

        return cart;
    }

    //---------------helpers---------------
    private static int CalculateApplicableTimes(Cart cart, BxGyCouponDetails details)
    {
        var buyCounts = details.BuyProducts.Select(bp =>
        {
            var cartQty = cart.Items.Where(i => i.ProductId == bp.ProductId).Sum(i => i.Quantity);
            return cartQty / bp.Quantity;
        });

        var maxTimes = buyCounts.Min();
        return Math.Min(maxTimes, details.RepetitionLimit);
    }

    private static List<CartItem> GetFreeItems(Cart cart, BxGyCouponDetails details, int applicableTimes)
    {
        var eligibleItems = cart.Items
            .Where(i => details.GetProducts.Any(gp => gp.ProductId == i.ProductId))
            .SelectMany(i => Enumerable.Repeat(i, i.Quantity))
            .OrderBy(i => i.Price)
            .ToList();
        var freeCount = details.GetProducts.Sum(gp => gp.Quantity) * applicableTimes;
        return eligibleItems.Take(freeCount).ToList();
    }

    private static BxGyCouponDetails DeserializeDetails(string json)
    {
        return JsonSerializer.Deserialize<BxGyCouponDetails>(json)
               ?? throw new InvalidOperationException("Invalid BxGy coupon details.");
    }
}
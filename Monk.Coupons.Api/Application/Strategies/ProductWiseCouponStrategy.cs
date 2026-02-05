using System.Text.Json;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies;

public sealed class ProductWiseCouponStrategy : ICouponStrategy
{
    public CouponType SupportedType => CouponType.ProductWise;

    public bool IsApplicable(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);
        return cart.Items.Any(item => item.ProductId == details.ProductId);
    }

    public DiscountResult CalculateDiscount(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);
        var applicableItems = cart.Items.Where(item => item.ProductId == details.ProductId).ToList();

        if (applicableItems.Count == 0)
        {
            return new DiscountResult
            {
                IsApplicable = false,
                TotalDiscount = 0
            };
        }

        var discount = applicableItems.Sum(item => item.Price * item.Quantity * (details.DiscountPercentage / 100));
        return new DiscountResult
        {
            IsApplicable = true,
            TotalDiscount = discount
        };
    }

    public Cart Apply(Cart cart, Coupon coupon)
    {
        var details = DeserializeDetails(coupon.DetailsJson);
        foreach (var item in cart.Items.Where(item => item.ProductId == details.ProductId))
        {
            var itemTotal = item.Price * item.Quantity;
            item.TotalDiscount = Math.Round(itemTotal * (details.DiscountPercentage / 100), 2);
        }

        return cart;
    }

    private static ProductWiseCouponDetails DeserializeDetails(string json)
    {
        return JsonSerializer.Deserialize<ProductWiseCouponDetails>(json)
               ?? throw new InvalidOperationException("Invalid product-wise coupon details.");
    }
}
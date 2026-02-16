using FluentAssertions;
using Monk.Coupons.Api.Application.Strategies;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;
using System.Text.Json;

namespace Monk.Coupons.Api.Tests;

public class CartWiseCouponStrategyTests
{
    private readonly CartWiseCouponStrategy _strategy;

    public CartWiseCouponStrategyTests()
    {
        _strategy = new CartWiseCouponStrategy();
    }

    [Fact]
    public void IsApplicable_ShouldReturnTrue_WhenTotalAmountIsGreaterThanThreshold()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new CartWiseCouponDetails
            {
                Threshold = 100,
                DiscountValue = 10,
                DiscountKind = DiscountKind.Flat
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { Price = 50, Quantity = 1 },
                new CartItem { Price = 60, Quantity = 1 } // Total 110
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.IsApplicable(context);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsApplicable_ShouldReturnFalse_WhenTotalAmountIsLessThanThreshold()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new CartWiseCouponDetails
            {
                Threshold = 100,
                DiscountValue = 10,
                DiscountKind = DiscountKind.Flat
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { Price = 50, Quantity = 1 },
                new CartItem { Price = 40, Quantity = 1 } // Total 90
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.IsApplicable(context);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void CalculateDiscount_ShouldReturnCorrectDiscount_WhenPercentage()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new CartWiseCouponDetails
            {
                Threshold = 0,
                DiscountValue = 10, // 10%
                DiscountKind = DiscountKind.Percentage
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { Price = 100, Quantity = 2 } // Total 200
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.CalculateDiscount(context);

        // Assert
        result.IsApplicable.Should().BeTrue();
        result.TotalDiscount.Should().Be(20); // 10% of 200
    }

    [Fact]
    public void CalculateDiscount_ShouldReturnCorrectDiscount_WhenFlat()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new CartWiseCouponDetails
            {
                Threshold = 0,
                DiscountValue = 50,
                DiscountKind = DiscountKind.Flat
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { Price = 100, Quantity = 1 }
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.CalculateDiscount(context);

        // Assert
        result.IsApplicable.Should().BeTrue();
        result.TotalDiscount.Should().Be(50);
    }

    [Fact]
    public void CalculateDiscount_ShouldRespectMaxDiscountCap()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new CartWiseCouponDetails
            {
                Threshold = 0,
                DiscountValue = 50, // 50%
                DiscountKind = DiscountKind.Percentage,
                MaxDiscountCap = 30
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { Price = 100, Quantity = 1 } // 50% of 100 = 50
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.CalculateDiscount(context);

        // Assert
        result.TotalDiscount.Should().Be(30);
    }

    [Fact]
    public void Apply_ShouldDistributeDiscountProportionally()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new CartWiseCouponDetails
            {
                Threshold = 0,
                DiscountValue = 10, // Flat 10
                DiscountKind = DiscountKind.Flat
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Price = 60, Quantity = 1 },
                new CartItem { ProductId = 2, Price = 40, Quantity = 1 }
            }
        }; // Total 100

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var updatedCart = _strategy.Apply(context);

        // Assert
        var item1 = updatedCart.Items.First(i => i.ProductId == 1);
        var item2 = updatedCart.Items.First(i => i.ProductId == 2);

        item1.TotalDiscount.Should().Be(6); // 60/100 * 10 = 6
        item2.TotalDiscount.Should().Be(4); // 40/100 * 10 = 4
    }
}

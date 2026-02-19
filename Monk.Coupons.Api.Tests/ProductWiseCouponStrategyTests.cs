using FluentAssertions;
using Monk.Coupons.Api.Application.Strategies;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;
using System.Text.Json;

namespace Monk.Coupons.Api.Tests;

public class ProductWiseCouponStrategyTests
{
    private readonly ProductWiseCouponStrategy _strategy;

    public ProductWiseCouponStrategyTests()
    {
        _strategy = new ProductWiseCouponStrategy();
    }

    [Fact]
    public void IsApplicable_ShouldReturnTrue_WhenCartContainsTargetProduct()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new ProductWiseCouponDetails
            {
                ProductId = 1,
                DiscountValue = 10,
                DiscountKind = DiscountKind.Percentage
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Price = 100, Quantity = 1 },
                new CartItem { ProductId = 2, Price = 50, Quantity = 1 }
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.IsApplicable(context);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsApplicable_ShouldReturnFalse_WhenCartDoesNotContainTargetProduct()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new ProductWiseCouponDetails
            {
                ProductId = 99, // Product 99 not in cart
                DiscountValue = 10,
                DiscountKind = DiscountKind.Percentage
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Price = 100, Quantity = 1 }
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.IsApplicable(context);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void CalculateDiscount_ShouldOnlyDiscountTargetProduct()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new ProductWiseCouponDetails
            {
                ProductId = 1,
                DiscountValue = 10, // 10%
                DiscountKind = DiscountKind.Percentage
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Price = 100, Quantity = 2 }, // Target: 200 total
                new CartItem { ProductId = 2, Price = 50, Quantity = 1 }   // Non-target: 50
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
    public void CalculateDiscount_ShouldRespectMaxCap()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new ProductWiseCouponDetails
            {
                ProductId = 1,
                DiscountValue = 50, // 50%
                DiscountKind = DiscountKind.Percentage,
                MaxDiscountCap = 30
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Price = 100, Quantity = 1 } // 50 discount
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.CalculateDiscount(context);

        // Assert
        result.TotalDiscount.Should().Be(30);
    }

    [Fact]
    public void Apply_ShouldApplyDiscountOnlyToTargetProduct()
    {
        // Arrange
        var coupon = new Coupon
        {
            DetailsJson = JsonSerializer.Serialize(new ProductWiseCouponDetails
            {
                ProductId = 1,
                DiscountValue = 10,
                DiscountKind = DiscountKind.Flat
            })
        };

        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Price = 100, Quantity = 1 },
                new CartItem { ProductId = 2, Price = 50, Quantity = 1 }
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var updatedCart = _strategy.Apply(context);

        // Assert
        updatedCart.Items.First(i => i.ProductId == 1).TotalDiscount.Should().Be(10);
        updatedCart.Items.First(i => i.ProductId == 2).TotalDiscount.Should().Be(0);
    }
}

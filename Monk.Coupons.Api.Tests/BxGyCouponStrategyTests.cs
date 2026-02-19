using FluentAssertions;
using Monk.Coupons.Api.Application.Strategies;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;
using System.Text.Json;

namespace Monk.Coupons.Api.Tests;

public class BxGyCouponStrategyTests
{
    private readonly BxGyCouponStrategy _strategy;

    public BxGyCouponStrategyTests()
    {
        _strategy = new BxGyCouponStrategy();
    }

    private static BxGyCouponDetails CreateDetails(
        int buyId, int buyQty,
        int getId, int getQty,
        int limit)
    {
        return new BxGyCouponDetails
        {
            BuyProducts = new List<BxGyProduct>
            {
                new BxGyProduct { ProductId = buyId, Quantity = buyQty }
            },
            GetProducts = new List<BxGyProduct>
            {
                new BxGyProduct { ProductId = getId, Quantity = getQty }
            },
            RepetitionLimit = limit
        };
    }

    [Fact]
    public void IsApplicable_ShouldReturnTrue_WhenBuyRequirementMet()
    {
        // Arrange
        var details = CreateDetails(1, 2, 2, 1, 1); // Buy 2 of #1, Get 1 of #2
        var coupon = new Coupon { DetailsJson = JsonSerializer.Serialize(details) };
        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Quantity = 2, Price = 10 },
                new CartItem { ProductId = 2, Quantity = 1, Price = 5 }
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.IsApplicable(context);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsApplicable_ShouldReturnFalse_WhenBuyRequirementNotMet()
    {
        // Arrange
        var details = CreateDetails(1, 2, 2, 1, 1); // Buy 2 of #1
        var coupon = new Coupon { DetailsJson = JsonSerializer.Serialize(details) };
        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Quantity = 1, Price = 10 } // Only 1
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.IsApplicable(context);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void CalculateDiscount_ShouldReturnCostOfFreeItems()
    {
        // Arrange
        var details = CreateDetails(1, 2, 2, 1, 1); // Buy 2 of #1, Get 1 of #2
        var coupon = new Coupon { DetailsJson = JsonSerializer.Serialize(details) };
        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Quantity = 2, Price = 10 },
                new CartItem { ProductId = 2, Quantity = 1, Price = 5 } // 1 Free Item @ 5
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.CalculateDiscount(context);

        // Assert
        result.IsApplicable.Should().BeTrue();
        result.TotalDiscount.Should().Be(5);
    }

    [Fact]
    public void CalculateDiscount_ShouldRespectRepetitionLimit()
    {
        // Arrange
        var details = CreateDetails(1, 1, 2, 1, 1); // Buy 1 of #1, Get 1 of #2. Limit 1.
        var coupon = new Coupon { DetailsJson = JsonSerializer.Serialize(details) };
        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Quantity = 5, Price = 10 },
                new CartItem { ProductId = 2, Quantity = 5, Price = 5 }
            }
        };
        // Could apply 5 times, but limit is 1. So 1 free item.

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var result = _strategy.CalculateDiscount(context);

        // Assert
        result.TotalDiscount.Should().Be(5); // 1 * 5
    }

    [Fact]
    public void Apply_ShouldMarkFreeItemsWithTotalDiscount()
    {
        // Arrange
        var details = CreateDetails(1, 2, 2, 1, 1); // Buy 2 of #1, Get 1 of #2
        var coupon = new Coupon { DetailsJson = JsonSerializer.Serialize(details) };
        var cart = new Cart
        {
            Items = new List<CartItem>
            {
                new CartItem { ProductId = 1, Quantity = 2, Price = 10 },
                new CartItem { ProductId = 2, Quantity = 1, Price = 5 }
            }
        };

        var context = _strategy.PrepareContext(cart, coupon);

        // Act
        var updatedCart = _strategy.Apply(context);

        // Assert
        updatedCart.Items.First(i => i.ProductId == 2).TotalDiscount.Should().Be(5);
        updatedCart.Items.First(i => i.ProductId == 1).TotalDiscount.Should().Be(0);
    }
}

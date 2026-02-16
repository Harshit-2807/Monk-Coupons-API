using FluentAssertions;
using Monk.Coupons.Api.Application.Services;
using Monk.Coupons.Api.Application.Strategies;
using Monk.Coupons.Api.Application.Strategies.Context;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Controllers.Models.Cart;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;
using Monk.Coupons.Api.Domain.Interfaces;
using Moq;

namespace Monk.Coupons.Api.Tests;

public class ApplyCouponServiceTests
{
    private readonly Mock<ICouponRepository> _mockRepo;
    private readonly Mock<ICouponStrategyResolver> _mockResolver;
    private readonly ApplyCouponService _service;

    public ApplyCouponServiceTests()
    {
        _mockRepo = new Mock<ICouponRepository>();
        _mockResolver = new Mock<ICouponStrategyResolver>();
        _service = new ApplyCouponService(_mockRepo.Object, _mockResolver.Object);
    }

    [Fact]
    public async Task ApplyAsync_ShouldApplyCoupon_WhenApplicable()
    {
        // Arrange
        var couponId = Guid.NewGuid();
        var coupon = new Coupon { Id = couponId, Type = CouponType.CartWise };
        _mockRepo.Setup(r => r.GetByIdAsync(couponId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(coupon);

        var mockStrategy = new Mock<ICouponStrategy>();
        var mockContext = new Mock<ICouponContext>();

        _mockResolver.Setup(r => r.Resolve(CouponType.CartWise))
            .Returns(mockStrategy.Object);

        mockStrategy.Setup(s => s.PrepareContext(It.IsAny<Cart>(), coupon))
            .Returns(mockContext.Object);

        mockStrategy.Setup(s => s.CalculateDiscount(mockContext.Object))
            .Returns(new DiscountResult { IsApplicable = true, TotalDiscount = 10 });

        mockStrategy.Setup(s => s.Apply(mockContext.Object))
            .Returns((ICouponContext ctx) =>
            {
                var c = new Cart
                {
                    Items = new List<CartItem>
                    {
                        new CartItem { Price = 100, Quantity = 1, TotalDiscount = 10 }
                    }
                };
                return c;
            });

        var request = new ApplicableCouponsRequest
        {
            Items = new List<CartItemRequest>
            {
                new CartItemRequest { ProductId = 1, Quantity = 1, Price = 100 }
            }
        };

        // Act
        var result = await _service.ApplyAsync(couponId, request);

        // Assert
        result.TotalDiscount.Should().Be(10);
        result.FinalPrice.Should().Be(90); // 100 - 10
    }

    [Fact]
    public async Task ApplyAsync_ShouldThrowException_WhenCouponNotFound()
    {
        // Arrange
        var couponId = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetByIdAsync(couponId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Coupon?)null);

        var request = new ApplicableCouponsRequest();

        // Act
        var act = async () => await _service.ApplyAsync(couponId, request);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Coupon not found");
    }

    [Fact]
    public async Task ApplyAsync_ShouldThrowException_WhenCouponNotApplicable()
    {
        // Arrange
        var couponId = Guid.NewGuid();
        var coupon = new Coupon { Id = couponId, Type = CouponType.CartWise };
        _mockRepo.Setup(r => r.GetByIdAsync(couponId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(coupon);

        var mockStrategy = new Mock<ICouponStrategy>();
        var mockContext = new Mock<ICouponContext>();

        _mockResolver.Setup(r => r.Resolve(CouponType.CartWise))
            .Returns(mockStrategy.Object);

        mockStrategy.Setup(s => s.PrepareContext(It.IsAny<Cart>(), coupon))
            .Returns(mockContext.Object);

        mockStrategy.Setup(s => s.CalculateDiscount(mockContext.Object))
            .Returns(new DiscountResult { IsApplicable = false, TotalDiscount = 0 });

        var request = new ApplicableCouponsRequest
        {
            Items = new List<CartItemRequest>
            {
                new CartItemRequest { ProductId = 1, Quantity = 1, Price = 100 }
            }
        };

        // Act
        var act = async () => await _service.ApplyAsync(couponId, request);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Coupon is not applicable to the cart");
    }
}

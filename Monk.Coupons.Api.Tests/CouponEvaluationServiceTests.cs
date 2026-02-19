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

public class CouponEvaluationServiceTests
{
    private readonly Mock<ICouponRepository> _mockRepo;
    private readonly Mock<ICouponStrategyResolver> _mockResolver;
    private readonly CouponEvaluationService _service;

    public CouponEvaluationServiceTests()
    {
        _mockRepo = new Mock<ICouponRepository>();
        _mockResolver = new Mock<ICouponStrategyResolver>();
        _service = new CouponEvaluationService(_mockRepo.Object, _mockResolver.Object);
    }

    [Fact]
    public async Task GetApplicableCouponsAsync_ShouldReturnApplicableCoupons()
    {
        // Arrange
        var coupon = new Coupon { Id = Guid.NewGuid(), Type = CouponType.CartWise, IsActive = true };
        _mockRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Coupon> { coupon });

        var mockStrategy = new Mock<ICouponStrategy>();
        var mockContext = new Mock<ICouponContext>();

        _mockResolver.Setup(r => r.Resolve(CouponType.CartWise))
            .Returns(mockStrategy.Object);

        mockStrategy.Setup(s => s.PrepareContext(It.IsAny<Cart>(), coupon))
            .Returns(mockContext.Object);

        mockStrategy.Setup(s => s.CalculateDiscount(mockContext.Object))
            .Returns(new DiscountResult { IsApplicable = true, TotalDiscount = 10 });

        var request = new ApplicableCouponsRequest
        {
            Items = new List<CartItemRequest>
            {
                new CartItemRequest { ProductId = 1, Quantity = 1, Price = 100 }
            }
        };

        // Act
        var result = await _service.GetApplicableCouponsAsync(request);

        // Assert
        result.Should().HaveCount(1);
        result.First().Discount.Should().Be(10);
        result.First().CouponId.Should().Be(coupon.Id);
    }

    [Fact]
    public async Task GetApplicableCouponsAsync_ShouldFilterOutNotApplicableCoupons()
    {
        // Arrange
        var coupon = new Coupon { Id = Guid.NewGuid(), Type = CouponType.CartWise, IsActive = true };
        _mockRepo.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Coupon> { coupon });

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
        var result = await _service.GetApplicableCouponsAsync(request);

        // Assert
        result.Should().BeEmpty();
    }
}

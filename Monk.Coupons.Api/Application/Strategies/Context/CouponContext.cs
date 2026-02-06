using Monk.Coupons.Api.Domain.Entities;

namespace Monk.Coupons.Api.Application.Strategies.Context;

public sealed class CouponContext<TDetails>(Cart cart, Coupon coupon, TDetails details) : ICouponContext
{
    public Cart Cart { get; } = cart;
    public Coupon Coupon { get; } = coupon;
    public TDetails Details { get; } = details;
}
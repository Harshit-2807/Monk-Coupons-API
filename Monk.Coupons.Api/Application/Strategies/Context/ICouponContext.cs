using Monk.Coupons.Api.Domain.Entities;

namespace Monk.Coupons.Api.Application.Strategies.Context;

public interface ICouponContext
{
    Cart Cart { get; }
    Coupon Coupon { get; }
}
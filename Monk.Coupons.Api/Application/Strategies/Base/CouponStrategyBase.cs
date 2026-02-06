using Monk.Coupons.Api.Application.Strategies.Context;
using Monk.Coupons.Api.Application.Strategies.Models;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Application.Strategies.Base;

public abstract class CouponStrategyBase<TDetails> : ICouponStrategy
{
    public abstract CouponType SupportedType { get; }

    public ICouponContext PrepareContext(Cart cart, Coupon coupon)
    {
        var details = Deserialize(coupon.DetailsJson);
        return new CouponContext<TDetails>(cart, coupon, details);
    }

    public bool IsApplicable(ICouponContext context) 
        => IsApplicable((CouponContext<TDetails>)context);

    public DiscountResult CalculateDiscount(ICouponContext context) 
        => CalculateDiscount((CouponContext<TDetails>)context);

    public Cart Apply(ICouponContext context) 
        => Apply((CouponContext<TDetails>)context);
    
    // ---- concrete strategies implement below ----
    protected abstract bool IsApplicable(CouponContext<TDetails> context);
    protected abstract DiscountResult CalculateDiscount(CouponContext<TDetails> context);
    protected abstract Cart Apply(CouponContext<TDetails> context);
    protected abstract TDetails Deserialize(string json);
}
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Interfaces;

namespace Monk.Coupons.Api.Application.Services;

public sealed class CouponService(ICouponRepository couponRepository) : ICouponService
{
    public async Task<Coupon> CreateAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        coupon.Id = Guid.NewGuid();
        coupon.IsActive = true;
        
        await couponRepository.AddAsync(coupon, cancellationToken);
        return coupon;
    }

    public async Task<IReadOnlyList<Coupon>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await couponRepository.GetAllAsync(cancellationToken);
    }
    public async Task<Coupon?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await couponRepository.GetByIdAsync(id, cancellationToken);
    }
}
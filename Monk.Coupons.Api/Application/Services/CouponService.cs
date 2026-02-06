using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Interfaces;
using Monk.Coupons.Api.Application.Validation;
using Monk.Coupons.Api.Controllers.Models;

namespace Monk.Coupons.Api.Application.Services;

public sealed class CouponService(ICouponRepository couponRepository, CouponValidatorResolver validatorResolver)
    : ICouponService
{
    public async Task<Coupon> CreateAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        var validator = validatorResolver.Resolve(coupon.Type);
        validator.Validate(coupon.DetailsJson);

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

    
    public async Task DeactivateAsync(Guid couponId, CancellationToken cancellationToken = default)
    {
        var coupon = await couponRepository.GetByIdAsync(couponId, cancellationToken) ?? throw new InvalidOperationException("Coupon not found");

        coupon.IsActive = false;
        await couponRepository.UpdateAsync(coupon, cancellationToken);
    }

    public async Task UpdateAsync(Guid couponId, UpdateCouponRequest request, CancellationToken cancellationToken = default)
    {
        var coupon = await couponRepository.GetByIdAsync(couponId, cancellationToken) ?? throw new InvalidOperationException("Coupon not found");

        coupon.IsActive = request.IsActive;
        coupon.ExpiryDate = request.ExpiryDate;
        await couponRepository.UpdateAsync(coupon, cancellationToken);
    }
}
using Monk.Coupons.Api.Controllers.Models;
using Monk.Coupons.Api.Domain.Entities;

namespace Monk.Coupons.Api.Application.Services;

public interface ICouponService
{
    Task<Coupon> CreateAsync(Coupon coupon, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Coupon>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Coupon?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Guid guid, UpdateCouponRequest request, CancellationToken cancellationToken = default);
    Task DeactivateAsync(Guid guid, CancellationToken cancellationToken = default);
}
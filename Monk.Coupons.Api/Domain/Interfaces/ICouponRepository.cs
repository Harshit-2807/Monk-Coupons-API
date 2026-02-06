using Monk.Coupons.Api.Domain.Entities;

namespace Monk.Coupons.Api.Domain.Interfaces;

public interface ICouponRepository
{
    Task AddAsync(Coupon coupon, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Coupon>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Coupon?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(Coupon coupon, CancellationToken cancellationToken = default);
}
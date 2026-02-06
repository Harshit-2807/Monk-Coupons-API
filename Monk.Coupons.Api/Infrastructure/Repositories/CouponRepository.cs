using Microsoft.EntityFrameworkCore;
using Monk.Coupons.Api.Domain.Entities;
using Monk.Coupons.Api.Domain.Interfaces;
using Monk.Coupons.Api.Infrastructure.Persistence;

namespace Monk.Coupons.Api.Infrastructure.Repositories;

public sealed class CouponRepository(CouponsDbContext dbContext) : ICouponRepository
{
    public async Task AddAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        dbContext.Coupons.Add(coupon);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Coupon>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Coupons
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Coupon?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Coupons
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
    
    public async Task UpdateAsync(Coupon coupon, CancellationToken cancellationToken = default)
    {
        dbContext.Coupons.Update(coupon);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
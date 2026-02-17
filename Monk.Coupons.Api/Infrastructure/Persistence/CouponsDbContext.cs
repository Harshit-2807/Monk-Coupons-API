using Microsoft.EntityFrameworkCore;
using Monk.Coupons.Api.Domain.Entities;

namespace Monk.Coupons.Api.Infrastructure.Persistence;

public sealed class CouponsDbContext(DbContextOptions<CouponsDbContext> options) : DbContext(options)
{
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<NameRecord> Names => Set<NameRecord>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Coupon>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).IsRequired();
            entity.Property(x => x.IsActive).IsRequired();
            entity.Property(x => x.DetailsJson)
                .IsRequired()
                .HasColumnType("jsonb");
            entity.Property(x => x.ExpiryDate).IsRequired(false);
        });
        
        modelBuilder.Entity<NameRecord>(entity =>
        {
            entity.HasKey(x => x.Name);
            entity.Property(x => x.Response)
                .IsRequired()
                .HasColumnType("jsonb");
        });
    }
}
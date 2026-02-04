using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Domain.Entities;

public class Coupon
{
    public Guid Id { get; set; }
    public CouponType Type { get; set; }
    public bool IsActive { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string DetailsJson { get; set; } = string.Empty;
}
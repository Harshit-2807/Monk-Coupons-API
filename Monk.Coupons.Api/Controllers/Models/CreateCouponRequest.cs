using Monk.Coupons.Api.Domain.Enums;

namespace Monk.Coupons.Api.Controllers.Models;

public sealed class CreateCouponRequest
{
    public CouponType Type { get; set; }
    public string DetailsJson { get; set; } = string.Empty;
    public DateTime? ExpiryDate { get; set; }
}
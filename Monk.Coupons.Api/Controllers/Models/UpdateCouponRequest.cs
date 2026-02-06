namespace Monk.Coupons.Api.Controllers.Models;

public sealed class UpdateCouponRequest
{
    public bool IsActive { get; init; }
    public DateTime? ExpiryDate { get; init; }
}
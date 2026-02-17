using Microsoft.AspNetCore.Mvc;
using Monk.Coupons.Api.Application.Services;
using Monk.Coupons.Api.Controllers.Models.Cart;

namespace Monk.Coupons.Api.Controllers;

[ApiController]
[Route("")]
public sealed class CouponApplicationController(
    CouponEvaluationService evaluationService,
    ApplyCouponService applyCouponService) : ControllerBase
{
    // Users
    [HttpPost("applicable-coupons")]
    public async Task<ActionResult<IReadOnlyList<ApplicableCouponResponse>>> GetApplicableCoupons(
        [FromBody] ApplicableCouponsRequest request, CancellationToken cancellationToken)
    {
        var result = await evaluationService.GetApplicableCouponsAsync(request, cancellationToken);
        return Ok(result);
    }

    // Users
    [HttpPost("apply-coupon/{id:guid}")]
    public async Task<ActionResult<ApplyCouponResponse>> ApplyCoupon(Guid id,
        [FromBody] ApplicableCouponsRequest request, CancellationToken cancellationToken)
    {
        var result = await applyCouponService.ApplyAsync(id, request, cancellationToken);
        return Ok(result);
    }
}
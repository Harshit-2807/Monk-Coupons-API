using Microsoft.AspNetCore.Mvc;
using Monk.Coupons.Api.Application.Services;
using Monk.Coupons.Api.Controllers.Models;
using Monk.Coupons.Api.Domain.Entities;

namespace Monk.Coupons.Api.Controllers;

[ApiController]
[Route("[controller]")]
public sealed class CouponsController(ICouponService couponService) : ControllerBase
{
    // Admin
    [HttpPost]
    public async Task<ActionResult<Coupon>> Create([FromBody] CreateCouponRequest request,
        CancellationToken cancellationToken)
    {
        var coupon = new Coupon
        {
            Type = request.Type,
            DetailsJson = request.DetailsJson,
            ExpiryDate = request.ExpiryDate
        };

        var created = await couponService.CreateAsync(coupon, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // Users
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Coupon>>> GetAll(CancellationToken cancellationToken)
    {
        var coupons = await couponService.GetAllAsync(cancellationToken);
        return Ok(coupons);
    }
    
    // Users
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Coupon?>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var coupon = await couponService.GetByIdAsync(id, cancellationToken);
        return coupon is null ? NotFound() : Ok(coupon);
    }
    
    // Admin
    [HttpPut("{id:guid}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateCouponRequest request, CancellationToken cancellationToken)
    {
        await couponService.UpdateAsync(id, request, cancellationToken);
        return Ok();
    }
    
    // Admin
    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await couponService.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }
}
namespace Monk.Coupons.Api.Controllers.Models.Cart;

public sealed class ApplicableCouponsRequest
{
    public IReadOnlyList<CartItemRequest> Items { get; init; } = [];
}
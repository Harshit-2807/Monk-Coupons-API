namespace Monk.Coupons.Api.Domain.Entities;

public sealed class Cart
{
    public IReadOnlyCollection<CartItem> Items { get; init; } = new List<CartItem>();
}
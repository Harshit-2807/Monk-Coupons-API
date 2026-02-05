namespace Monk.Coupons.Api.Controllers.Models.Cart;

public sealed class AppliedCartItemResponse
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
    public decimal Price { get; init; }
    public decimal TotalDiscount { get; init; }
}
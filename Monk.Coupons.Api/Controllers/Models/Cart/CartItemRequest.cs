namespace Monk.Coupons.Api.Controllers.Models.Cart;

public sealed class CartItemRequest
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}
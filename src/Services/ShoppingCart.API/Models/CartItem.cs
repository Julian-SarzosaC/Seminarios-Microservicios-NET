using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.API.Models;

public sealed class CartItem
{
    public int Id { get; set; }

    [Required, MaxLength(80)]
    public string BuyerId { get; set; } = string.Empty;

    public int ProductId { get; set; }

    [Required, MaxLength(120)]
    public string ProductName { get; set; } = string.Empty;

    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

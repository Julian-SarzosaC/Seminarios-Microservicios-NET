using System.ComponentModel.DataAnnotations;

namespace ShoppingCart.API.Contracts;

public sealed class AddCartItemRequest
{
    [Required]
    public string BuyerId { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Required]
    public string ProductName { get; set; } = string.Empty;

    [Range(0.01, 10000000)]
    public decimal UnitPrice { get; set; }

    [Range(1, 10000)]
    public int Quantity { get; set; }
}

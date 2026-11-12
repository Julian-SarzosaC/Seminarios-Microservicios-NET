using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShoppingCart.API.Contracts;
using ShoppingCart.API.Data;
using ShoppingCart.API.Models;

namespace ShoppingCart.API.Controllers;

[ApiController]
[Route("api/shoppingcart")]
public sealed class ShoppingCartController(CartContext database) : ControllerBase
{
    [HttpGet("{buyerId}")]
    public async Task<ActionResult<object>> Get(string buyerId, CancellationToken cancellationToken)
    {
        var items = await database.CartItems.AsNoTracking()
            .Where(x => x.BuyerId == buyerId).OrderBy(x => x.ProductId)
            .ToListAsync(cancellationToken);

        return Ok(new
        {
            buyerId,
            items,
            total = items.Sum(x => x.UnitPrice * x.Quantity)
        });
    }

    [HttpPost]
    public async Task<ActionResult<CartItem>> Add(AddCartItemRequest request, CancellationToken cancellationToken)
    {
        var item = await database.CartItems.FirstOrDefaultAsync(
            x => x.BuyerId == request.BuyerId && x.ProductId == request.ProductId, cancellationToken);

        if (item is null)
        {
            item = new CartItem
            {
                BuyerId = request.BuyerId,
                ProductId = request.ProductId,
                ProductName = request.ProductName,
                UnitPrice = request.UnitPrice,
                Quantity = request.Quantity
            };
            database.CartItems.Add(item);
        }
        else
        {
            item.Quantity += request.Quantity;
        }

        await database.SaveChangesAsync(cancellationToken);
        return Ok(item);
    }
}

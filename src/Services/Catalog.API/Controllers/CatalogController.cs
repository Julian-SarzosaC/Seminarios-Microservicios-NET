using Catalog.API.Contracts;
using Catalog.API.Data;
using Catalog.API.Messaging;
using Catalog.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Controllers;

[ApiController]
[Route("api/catalog")]
public sealed class CatalogController(CatalogContext database, RabbitMqPricePublisher publisher) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CatalogItem>>> GetAll(CancellationToken cancellationToken)
    {
        return await database.CatalogItems.AsNoTracking()
            .Include(x => x.CatalogBrand).Include(x => x.CatalogType)
            .OrderBy(x => x.Id).ToListAsync(cancellationToken);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CatalogItem>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await database.CatalogItems.AsNoTracking()
            .Include(x => x.CatalogBrand).Include(x => x.CatalogType)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CatalogItem>> Create(CatalogItemRequest request, CancellationToken cancellationToken)
    {
        if (!await ReferencesExist(request, cancellationToken))
            return BadRequest("La editorial o el tipo no existen.");

        var item = new CatalogItem
        {
            Name = request.Name.Trim(), Description = request.Description,
            Price = request.Price, CatalogBrandId = request.CatalogBrandId,
            CatalogTypeId = request.CatalogTypeId
        };

        database.CatalogItems.Add(item);
        await database.SaveChangesAsync(cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, CatalogItemRequest request, CancellationToken cancellationToken)
    {
        var item = await database.CatalogItems.FindAsync([id], cancellationToken);
        if (item is null) return NotFound();
        if (!await ReferencesExist(request, cancellationToken))
            return BadRequest("La editorial o el tipo no existen.");

        var previousPrice = item.Price;
        item.Name = request.Name.Trim();
        item.Description = request.Description;
        item.Price = request.Price;
        item.CatalogBrandId = request.CatalogBrandId;
        item.CatalogTypeId = request.CatalogTypeId;

        await database.SaveChangesAsync(cancellationToken);

        if (previousPrice != item.Price)
        {
            try
            {
                await publisher.PublishAsync(
                    new PriceChangedEvent(item.Id, item.Name, previousPrice, item.Price), cancellationToken);
            }
            catch (Exception exception)
            {
                // El precio se guardó, pero no se puede garantizar la sincronización del carrito.
                HttpContext.RequestServices.GetRequiredService<ILogger<CatalogController>>()
                    .LogError(exception, "No se pudo publicar el cambio de precio del producto {Id}", id);
                return StatusCode(503, "Precio guardado, pero el evento no se publicó. Reintenta la sincronización.");
            }
        }

        return NoContent();
    }

    private async Task<bool> ReferencesExist(CatalogItemRequest request, CancellationToken cancellationToken)
    {
        return await database.CatalogBrands.AnyAsync(x => x.Id == request.CatalogBrandId, cancellationToken)
            && await database.CatalogTypes.AnyAsync(x => x.Id == request.CatalogTypeId, cancellationToken);
    }
}

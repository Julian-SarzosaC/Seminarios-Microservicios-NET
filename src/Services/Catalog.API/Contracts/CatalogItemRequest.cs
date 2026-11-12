using System.ComponentModel.DataAnnotations;

namespace Catalog.API.Contracts;

public sealed class CatalogItemRequest
{
    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 10000000)]
    public decimal Price { get; set; }

    [Range(1, int.MaxValue)]
    public int CatalogBrandId { get; set; }

    [Range(1, int.MaxValue)]
    public int CatalogTypeId { get; set; }
}

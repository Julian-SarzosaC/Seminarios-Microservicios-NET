using System.ComponentModel.DataAnnotations;

namespace Catalog.API.Models;

public sealed class CatalogItem
{
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 10000000)]
    public decimal Price { get; set; }

    public int CatalogBrandId { get; set; }
    public CatalogBrand? CatalogBrand { get; set; }

    public int CatalogTypeId { get; set; }
    public CatalogType? CatalogType { get; set; }
}

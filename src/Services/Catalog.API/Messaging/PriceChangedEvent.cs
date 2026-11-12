namespace Catalog.API.Messaging;

public sealed record PriceChangedEvent(int ProductId, string ProductName, decimal OldPrice, decimal NewPrice);

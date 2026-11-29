namespace ParcelPricing.Models;

/// <summary>The priced line items for an order, in the same order as the parcels given.</summary>
public record OrderQuote(IReadOnlyList<ParcelLineItem> Items)
{
    public decimal Total => Items.Sum(i => i.Price);
}

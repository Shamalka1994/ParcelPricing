namespace ParcelPricing.Models;

/// <summary>The priced line items for an order, in the same order as the parcels given.</summary>
public record OrderQuote
{
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="items"/> is null.</exception>
    public OrderQuote(IReadOnlyList<ParcelLineItem> items)
    {
        Items = items;
    }

    public IReadOnlyList<ParcelLineItem> Items
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Items));
            field = value;
        }
    }

    public decimal Total => Items.Sum(i => i.Price);
}

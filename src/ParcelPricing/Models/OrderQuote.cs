namespace ParcelPricing.Models;

/// <summary>The priced line items for an order, in the same order as the parcels given, plus any order-level extras.</summary>
public record OrderQuote
{
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="items"/> or <paramref name="extras"/> is null.</exception>
    public OrderQuote(IReadOnlyList<ParcelLineItem> items, IReadOnlyList<ExtraLineItem> extras)
    {
        Items = items;
        Extras = extras;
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

    public IReadOnlyList<ExtraLineItem> Extras
    {
        get;
        init
        {
            ArgumentNullException.ThrowIfNull(value, nameof(Extras));
            field = value;
        }
    }

    public decimal Total => Items.Sum(i => i.Price) + Extras.Sum(e => e.Cost);
}

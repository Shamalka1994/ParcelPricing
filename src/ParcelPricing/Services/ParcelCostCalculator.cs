using ParcelPricing.Models;
using ParcelPricing.Pricing;

namespace ParcelPricing.Services;

/// <summary>Prices a parcel by its largest dimension using <see cref="SizeCategories"/>.</summary>
public class ParcelCostCalculator : IParcelCostCalculator
{
    public ParcelLineItem CalculateParcelPrice(Parcel parcel)
    {
        ArgumentNullException.ThrowIfNull(parcel);

        var largestDimension = Math.Max(parcel.LengthCm, Math.Max(parcel.WidthCm, parcel.HeightCm));

        var category = SizeCategories.All.First(c =>
            c.MaxDimensionExcludedCm is null || largestDimension < c.MaxDimensionExcludedCm);

        return new ParcelLineItem(parcel, category.SizeType, category.Price);
    }

    public OrderQuote CalculateTotalCost(IReadOnlyList<Parcel> parcels, bool speedyShipping = false)
    {
        ArgumentNullException.ThrowIfNull(parcels);

        // Materialise now so any invalid parcel fails the whole order here, not on later enumeration.
        var items = parcels.Select(CalculateParcelPrice).ToList();

        var extras = new List<ExtraLineItem>();
        if (speedyShipping)
        {
            extras.Add(new ExtraLineItem("Speedy shipping", items.Sum(i => i.Price)));
        }

        return new OrderQuote(items, extras);
    }
}

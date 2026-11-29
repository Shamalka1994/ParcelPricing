using ParcelPricing.Models;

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
}

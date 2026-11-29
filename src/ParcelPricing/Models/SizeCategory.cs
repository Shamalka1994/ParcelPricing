namespace ParcelPricing.Pricing;

/// <summary>A parcel size type with its upper dimension limit and price.</summary>
/// <param name="MaxDimensionExcludedCm">Exclusive upper limit for the largest dimension; null means no limit.</param>
public record SizeCategory(SizeType SizeType, decimal? MaxDimensionExcludedCm, decimal Price);

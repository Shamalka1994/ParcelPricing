using ParcelPricing.Models;

namespace ParcelPricing.Pricing;

/// <summary>Size categories ordered from smallest to largest.</summary>
public static class SizeCategories
{
    public static readonly IReadOnlyList<SizeCategory> All =
    [
        new(SizeType.Small, 10m, 3m),
        new(SizeType.Medium, 50m, 8m),
        new(SizeType.Large, 100m, 15m),
        new(SizeType.ExtraLarge, null, 25m)
    ];
}

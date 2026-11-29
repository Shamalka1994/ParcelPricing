using ParcelPricing.Models;
using ParcelPricing.Pricing;

namespace ParcelPricing.Tests.Pricing;

public class SizeCategoriesTests
{
    [Fact]
    public void GivenSizeCategories_WhenReadingAll_ThenOrderedSmallestToLargestWithOnlyExtraLargeUnlimited()
    {
        var expected = new List<SizeCategory>
        {
            new(SizeType.Small, 10m, 3m),
            new(SizeType.Medium, 50m, 8m),
            new(SizeType.Large, 100m, 15m),
            new(SizeType.ExtraLarge, null, 25m)
        };

        var categories = SizeCategories.All;

        Assert.Equal(expected, categories);
    }
}

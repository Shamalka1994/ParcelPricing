using ParcelPricing.Models;
using ParcelPricing.Services;

namespace ParcelPricing.Tests.Services;

public class ParcelCostCalculatorTests
{
    private readonly ParcelCostCalculator _calculator = new();

    [Theory]
    [InlineData(9.99, SizeType.Small, 3)]
    [InlineData(10, SizeType.Medium, 8)]
    [InlineData(49.99, SizeType.Medium, 8)]
    [InlineData(50, SizeType.Large, 15)]
    [InlineData(99.99, SizeType.Large, 15)]
    [InlineData(100, SizeType.ExtraLarge, 25)]
    public void GivenDimensionAtSizeBoundary_WhenCalculatingParcelPrice_ThenReturnsExpectedSizeTypeAndPrice(
        double length, SizeType expectedSizeType, double expectedPrice)
    {
        var parcel = new Parcel((decimal)length, 1m, 1m);

        var lineItem = _calculator.CalculateParcelPrice(parcel);

        Assert.Equal(expectedSizeType, lineItem.SizeType);
        Assert.Equal((decimal)expectedPrice, lineItem.Price);
    }

    [Theory]
    [InlineData(56, 5, 15)]
    [InlineData(5, 56, 15)]
    [InlineData(5, 15, 56)]
    public void GivenOneLargeDimensionInAnyPosition_WhenCalculatingParcelPrice_ThenReturnsLarge(
        double length, double width, double height)
    {
        var parcel = new Parcel((decimal)length, (decimal)width, (decimal)height);

        var lineItem = _calculator.CalculateParcelPrice(parcel);

        Assert.Equal(SizeType.Large, lineItem.SizeType);
        Assert.Equal(15m, lineItem.Price);
    }

    [Fact]
    public void GivenNullParcel_WhenCalculatingParcelPrice_ThenThrowsArgumentNullException()
    {
        Parcel parcel = null!;

        var act = () => _calculator.CalculateParcelPrice(parcel);

        Assert.Throws<ArgumentNullException>(act);
    }
}

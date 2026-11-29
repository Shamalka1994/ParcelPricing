using ParcelPricing.Models;
using ParcelPricing.Exceptions;

namespace ParcelPricing.Tests.Models;

public class ParcelTests
{
    [Theory]
    [InlineData(0, 10, 10, nameof(Parcel.LengthCm))]
    [InlineData(10, 0, 10, nameof(Parcel.WidthCm))]
    [InlineData(10, 10, 0, nameof(Parcel.HeightCm))]
    [InlineData(-1, 10, 10, nameof(Parcel.LengthCm))]
    [InlineData(10, -0.5, 10, nameof(Parcel.WidthCm))]
    [InlineData(10, 10, -25, nameof(Parcel.HeightCm))]
    public void GivenZeroOrNegativeDimension_WhenCreatingParcel_ThenThrowsInvalidDimensionException(
        double length, double width, double height, string expectedDimension)
    {
        var lengthCm = (decimal)length;
        var widthCm = (decimal)width;
        var heightCm = (decimal)height;

        var act = () => new Parcel(lengthCm, widthCm, heightCm);

        var exception = Assert.Throws<InvalidDimensionException>(act);
        Assert.Equal(expectedDimension, exception.DimensionName);
    }
}

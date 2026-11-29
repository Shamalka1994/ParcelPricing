using ParcelPricing.Exceptions;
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
    [InlineData(9.9999, SizeType.Small, 3)]
    [InlineData(10.0001, SizeType.Medium, 8)]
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
    [InlineData(5, 5, 56)]
    public void GivenOneLargeDimensionInAnyPosition_WhenCalculatingParcelPrice_ThenReturnsLarge(
        double length, double width, double height)
    {
        var parcel = new Parcel((decimal)length, (decimal)width, (decimal)height);

        var lineItem = _calculator.CalculateParcelPrice(parcel);

        Assert.Equal(SizeType.Large, lineItem.SizeType);
        Assert.Equal(15m, lineItem.Price);
    }

    public static TheoryData<decimal, SizeType> ExtremeDimensions => new()
    {
        { 0.001m, SizeType.Small },
        { decimal.MaxValue, SizeType.ExtraLarge }
    };

    [Theory]
    [MemberData(nameof(ExtremeDimensions))]
    public void GivenExtremeDimension_WhenCalculatingParcelPrice_ThenReturnsExpectedSizeType(
        decimal length, SizeType expectedSizeType)
    {
        var parcel = new Parcel(length, 1m, 1m);

        var lineItem = _calculator.CalculateParcelPrice(parcel);

        Assert.Equal(expectedSizeType, lineItem.SizeType);
    }

    [Theory]
    [InlineData(50, 50, 50, SizeType.Large)]
    [InlineData(10, 10, 9, SizeType.Medium)]
    public void GivenTiedLargestDimensions_WhenCalculatingParcelPrice_ThenReturnsSizeTypeOfLargestDimension(
        double length, double width, double height, SizeType expectedSizeType)
    {
        var parcel = new Parcel((decimal)length, (decimal)width, (decimal)height);

        var lineItem = _calculator.CalculateParcelPrice(parcel);

        Assert.Equal(expectedSizeType, lineItem.SizeType);
    }

    [Fact]
    public void GivenNullParcel_WhenCalculatingParcelPrice_ThenThrowsArgumentNullException()
    {
        Parcel parcel = null!;

        var act = () => _calculator.CalculateParcelPrice(parcel);

        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void GivenMixedOrder_WhenCalculatingTotalCost_ThenReturnsItemsInInputOrderWithSummedTotal()
    {
        var parcels = new List<Parcel>
        {
            new(5m, 5m, 5m),
            new(20m, 20m, 20m),
            new(5m, 15m, 56m),
            new(100m, 10m, 10m)
        };

        var quote = _calculator.CalculateTotalCost(parcels);

        Assert.Equal(parcels, quote.Items.Select(i => i.Parcel));
        Assert.Equal(
            [SizeType.Small, SizeType.Medium, SizeType.Large, SizeType.ExtraLarge],
            quote.Items.Select(i => i.SizeType));
        Assert.Equal([3m, 8m, 15m, 25m], quote.Items.Select(i => i.Price));
        Assert.Equal(51m, quote.Total);
    }

    [Fact]
    public void GivenSpeedyShippingOff_WhenCalculatingTotalCost_ThenNoExtrasAndTotalUnchanged()
    {
        var parcels = MixedOrder();

        var quote = _calculator.CalculateTotalCost(parcels, speedyShipping: false);

        Assert.Empty(quote.Extras);
        Assert.Equal(51m, quote.Total);
    }

    [Fact]
    public void GivenSpeedyShippingOn_WhenCalculatingTotalCost_ThenAddsSpeedyExtraAndDoublesTotal()
    {
        var parcels = MixedOrder();

        var quote = _calculator.CalculateTotalCost(parcels, speedyShipping: true);

        Assert.Equal([3m, 8m, 15m, 25m], quote.Items.Select(i => i.Price));
        var extra = Assert.Single(quote.Extras);
        Assert.Equal(new ExtraLineItem("Speedy shipping", 51m), extra);
        Assert.Equal(102m, quote.Total);
    }

    [Fact]
    public void GivenSpeedyShippingOnWithEmptyOrder_WhenCalculatingTotalCost_ThenAddsZeroSpeedyExtraAndZeroTotal()
    {
        var parcels = new List<Parcel>();

        var quote = _calculator.CalculateTotalCost(parcels, speedyShipping: true);

        Assert.Empty(quote.Items);
        var extra = Assert.Single(quote.Extras);
        Assert.Equal(new ExtraLineItem("Speedy shipping", 0m), extra);
        Assert.Equal(0m, quote.Total);
    }

    private static List<Parcel> MixedOrder() =>
    [
        new(5m, 5m, 5m),
        new(20m, 20m, 20m),
        new(5m, 15m, 56m),
        new(100m, 10m, 10m)
    ];

    [Fact]
    public void GivenEmptyOrder_WhenCalculatingTotalCost_ThenReturnsNoItemsAndZeroTotal()
    {
        var parcels = new List<Parcel>();

        var quote = _calculator.CalculateTotalCost(parcels);

        Assert.Empty(quote.Items);
        Assert.Equal(0m, quote.Total);
    }

    [Fact]
    public void GivenNullOrder_WhenCalculatingTotalCost_ThenThrowsArgumentNullException()
    {
        IReadOnlyList<Parcel> parcels = null!;

        var act = () => _calculator.CalculateTotalCost(parcels);

        Assert.Throws<ArgumentNullException>(act);
    }

    [Fact]
    public void GivenSingleParcelOrder_WhenCalculatingTotalCost_ThenTotalEqualsParcelPrice()
    {
        var parcel = new Parcel(20m, 20m, 20m);

        var quote = _calculator.CalculateTotalCost([parcel]);

        var item = Assert.Single(quote.Items);
        Assert.Equal(8m, item.Price);
        Assert.Equal(8m, quote.Total);
    }

    [Fact]
    public void GivenSameParcelTwice_WhenCalculatingTotalCost_ThenChargesEachOccurrence()
    {
        var parcel = new Parcel(5m, 5m, 5m);

        var quote = _calculator.CalculateTotalCost([parcel, parcel]);

        Assert.Equal(2, quote.Items.Count);
        Assert.All(quote.Items, i => Assert.Same(parcel, i.Parcel));
        Assert.Equal(6m, quote.Total);
    }

    [Fact]
    public void GivenOrderWithNullParcel_WhenCalculatingTotalCost_ThenThrowsArgumentNullException()
    {
        var parcels = new List<Parcel> { new(5m, 5m, 5m), null! };

        var act = () => _calculator.CalculateTotalCost(parcels);

        Assert.Throws<ArgumentNullException>(act);
    }

    [Theory]
    [InlineData(0, 5, 5)]
    [InlineData(5, -1, 5)]
    public void GivenOrderWithZeroOrNegativeDimension_WhenCalculatingTotalCost_ThenThrowsInvalidDimensionException(
        double length, double width, double height)
    {
        var validParcel = new Parcel(5m, 5m, 5m);

        var act = () => _calculator.CalculateTotalCost(
            [validParcel, new Parcel((decimal)length, (decimal)width, (decimal)height)]);

        Assert.Throws<InvalidDimensionException>(act);
    }
}

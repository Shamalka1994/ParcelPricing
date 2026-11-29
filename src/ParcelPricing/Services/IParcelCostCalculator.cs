using ParcelPricing.Models;

namespace ParcelPricing.Services;

public interface IParcelCostCalculator
{
    ParcelLineItem CalculateParcelPrice(Parcel parcel);

    OrderQuote CalculateTotalCost(IReadOnlyList<Parcel> parcels, bool speedyShipping = false);
}

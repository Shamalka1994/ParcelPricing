using ParcelPricing.Models;

namespace ParcelPricing.Services;

public interface IParcelCostCalculator
{
    ParcelLineItem CalculateParcelPrice(Parcel parcel);
}

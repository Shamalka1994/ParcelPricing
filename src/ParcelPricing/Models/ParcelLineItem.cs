namespace ParcelPricing.Models;

/// <summary>A priced parcel with the size type it was charged as.</summary>
public record ParcelLineItem(Parcel Parcel, SizeType SizeType, decimal Price);

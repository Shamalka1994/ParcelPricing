namespace ParcelPricing.Models;

/// <summary>An order-level charge added on top of the parcel costs.</summary>
public record ExtraLineItem(string Name, decimal Cost);

namespace ParcelPricing.Exceptions;

/// <summary>Thrown when a parcel dimension is zero or negative.</summary>
public class InvalidDimensionException : Exception
{
    public InvalidDimensionException(string dimensionName, decimal value)
        : base($"{dimensionName} must be greater than zero but was {value}.")
    {
        DimensionName = dimensionName;
        Value = value;
    }

    public string DimensionName { get; }

    public decimal Value { get; }
}

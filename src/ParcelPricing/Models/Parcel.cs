namespace DefaultNamespace;

/// <summary>A box-shaped parcel with dimensions in centimetres.</summary>
public record Parcel
{
    /// <exception cref="ArgumentOutOfRangeException">Thrown when any dimension is zero or negative.</exception>
    public Parcel(decimal lengthCm, decimal widthCm, decimal heightCm)
    {
        LengthCm = lengthCm;
        WidthCm = widthCm;
        HeightCm = heightCm;
    }

    public decimal LengthCm
    {
        get;
        init => field = EnsurePositive(nameof(LengthCm), value);
    }

    public decimal WidthCm
    {
        get;
        init => field = EnsurePositive(nameof(WidthCm), value);
    }

    public decimal HeightCm
    {
        get;
        init => field = EnsurePositive(nameof(HeightCm), value);
    }

    private static decimal EnsurePositive(string paramName, decimal value)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, paramName);
        return value;
    }
}

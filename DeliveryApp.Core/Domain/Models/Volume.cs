using CSharpFunctionalExtensions;
using Errs;

namespace DeliveryApp.Core.Domain.Models;

public class Volume : ValueObject
{
    private Volume() { }

    public int Liters { get; private init; }

    public static Result<Volume, Error> Create(int liters)
    {
        if (liters > 0)
            return new Volume { Liters = liters };

        return GeneralErrors.ValueMustBeGreaterThan(nameof(Liters), liters, 0);
    }

    public static Volume operator +(Volume volume1, Volume volume2)
    {
        if (volume1 is null || volume2 is null)
            throw new VolumeException("Cannot add volumes with '+' when either operand is null.");

        return new Volume { Liters = checked(volume1.Liters + volume2.Liters) };
    }

    public static bool operator >(Volume volume1, Volume volume2)
    {
        if (volume1 is null || volume2 is null)
            throw new VolumeException("Cannot compare volumes with '>' when either operand is null.");

        return volume1.Liters > volume2.Liters;
    }

    public static bool operator <(Volume volume1, Volume volume2)
    {
        if (volume1 is null || volume2 is null)
            throw new VolumeException("Cannot compare volumes with '<' when either operand is null.");

        return volume1.Liters < volume2.Liters;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Liters;
    }
}

public class VolumeException(string message) : Exception(message);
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

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Liters;
    }
}
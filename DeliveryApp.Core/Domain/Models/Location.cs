using CSharpFunctionalExtensions;
using Errs;

namespace DeliveryApp.Core.Domain.Models;

public class Location : ValueObject
{
    public int X { get; private set; }

    public int Y { get; private set; }

    private Location() { }

    public static Result<Location, Error> Create(int x, int y)
    {
        if (x < 1 || 10 < x)
            return GeneralErrors.ValueMustBeBetween(nameof(X), x, 1, 10);
        if (y < 1 || 10 < y)
            return GeneralErrors.ValueMustBeBetween(nameof(Y), y, 1, 10);

        return new Location { X = x, Y = y };
    }

    public int GetDestination(Location location)
    {
        var diffX = X > location.X ? (X - location.X) : (location.X - X);
        var diffY = Y > location.Y ? (Y - location.Y) : (location.Y - Y);

        return diffX + diffY;
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return X;
        yield return Y;
    }
}
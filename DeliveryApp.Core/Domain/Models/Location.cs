using CSharpFunctionalExtensions;
using Errs;

namespace DeliveryApp.Core.Domain.Models;

public class Location : ValueObject
{
    private const int MinX = 1, MaxX = 10;
    private const int MinY = 1, MaxY = 10;

    public int X { get; private set; }

    public int Y { get; private set; }

    private Location() { }

    public static Result<Location, Error> Create(int x, int y)
    {
        if (x < MinX || MaxX < x)
            return GeneralErrors.ValueMustBeBetween(nameof(X), x, MinX, MaxX);
        if (y < MinY || MaxY < y)
            return GeneralErrors.ValueMustBeBetween(nameof(Y), y, MinY, MaxY);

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
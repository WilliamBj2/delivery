using CSharpFunctionalExtensions;
using Errs;

namespace DeliveryApp.Core.Domain.Models.CourierAggregate;

public class Assignment : Entity<Guid>
{
    private Assignment() { }

    private Assignment(Guid orderId, Volume volume, Location location)
    {
        OrderId = orderId;
        Volume = volume;
        Location = location;

        Status = Status.Assigned;
    }

    public Guid OrderId { get; private init; }

    public Volume Volume { get; private init; }

    public Location Location { get; private init; }

    public Status Status { get; private set; }

    public static Result<Assignment, Error> Create(Guid orderId, Volume volume, Location location)
    {
        return new Assignment(orderId, volume, location);
    }

    public UnitResult<Error> Complete(Location courierLocation)
    {
        var diffX = Math.Abs(Location.X - courierLocation.X);
        if (diffX > 1)
            GeneralErrors.ValueMustBeLessOrEqual(nameof(diffX), diffX, 1);

        var diffY = Math.Abs(Location.Y - courierLocation.Y);
        if (diffY > 1)
            GeneralErrors.ValueMustBeLessOrEqual(nameof(diffY), diffY, 1);

        Status = Status.Completed;

        return UnitResult.Success<Error>();
    }
}
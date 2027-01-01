using CSharpFunctionalExtensions;
using Errs;

namespace DeliveryApp.Core.Domain.Models.CourierAggregate;

public class Assignment : Entity<Guid>
{
    private Assignment() { }

    private Assignment(Guid orderId, Volume volume, Location location) : base(Guid.CreateVersion7())
    {
        OrderId = orderId;
        Volume = volume;
        Location = location;
    }

    public Guid OrderId { get; private init; }

    public Volume Volume { get; private init; }

    public Location Location { get; private init; }

    public Status Status { get; private set; } = Status.Assigned;

    public static Result<Assignment, Error> Create(Guid orderId, Volume volume, Location location)
    {
        return new Assignment(orderId, volume, location);
    }

    public UnitResult<Error> Complete(Location courierLocation)
    {
        var destination = courierLocation.GetDestination(Location);
        if (destination > 1)
            return GeneralErrors.ValueMustBeLessOrEqual(nameof(destination), destination, 1);

        Status = Status.Completed;

        return UnitResult.Success<Error>();
    }
}
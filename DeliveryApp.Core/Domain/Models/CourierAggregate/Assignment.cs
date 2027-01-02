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
        if (orderId == Guid.Empty)
            throw new AssignmentException($"Cannot create an assignment because '{nameof(orderId)}' is empty.");
        if (volume is null)
            throw new AssignmentException($"Cannot create an assignment because '{nameof(volume)}' is null.");
        if (location is null)
            throw new AssignmentException($"Cannot create an assignment because '{nameof(location)}' is null.");

        return new Assignment(orderId, volume, location);
    }

    public UnitResult<Error> Complete(Location courierLocation)
    {
        if (courierLocation is null)
            throw new AssignmentException($"Cannot complete an assignment because '{nameof(courierLocation)}' is null.");

        var destination = courierLocation.GetDestination(Location);
        if (destination > 1)
            return GeneralErrors.ValueMustBeLessOrEqual(nameof(destination), destination, 1);

        Status = Status.Completed;

        return UnitResult.Success<Error>();
    }
}

public class AssignmentException(string message) : Exception(message);
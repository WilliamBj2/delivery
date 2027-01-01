using CSharpFunctionalExtensions;
using Ddd;
using DeliveryApp.Core.Domain.Models.OrderAggregate;
using Errs;

namespace DeliveryApp.Core.Domain.Models.CourierAggregate;

public class Courier : Aggregate<Guid>
{
    private Courier() { }

    private Courier(string name, Location location) : base(Guid.CreateVersion7())
    {
        Name = name;
        Location = location;
    }

    public string Name { get; private init; }

    public Location Location { get; private set; }

    public Volume MaxVolume { get; private init; } = Volume.Create(20).Value;

    public List<Assignment> Assignments { get; private init; } = [];

    public static Result<Courier, Error> Create(string name, Location location)
    {
        return new Courier(name, location);
    }

    public Result<Assignment, Error> AcceptOrder(Order order)
    {
        var totalVolume = Assignments.Sum(x => x.Volume.Liters);

        if ((totalVolume + order.Volume.Liters) > MaxVolume.Liters)
            return CourierErrors
                .CourierVolumeCapacityExceeded(MaxVolume, order.Volume);

        var assignment = Assignment.Create(order.Id, order.Volume, order.Location);
        if (assignment.IsSuccess)
        {
            Assignments.Add(assignment.Value);
            return assignment;
        }
        else
        {
            return assignment.Error;
        }
    }

    public UnitResult<Error> CompleteAssignment(Guid orderId)
    {
        var assignment = Assignments.FirstOrDefault(x => x.Id == orderId);
        if (assignment is null)
            return CourierErrors.CourierAssignmentNotFound(orderId);

        var result = assignment.Complete(Location);
        return result.IsFailure
            ? result.Error
            : Result.Success<Error>();
    }

    public UnitResult<Error> SetLocation(Location newLocation)
    {
        var destination = Location.GetDestination(newLocation);
        if (destination > 1)
            return CourierErrors.InvalidCourierMovement(destination);

        Location = newLocation;

        return Result.Success<Error>();
    }
}

public static class CourierErrors
{
    public static Error CourierVolumeCapacityExceeded(Volume maxVolume, Volume requestedVolume)
    {
        return new Error(
            $"{nameof(Courier).ToLowerInvariant()}.volume.capacity.exceeded",
            $"Courier's maximum volume capacity ({maxVolume}) is exceeded by requested volume ({requestedVolume})."
        );
    }

    public static Error InvalidCourierMovement(int destination)
    {
        return new Error(
            $"{nameof(Courier).ToLowerInvariant()}.invalid.movement",
            $"Courier attempted an invalid movement to destination '{destination}'."
        );
    }

    public static Error CourierAssignmentNotFound(Guid orderId)
    {
        return new Error(
            $"{nameof(Courier).ToLowerInvariant()}.assignment.not.found",
            $"No active courier assignment was found for the order with ID '{orderId}'."
        );
    }
}
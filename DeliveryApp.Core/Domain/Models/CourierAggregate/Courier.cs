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

    private Dictionary<Guid, Assignment> Assignments { get; } = [];

    public static Result<Courier, Error> Create(string name, Location location)
    {
        if (string.IsNullOrWhiteSpace(name))
            return CourierErrors.NameIsRequired();
        if (location is null)
            throw new CourierException($"Cannot create a courier because '{nameof(location)}' is null.");

        return new Courier(name, location);
    }

    public UnitResult<Error> CanAcceptOrder(Order order)
    {
        if (order is null)
            throw new CourierException(
                $"Cannot determine whether the courier can accept the order because '{nameof(order)}' is null.");

        if (Assignments.ContainsKey(order.Id))
            return CourierErrors
                .OrderAlreadyAssigned(order.Id);

        if (order.Volume > MaxVolume)
            return CourierErrors
                .CourierVolumeCapacityExceeded(MaxVolume, order.Volume);

        var totalVolume = Assignments.Values
            .Aggregate(
                order.Volume,
                (total, assignment) => total + assignment.Volume
            );

        if (totalVolume > MaxVolume)
            return CourierErrors
                .CourierVolumeCapacityExceeded(MaxVolume, order.Volume);

        return UnitResult.Success<Error>();
    }

    public UnitResult<Error> AcceptOrder(Order order)
    {
        var result = CanAcceptOrder(order);
        if (result.IsFailure)
            return result.Error;

        var assignment = Assignment.Create(order.Id, order.Volume, order.Location);
        if (assignment.IsFailure)
            return assignment.Error;

        Assignments.Add(order.Id, assignment.Value);
        return Result
            .Success<Error>();
    }

    public UnitResult<Error> CompleteAssignment(Guid orderId)
    {
        if (orderId == Guid.Empty)
            throw new CourierException($"Cannot complete an assignment because '{nameof(orderId)}' is empty.");

        if (Assignments.TryGetValue(orderId, out var assignment))
        {
            var result = assignment.Complete(Location);
            if (result.IsSuccess)
            {
                Assignments.Remove(orderId);
                return Result
                    .Success<Error>();
            }

            return result.Error;
        }

        return CourierErrors.CourierAssignmentNotFound(orderId);
    }

    public UnitResult<Error> MoveTo(Location newLocation)
    {
        if (newLocation is null)
            throw new CourierException($"Cannot move the courier because '{nameof(newLocation)}' is null.");

        var destination = Location.GetDestination(newLocation);
        if (destination > 1)
            return CourierErrors.InvalidCourierMovement(destination);

        Location = newLocation;

        return Result.Success<Error>();
    }
}

public static class CourierErrors
{
    public static Error NameIsRequired()
    {
        return new Error(
            $"{nameof(Courier).ToLowerInvariant()}.name.required",
            "The courier's name must contain at least one non-whitespace character."
        );
    }

    public static Error OrderAlreadyAssigned(Guid orderId)
    {
        return new Error(
            $"{nameof(Courier).ToLowerInvariant()}.order.already.assigned",
            $"Order '{orderId}' has already been assigned to a courier."
        );
    }

    public static Error CourierVolumeCapacityExceeded(Volume maxVolume, Volume requestedVolume)
    {
        return new Error(
            $"{nameof(Courier).ToLowerInvariant()}.volume.capacity.exceeded",
            $"Accepting this order ({requestedVolume.Liters}) would exceed the courier's capacity of {maxVolume.Liters}."
        );
    }

    public static Error InvalidCourierMovement(int destination)
    {
        return new Error(
            $"{nameof(Courier).ToLowerInvariant()}.invalid.movement",
            $"The requested move is {destination} cells. A courier can move at most one cell per step."
        );
    }

    public static Error CourierAssignmentNotFound(Guid orderId)
    {
        return new Error(
            $"{nameof(Courier).ToLowerInvariant()}.assignment.not.found",
            $"The courier has no active assignment for order '{orderId}'."
        );
    }
}

public class CourierException(string message) : Exception(message);
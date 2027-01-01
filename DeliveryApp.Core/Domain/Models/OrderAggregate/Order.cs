using CSharpFunctionalExtensions;
using Ddd;
using Errs;

namespace DeliveryApp.Core.Domain.Models.OrderAggregate;

public class Order : Aggregate<Guid>
{
    private Order() { }

    private Order(Guid id, Location location, Volume volume) : base(id)
    {
        Location = location;
        Volume = volume;
    }

    public Location Location { get; private init; }

    public Volume Volume { get; private init; }

    public OrderStatus OrderStatus { get; private set; } = OrderStatus.Created;

    public static Result<Order, Error> Create(Guid id, Location location, Volume volume)
    {
        return new Order(id, location, volume);
    }

    public UnitResult<Error> SetAssigned()
    {
        if (OrderStatus == OrderStatus.Created)
        {
            OrderStatus = OrderStatus.Assigned;
            return Result
                .Success<Error>();
        }

        return OrderErrors.OrderCannotBeTransitionedToStatus(OrderStatus, OrderStatus.Assigned);
    }

    public UnitResult<Error> SetCompleted()
    {
        if (OrderStatus == OrderStatus.Assigned)
        {
            OrderStatus = OrderStatus.Completed;
            return Result
                .Success<Error>();
        }

        return OrderErrors.OrderCannotBeTransitionedToStatus(OrderStatus, OrderStatus.Completed);
    }
}

public static class OrderErrors
{
    public static Error OrderCannotBeTransitionedToStatus(OrderStatus statusFrom, OrderStatus statusTo)
    {
        return new Error(
            $"{nameof(Order).ToLowerInvariant()}.cannot.be.transitioned.to.status",
            $"Status transition from \"{statusFrom.Name}\" to \"{statusTo.Name}\" is not allowed."
        );
    }
}
using CSharpFunctionalExtensions;
using Ddd;
using Errs;

namespace DeliveryApp.Core.Domain.Models.OrderAggregate;

public class Order : Aggregate<Guid>
{
    private Order() { }

    private Order(Guid id, Volume volume, Location location) : base(id)
    {
        Volume = volume;
        Location = location;
    }

    public Location Location { get; private init; }

    public Volume Volume { get; private init; }

    public OrderStatus OrderStatus { get; private set; } = OrderStatus.Created;

    public static Result<Order, Error> Create(Guid id, Volume volume, Location location)
    {
        if (id == Guid.Empty)
            throw new OrderException($"Cannot create an order because '{nameof(id)}' is empty.");
        if (volume is null)
            throw new OrderException($"Cannot create an order because '{nameof(volume)}' is null.");
        if (location is null)
            throw new OrderException($"Cannot create an order because '{nameof(location)}' is null.");

        return new Order(id, volume, location);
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

public class OrderException(string message) : Exception(message);
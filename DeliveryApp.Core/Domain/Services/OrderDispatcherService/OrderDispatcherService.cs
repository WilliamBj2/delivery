using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Models.CourierAggregate;
using DeliveryApp.Core.Domain.Models.OrderAggregate;
using Errs;

namespace DeliveryApp.Core.Domain.Services.OrderDispatcherService;

public class OrderDispatcherService : IOrderDispatcherService
{
    public Result<Courier, Error> AssignOrder(Order order, List<Courier> couriers)
    {
        if (order is null)
            throw new OrderDispatcherServiceException($"Cannot assign an order because '{nameof(order)}' is null.");

        if (order.OrderStatus != OrderStatus.Created)
            return OrderDispatcherServiceErrors.OrderIsAlreadyAssigned(order.OrderStatus);

        if (couriers is { Count: > 0 })
        {
            var orderedCouriers = couriers.OrderBy(x => x.Location.GetDestination(order.Location));

            foreach (var courier in orderedCouriers)
            {
                if (courier.AcceptOrder(order).IsSuccess)
                {
                    var result = order.SetAssigned();
                    return result.IsSuccess
                        ? courier
                        : result.Error;
                }
            }
        }

        return OrderDispatcherServiceErrors.ThereAreNoSuitableCouriers();
    }
}

public static class OrderDispatcherServiceErrors
{
    public static Error OrderIsAlreadyAssigned(OrderStatus orderStatus)
    {
        return new Error(
            $"{nameof(OrderDispatcherService).ToLowerInvariant()}.order.already.assigned",
            $"Cannot assign an order with status '{orderStatus.Name}'. The required status is '{OrderStatus.Created.Name}'.");
    }

    public static Error ThereAreNoSuitableCouriers()
    {
        return new Error(
            $"{nameof(OrderDispatcherService).ToLowerInvariant()}.no.suitable.couriers",
            "No courier can accept this order.");
    }
}

public class OrderDispatcherServiceException(string message) : Exception(message);
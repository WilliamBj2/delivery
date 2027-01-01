using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Models.CourierAggregate;
using DeliveryApp.Core.Domain.Models.OrderAggregate;
using Errs;

namespace DeliveryApp.Core.Domain.Services.OrderDispatcherService;

public class OrderDispatcherService : IOrderDispatcherService
{
    public Result<Courier, Error> AssignOrder(Order order, List<Courier> couriers)
    {
        if (order.OrderStatus != OrderStatus.Created)
            return OrderDispatcherServiceErrors.OrderIsAlreadyAssigned(order.OrderStatus);

        var orderedCouriers =
            couriers.OrderBy(x => x.Location.GetDestination(order.Location));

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

        return OrderDispatcherServiceErrors.ThereAreNoSuitableCouriers();
    }
}

public static class OrderDispatcherServiceErrors
{
    public static Error OrderIsAlreadyAssigned(OrderStatus orderStatus)
    {
        return new Error(
            $"{nameof(OrderDispatcherService).ToLowerInvariant()}.order.already.assigned",
            $"Order with status \"{orderStatus.Name}\" cannot be assigned to a courier.");
    }

    public static Error ThereAreNoSuitableCouriers()
    {
        return new Error(
            $"{nameof(OrderDispatcherService).ToLowerInvariant()}.no.suitable.couriers",
            "No suitable courier was found to accept the order.");
    }
}
using CSharpFunctionalExtensions;
using DeliveryApp.Core.Domain.Models.CourierAggregate;
using DeliveryApp.Core.Domain.Models.OrderAggregate;
using Errs;

namespace DeliveryApp.Core.Domain.Services.OrderDispatcherService;

public interface IOrderDispatcherService
{
    Result<Courier, Error> AssignOrder(Order order, List<Courier> couriers);
}
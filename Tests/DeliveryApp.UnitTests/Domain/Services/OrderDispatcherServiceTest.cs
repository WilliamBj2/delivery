using System;
using System.Collections.Generic;
using DeliveryApp.Core.Domain.Models;
using DeliveryApp.Core.Domain.Models.CourierAggregate;
using DeliveryApp.Core.Domain.Models.OrderAggregate;
using DeliveryApp.Core.Domain.Services.OrderDispatcherService;
using FluentAssertions;
using Xunit;

namespace DeliveryApp.UnitTests.Domain.Services;

public class OrderDispatcherServiceShould
{
    [Fact]
    public void ReturnErrorWhenOrderIsAlreadyAssigned()
    {
        // Arrange
        var location = Location.Create(3, 7).Value;
        var order =
            Order.Create(Guid.CreateVersion7(), location, Volume.Create(1).Value).Value;

        var firstCourier =
            Courier.Create("Alex", location).Value;
        var secondCourier =
            Courier.Create("Sam", location).Value;

        var service = new OrderDispatcherService();
        service.AssignOrder(
            order, [firstCourier]).IsSuccess.Should().BeTrue();

        // Act
        var result = service.AssignOrder(order, [secondCourier]);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should()
            .Be(OrderDispatcherServiceErrors.OrderIsAlreadyAssigned(OrderStatus.Assigned));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void ReturnErrorWhenThereAreNoSuitableCouriers(int courierCount)
    {
        // Arrange
        var location = Location.Create(3, 7).Value;
        var order =
            Order.Create(Guid.CreateVersion7(), location, Volume.Create(21).Value).Value;

        var couriers = new List<Courier>();

        for (var i = 0; i < courierCount; i++)
            couriers.Add(Courier.Create($"Courier {i}", location).Value);

        var service = new OrderDispatcherService();

        // Act
        var result = service.AssignOrder(order, couriers);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should()
            .Be(OrderDispatcherServiceErrors.ThereAreNoSuitableCouriers());

        order.OrderStatus.Should().Be(OrderStatus.Created);
    }
}
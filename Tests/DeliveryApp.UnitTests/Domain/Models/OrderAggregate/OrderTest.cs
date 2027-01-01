using System;
using System.Collections.Generic;
using DeliveryApp.Core.Domain.Models;
using DeliveryApp.Core.Domain.Models.OrderAggregate;
using FluentAssertions;
using Xunit;

namespace DeliveryApp.UnitTests.Domain.Models.OrderAggregate;

public class OrderShould
{
    [Theory, MemberData(nameof(CorrectData))]
    public void BeCorrectWhenParamsAreCorrectOnCreated(Guid id, Location location, Volume volume)
    {
        // Act
        var order = Order.Create(id, location, volume);

        // Assert
        order.IsSuccess.Should().BeTrue();

        order.Value
            .Id.Should().Be(id);
        order.Value
            .Location.Should().Be(location);
        order.Value
            .Volume.Should().Be(volume);
        order.Value
            .OrderStatus.Should().Be(OrderStatus.Created);
    }

    [Fact]
    public void BeAssignedWhenStatusIsCreated()
    {
        // Arrange
        var order = Order.Create(Guid.CreateVersion7(), Location.Create(3, 7).Value, Volume.Create(1).Value).Value;

        // Act
        var result = order.SetAssigned();

        // Assert
        result.IsSuccess.Should().BeTrue();

        order.OrderStatus.Should().Be(OrderStatus.Assigned);
    }

    [Fact]
    public void BeCompletedWhenStatusIsAssigned()
    {
        // Arrange
        var order = Order.Create(Guid.CreateVersion7(), Location.Create(3, 7).Value, Volume.Create(1).Value).Value;

        order.SetAssigned();

        // Act
        var result = order.SetCompleted();

        // Assert
        result.IsSuccess.Should().BeTrue();

        order.OrderStatus.Should().Be(OrderStatus.Completed);
    }

    public static IEnumerable<object[]> CorrectData =>
        [
            [Guid.CreateVersion7(), Location.Create(1, 1).Value, Volume.Create(1).Value],
            [Guid.CreateVersion7(), Location.Create(10, 10).Value, Volume.Create(100).Value],
        ];
}
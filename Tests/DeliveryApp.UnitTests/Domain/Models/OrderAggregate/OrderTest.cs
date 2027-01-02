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
    public void BeCorrectWhenParamsAreCorrectOnCreated(Guid id, Volume volume, Location location)
    {
        // Act
        var order = Order.Create(id, volume, location);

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

    [Theory, MemberData(nameof(InvalidData))]
    public void ThrowWhenCreatedWithInvalidArguments(Guid id, Volume volume, Location location)
    {
        // Act
        Action create = () => Order.Create(id, volume, location);

        // Assert
        create.Should().Throw<OrderException>()
            .Which.Message
            .Should().ContainEquivalentOf(nameof(Order));
    }

    [Fact]
    public void BeAssignedWhenStatusIsCreated()
    {
        // Arrange
        var order = Order.Create(Guid.CreateVersion7(), Volume.Create(1).Value, Location.Create(3, 7).Value).Value;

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
        var order = Order.Create(Guid.CreateVersion7(), Volume.Create(1).Value, Location.Create(3, 7).Value).Value;

        order.SetAssigned();

        // Act
        var result = order.SetCompleted();

        // Assert
        result.IsSuccess.Should().BeTrue();

        order.OrderStatus.Should().Be(OrderStatus.Completed);
    }

    public static IEnumerable<object[]> CorrectData =>
        [
            [Guid.CreateVersion7(), Volume.Create(1).Value, Location.Create(1, 1).Value],
            [Guid.CreateVersion7(), Volume.Create(100).Value, Location.Create(10, 10).Value],
        ];

    public static IEnumerable<object[]> InvalidData =>
        [
            [Guid.Empty, Volume.Create(1).Value, Location.Create(1, 1).Value],
            [Guid.CreateVersion7(), null, Location.Create(1, 1).Value],
            [Guid.CreateVersion7(), Volume.Create(1).Value, null],
        ];
}
using System;
using System.Collections.Generic;
using DeliveryApp.Core.Domain.Models;
using DeliveryApp.Core.Domain.Models.CourierAggregate;
using DeliveryApp.Core.Domain.Models.OrderAggregate;
using FluentAssertions;
using Xunit;

namespace DeliveryApp.UnitTests.Domain.Models.CourierAggregate;

public class CourierShould
{
    [Theory, MemberData(nameof(CorrectData))]
    public void BeCorrectWhenParamsAreCorrectOnCreated(string name, Location location)
    {
        // Act
        var courier = Courier.Create(name, location);

        // Assert
        courier.IsSuccess.Should().BeTrue();

        courier.Value
            .Name.Should().Be(name);
        courier.Value
            .Location.Should().Be(location);
        courier.Value
            .MaxVolume.Should().Be(Volume.Create(20).Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ReturnErrorWhenNameIsMissing(string name)
    {
        // Act
        var courier = Courier.Create(name, Location.Create(1, 1).Value);

        // Assert
        courier.IsFailure.Should().BeTrue();
        courier.Error.Should()
            .Be(CourierErrors.NameIsRequired());
    }

    [Fact]
    public void ThrowWhenCreatedWithoutLocation()
    {
        // Act
        Action create = () => Courier.Create("Courier", null);

        // Assert
        create.Should().Throw<CourierException>()
            .Which.Message
            .Should().ContainEquivalentOf(nameof(Courier));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(19)]
    public void AcceptOrderWhenVolumeIsWithinCapacity(int liters)
    {
        // Arrange
        var courier =
            Courier.Create("Courier", Location.Create(1, 1).Value).Value;
        var order =
            Order.Create(Guid.CreateVersion7(), Volume.Create(liters).Value, Location.Create(3, 7).Value).Value;

        // Act
        var assignment = courier.AcceptOrder(order);

        // Assert
        assignment.IsSuccess.Should().BeTrue();

        courier.CanAcceptOrder(order)
            .Error
            .Should().Be(CourierErrors.OrderAlreadyAssigned(order.Id));
    }

    [Fact]
    public void ReturnErrorWhenAssignmentIsNotFound()
    {
        // Arrange
        var courier =
            Courier.Create("Courier", Location.Create(3, 7).Value).Value;
        var orderId =
            Guid.CreateVersion7();

        // Act
        var result = courier.CompleteAssignment(orderId);

        // Assert
        result.IsFailure
            .Should().BeTrue();
        result.Error
            .Should().Be(CourierErrors.CourierAssignmentNotFound(orderId));
    }

    public static IEnumerable<object[]> CorrectData =>
        [
            ["Courier 1", Location.Create(1, 1).Value],
            ["Courier 2", Location.Create(10, 10).Value],
        ];
}
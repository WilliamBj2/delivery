using System;
using System.Collections.Generic;
using DeliveryApp.Core.Domain.Models;
using DeliveryApp.Core.Domain.Models.CourierAggregate;
using FluentAssertions;
using Xunit;

namespace DeliveryApp.UnitTests.Domain.Models.CourierAggregate;

public class AssignmentShould
{
    [Theory, MemberData(nameof(CorrectData))]
    public void BeCorrectWhenParamsAreCorrectOnCreated(Guid orderId, Volume volume, Location location)
    {
        // Act
        var assignment = Assignment.Create(orderId, volume, location);

        // Assert
        assignment.IsSuccess.Should().BeTrue();

        assignment.Value
            .OrderId.Should().Be(orderId);
        assignment.Value
            .Volume.Should().Be(volume);
        assignment.Value
            .Location.Should().Be(location);

        assignment.Value.Status.Should().Be(Status.Assigned);
    }

    public static IEnumerable<object[]> CorrectData =>
        [
            [
                Guid.CreateVersion7(), Volume.Create(1).Value, Location.Create(3, 7).Value
            ],
            [
                Guid.CreateVersion7(), Volume.Create(100).Value, Location.Create(3, 7).Value
            ],
        ];
}
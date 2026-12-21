using System.Collections.Generic;
using DeliveryApp.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace DeliveryApp.UnitTests.Domain.Models;

public class LocationShould
{
    [Theory]
    [InlineData(1, 1)]
    [InlineData(5, 5)]
    [InlineData(10, 10)]
    public void BeCorrectWhenParamsAreCorrectOnCreated(int x, int y)
    {
        // Act
        var location = Location.Create(x, y);

        // Assert
        location.IsSuccess.Should().BeTrue();

        location
            .Value.X.Should().Be(x);
        location
            .Value.Y.Should().Be(y);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(10, 11)]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(-1, -1)]
    public void ReturnErrorWhenParamsAreNotCorrectOnCreated(int x, int y)
    {
        // Act
        var location = Location.Create(x, y);

        // Assert
        location.IsSuccess
            .Should().BeFalse();
        location.Error
            .Should().NotBeNull();
    }

    [Fact]
    public void BeEqualWhenAllPropertiesAreEqual()
    {
        // Arrange
        var location1 = Location.Create(3, 7).Value;
        var location2 = Location.Create(3, 7).Value;

        // Act
        var result = location1 == location2;

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void BeNotEqualWhenOneOfPropertiesIsNotEqual()
    {
        // Arrange
        var location1 = Location.Create(3, 7).Value;
        var location2 = Location.Create(7, 3).Value;

        // Act
        var result = location1 == location2;

        // Assert
        result.Should().BeFalse();
    }

    [Theory, MemberData(nameof(LocationData))]
    public void ReturnDestinationFromAnotherLocation(Location location1, Location location2, int destination)
    {
        // Act
        var resultDestination = location1.GetDestination(location2);

        // Assert
        resultDestination.Should().Be(destination);
    }

    public static IEnumerable<object[]> LocationData =>
        [
            [Location.Create(1, 1).Value, Location.Create(1, 1).Value, 0],
            [Location.Create(3, 7).Value, Location.Create(6, 2).Value, 8],
        ];
}
using DeliveryApp.Core.Domain.Models;
using FluentAssertions;
using Xunit;

namespace DeliveryApp.UnitTests.Domain.Models;

public class VolumeShould
{
    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void BeCorrectWhenParamsAreCorrectOnCreated(int liters)
    {
        // Act
        var volume = Volume.Create(liters);

        // Assert
        volume.IsSuccess.Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ReturnErrorWhenParamsAreNotCorrectOnCreated(int liters)
    {
        // Act
        var volume = Volume.Create(liters);

        // Assert
        volume.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void BeEqualWhenAllPropertiesAreEqual()
    {
        // Arrange
        var volume1 = Volume.Create(1).Value;
        var volume2 = Volume.Create(1).Value;

        // Act
        var result = volume1 == volume2;

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void BeNotEqualWhenOneOfPropertiesIsNotEqual()
    {
        // Arrange
        var volume1 = Volume.Create(1).Value;
        var volume2 = Volume.Create(2).Value;

        // Act
        var result = volume1 == volume2;

        // Assert
        result.Should().BeFalse();
    }
}
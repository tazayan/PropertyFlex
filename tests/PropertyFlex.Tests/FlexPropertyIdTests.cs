namespace PropertyFlex.Tests;

/// <summary>
/// Unit tests for <see cref="FlexPropertyId"/> struct.
/// </summary>
public class FlexPropertyIdTests
{
    [Fact]
    public void FlexPropertyId_ShouldInitializeWithDefaultValue()
    {
        // Arrange & Act
        var propertyId = new FlexPropertyId();

        // Assert
        propertyId.Value.Should().Be(0u);
    }

    [Fact]
    public void FlexPropertyId_ShouldInitializeWithSpecifiedValue()
    {
        // Arrange & Act
        var propertyId = new FlexPropertyId { Value = 42u };

        // Assert
        propertyId.Value.Should().Be(42u);
    }

    [Theory]
    [InlineData(0u)]
    [InlineData(1u)]
    [InlineData(100u)]
    [InlineData(uint.MaxValue)]
    public void FlexPropertyId_ShouldAcceptVariousValues(uint value)
    {
        // Arrange & Act
        var propertyId = new FlexPropertyId { Value = value };

        // Assert
        propertyId.Value.Should().Be(value);
    }

    [Fact]
    public void FlexPropertyId_WithSameId_ShouldBeEqual()
    {
        // Arrange
        var propertyId1 = new FlexPropertyId { Value = 10u };
        var propertyId2 = new FlexPropertyId { Value = 10u };

        // Assert
        propertyId1.Should().Be(propertyId2);
    }

    [Fact]
    public void FlexPropertyId_WithDifferentId_ShouldNotBeEqual()
    {
        // Arrange
        var propertyId1 = new FlexPropertyId { Value = 10u };
        var propertyId2 = new FlexPropertyId { Value = 20u };

        // Assert
        propertyId1.Should().NotBe(propertyId2);
    }
}

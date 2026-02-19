using Cmp.Domain.ValueObjects.Builders;
using Cmp.Domain.ValueObjects.ResultTypes;
using FluentAssertions;
using Xunit;

namespace Cmp.Tests;

public class MeasurementBuilderTests
{
    private readonly MeasurementBuilder _builder = new();

    [Fact]
    public void Build_WithValidData_ShouldReturnSuccess()
    {
        // Arrange
        _builder.Reset();
        _builder.WithDate("2024-01-20T10-00-00.0000Z");
        _builder.WithExecutionTime("1.5");
        _builder.WithValue("100.5");

        // Act
        var result = _builder.Build();

        // Assert
        result.Should().BeOfType<MeasurementBuilderResult.Success>();
        var success = (MeasurementBuilderResult.Success)result;
        success.Measurement.Value.Should().Be(100.5);
    }

    [Theory]
    [InlineData("1999-12-31T23-59-59.0000Z")]
    [InlineData("2100-01-01T10-00-00.0000Z")]
    public void WithDate_WhenDateIsOutOfRange_ShouldReturnFailure(string invalidDate)
    {
        // Act
        var result = _builder.WithDate(invalidDate);

        // Assert
        result.Should().BeOfType<MeasurementBuilderSettingResult.Failure>();
    }

    [Fact]
    public void WithExecutionTime_WhenNegative_ShouldReturnFailure()
    {
        // Act
        var result = _builder.WithExecutionTime("-0.1");

        // Assert
        result.Should().BeOfType<MeasurementBuilderSettingResult.Failure>();
    }

    [Fact]
    public void Reset_ShouldClearPreviousState()
    {
        // Arrange
        _builder.WithValue("100");
        _builder.Reset();

        // Act & Assert
        var result = _builder.Build();
        result.Should().BeOfType<MeasurementBuilderResult.Failure>();
    }
}
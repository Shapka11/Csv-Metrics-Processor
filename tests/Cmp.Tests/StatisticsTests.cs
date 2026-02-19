using Cmp.Domain.Entities;
using Cmp.Domain.Entities.ResultTypes;
using Cmp.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace Cmp.Tests;

public class StatisticsTests
{
    [Fact]
    public void Create_ShouldCalculateCorrectAverageAndDelta()
    {
        // Arrange
        var metrics = new List<Measurement>
        {
            new(DateTime.Parse("2024-01-01T10:00:00Z"), 1.0, 10.0),
            new(DateTime.Parse("2024-01-01T10:00:10Z"), 2.0, 20.0)
        };

        // Act
        var result = Statistics.Create(metrics);

        // Assert
        var success = result.Should().BeOfType<StatisticsCreateResult.Success>().Subject;
        var stats = success.Statistics;

        stats.TimeDelta.Should().Be(10.0);
        stats.AvgExecutionTime.Should().Be(1.5);
        stats.AvgValue.Should().Be(15.0);
    }

    [Fact]
    public void Create_WithOddCount_ShouldCalculateCorrectMedian()
    {
        // Arrange
        var metrics = new List<Measurement>
        {
            CreateMetric(10),
            CreateMetric(30),
            CreateMetric(20)
        };

        // Act
        var result = Statistics.Create(metrics);

        // Assert
        var stats = ((StatisticsCreateResult.Success)result).Statistics;
        stats.MedianValue.Should().Be(20.0);
    }

    [Fact]
    public void Create_WithEvenCount_ShouldCalculateCorrectMedian()
    {
        // Arrange
        var metrics = new List<Measurement>
        {
            CreateMetric(10),
            CreateMetric(20),
            CreateMetric(30),
            CreateMetric(40)
        };

        // Act
        var result = Statistics.Create(metrics);

        // Assert
        var stats = ((StatisticsCreateResult.Success)result).Statistics;
        stats.MedianValue.Should().Be(25.0);
    }

    private Measurement CreateMetric(double value) =>
        new(DateTime.UtcNow, 1.0, value);
}
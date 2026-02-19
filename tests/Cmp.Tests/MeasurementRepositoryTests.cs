using Application.Abstracts.Persistence.Queries;
using Cmp.Domain.ValueObjects;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Cmp.Tests;

public class MeasurementRepositoryTests
{
    private MetricsDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<MetricsDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new MetricsDbContext(options);
    }

    [Fact]
    public async Task AddAsync_ShouldPersistData()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new MeasurementRepository(context);
        var measurements = new List<Measurement> { new(DateTime.UtcNow, 1.2, 50.0) };

        // Act
        await repo.AddAsync(measurements, "test.csv");
        await context.SaveChangesAsync();

        // Assert
        context.Measurements.Should().HaveCount(1);
        context.Measurements.First().Value.Should().Be(50.0);
    }

    [Fact]
    public async Task QueryAsync_ShouldApplyLimitAndOrdering()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new MeasurementRepository(context);
        var date = DateTime.UtcNow;

        context.Measurements.AddRange(
            new() { FileName = "a.csv", Date = date, Value = 10 },
            new() { FileName = "a.csv", Date = date.AddMinutes(1), Value = 20 }
        );
        await context.SaveChangesAsync();

        var query = MeasurementQuery.Build(b => b
            .WithFileName("a.csv")
            .WithLatestLimit(1));

        // Act
        var result = await repo.QueryAsync(query);

        // Assert
        var measurements = result.ToList();
        measurements.Should().HaveCount(1);
        measurements.First().Value.Should().Be(20);
    }
}
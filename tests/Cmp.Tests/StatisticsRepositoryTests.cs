using Application.Abstracts.Persistence.Queries;
using FluentAssertions;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Cmp.Tests;

public class StatisticsRepositoryTests
{
    private MetricsDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<MetricsDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new MetricsDbContext(options);
    }

    [Fact]
    public async Task QueryAsync_ShouldFilterByMultipleRanges()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new StatisticsRepository(context);

        context.Statistics.AddRange(
            new() { FileName = "low.csv", AvgValue = 10, AvgExecutionTime = 1 },
            new() { FileName = "mid.csv", AvgValue = 50, AvgExecutionTime = 5 },
            new() { FileName = "high.csv", AvgValue = 100, AvgExecutionTime = 10 }
        );
        await context.SaveChangesAsync();

        var query = StatisticsQuery.Build(b => b
            .WithAvgValueRange((40, 60))
            .WithAvgExecutionTimeRange((4, 6)));

        // Act
        var result = await repo.QueryAsync(query);

        // Assert
        result.Should().ContainSingle();
    }

    [Fact]
    public async Task QueryAsync_WhenNoMatches_ShouldReturnEmpty()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new StatisticsRepository(context);

        context.Statistics.Add(new() { FileName = "test.csv", AvgValue = 100 });
        await context.SaveChangesAsync();

        var query = StatisticsQuery.Build(b => b.WithAvgValueRange((0, 10)));

        // Act
        var result = await repo.QueryAsync(query);

        // Assert
        result.Should().BeEmpty();
    }
}
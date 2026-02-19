namespace Application.Contracts.Models;

public sealed record StatisticsDto(
    double TimeDelta,
    DateTimeOffset MinDate,
    double AvgExecutionTime,
    double AvgValue,
    double MedianValue,
    double MaxValue,
    double MinValue
);
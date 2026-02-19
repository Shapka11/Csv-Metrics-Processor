using Application.Contracts.Models;

namespace Application.Contracts.Operations;

public static class GetStatistics
{
    public sealed record Request(
        string? FileNames,
        (DateTimeOffset from, DateTimeOffset to)? StartTimeRange,
        (double min, double max)? AvgValueRange,
        (double min, double max)? AvgExecutionTimeRange
    );

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(StatisticsListDto Statistics) : Response;

        public sealed record Failure(string ErrorMessage) : Response;
    }
}
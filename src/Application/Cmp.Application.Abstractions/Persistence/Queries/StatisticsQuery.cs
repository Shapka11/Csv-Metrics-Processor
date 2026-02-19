using SourceKit.Generators.Builder.Annotations;

namespace Application.Abstracts.Persistence.Queries;

[GenerateBuilder]
public sealed partial record StatisticsQuery(
    string[]? FileNames,
    (DateTimeOffset from, DateTimeOffset to)? StartTimeRange,
    (double min, double max)? AvgValueRange,
    (double min, double max)? AvgExecutionTimeRange);
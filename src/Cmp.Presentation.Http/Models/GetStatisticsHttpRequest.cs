using System;

namespace Cmp.Presentation.Http.Models;

public sealed class GetStatisticsHttpRequest
{
    public string? FileName { get; set; }

    public DateTimeOffset? From { get; set; }

    public DateTimeOffset? To { get; set; }

    public double? MinAvgValue { get; set; }

    public double? MaxAvgValue { get; set; }

    public double? MinAvgExecutionTime { get; set; }

    public double? MaxAvgExecutionTime { get; set; }
}
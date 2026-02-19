using Cmp.Domain.Entities.ResultTypes;
using Cmp.Domain.ValueObjects;

namespace Cmp.Domain.Entities;

public sealed record Statistics
{
    public Statistics(
        double timeDelta,
        DateTimeOffset minDate,
        double avgExecutionTime,
        double avgValue,
        double medianValue,
        double maxValue,
        double minValue)
    {
        TimeDelta = timeDelta;
        MinDate = minDate;
        AvgExecutionTime = avgExecutionTime;
        AvgValue = avgValue;
        MedianValue = medianValue;
        MaxValue = maxValue;
        MinValue = minValue;
    }

    public double TimeDelta { get; private set; }

    public DateTimeOffset MinDate { get; private set; }

    public double AvgExecutionTime { get; private set; }

    public double AvgValue { get; private set; }

    public double MedianValue { get; private set; }

    public double MaxValue { get; private set; }

    public double MinValue { get; private set; }

    public static StatisticsCreateResult Create(List<Measurement> measurements)
    {
        if (measurements.Count == 0)
        {
            return new StatisticsCreateResult.Failure("No metrics provided for statistics calculation.");
        }

        var minDate = measurements.Min(m => m.Date);
        var maxDate = measurements.Max(m => m.Date);
        var timeDelta = (maxDate - minDate).TotalSeconds;

        var avgExecutionTime = measurements.Average(m => m.ExecutionTime);

        var sortedValues = measurements
            .Select(m => m.Value)
            .OrderBy(v => v)
            .ToList();

        var count = sortedValues.Count;
        var minValue = sortedValues[0];
        var maxValue = sortedValues[count - 1];
        var avgValue = sortedValues.Average();

        double medianValue;
        if (count % 2 == 0)
        {
            var mid = count / 2;
            medianValue = (sortedValues[mid - 1] + sortedValues[mid]) / 2.0;
        }
        else
        {
            medianValue = sortedValues[count / 2];
        }

        var stats = new Statistics(
            timeDelta,
            minDate,
            avgExecutionTime,
            avgValue,
            medianValue,
            maxValue,
            minValue
        );

        return new StatisticsCreateResult.Success(stats);
    }
}
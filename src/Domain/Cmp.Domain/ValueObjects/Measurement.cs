namespace Cmp.Domain.ValueObjects;

public sealed record Measurement
{
    public Measurement(DateTimeOffset date, double executionTime, double value)
    {
        Date = date;
        ExecutionTime = executionTime;
        Value = value;
    }

    public DateTimeOffset Date { get; private set; }

    public double ExecutionTime { get; private set; }

    public double Value { get; private set; }
}
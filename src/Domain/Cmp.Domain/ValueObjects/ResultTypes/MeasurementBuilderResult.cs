namespace Cmp.Domain.ValueObjects.ResultTypes;

public abstract record MeasurementBuilderResult
{
    private MeasurementBuilderResult() { }

    public sealed record Success(Measurement Measurement) : MeasurementBuilderResult;

    public sealed record Failure(string Message) : MeasurementBuilderResult;
}
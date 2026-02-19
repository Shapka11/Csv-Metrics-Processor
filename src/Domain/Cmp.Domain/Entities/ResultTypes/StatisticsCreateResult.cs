namespace Cmp.Domain.Entities.ResultTypes;

public abstract record StatisticsCreateResult
{
    private StatisticsCreateResult() { }

    public sealed record Success(Statistics Statistics) : StatisticsCreateResult;

    public sealed record Failure(string Message) : StatisticsCreateResult;
}
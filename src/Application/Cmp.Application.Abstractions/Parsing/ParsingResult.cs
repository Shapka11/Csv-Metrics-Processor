using Cmp.Domain.ValueObjects;

namespace Application.Abstracts.Parsing;

public abstract record ParsingResult
{
    private ParsingResult() { }

    public sealed record Success(IEnumerable<Measurement> Measurements) : ParsingResult;

    public sealed record Failure(string Message) : ParsingResult;
}
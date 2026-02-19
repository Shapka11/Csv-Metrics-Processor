namespace Application.Abstracts.Parsing;

public interface IFileParser
{
    Task<ParsingResult> Parse(Stream stream, CancellationToken cancellationToken);
}
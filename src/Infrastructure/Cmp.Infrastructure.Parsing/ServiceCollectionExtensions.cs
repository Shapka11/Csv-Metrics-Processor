using Application.Abstracts.Parsing;
using Cmp.Parser.Parsers;
using Microsoft.Extensions.DependencyInjection;

namespace Cmp.Parser;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureParsing(this IServiceCollection collection)
    {
        collection.AddScoped<IFileParser, CsvParser>();

        return collection;
    }
}
using Microsoft.Extensions.DependencyInjection;

namespace Cmp.Presentation.Http;

public static class ServiceCollectionExtension
{
    public static IServiceCollection AddPresentationHttp(this IServiceCollection collection)
    {
        collection.AddControllers();

        return collection;
    }
}
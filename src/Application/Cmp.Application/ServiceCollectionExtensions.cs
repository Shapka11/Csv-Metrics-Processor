using Application.Contracts.Interfaces;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<IMetricsReadService, MetricsReadService>();
        collection.AddScoped<IFileProcessingService, FileProcessingService>();

        return collection;
    }
}
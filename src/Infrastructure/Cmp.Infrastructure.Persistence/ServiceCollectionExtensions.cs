using Application.Abstracts.Persistence;
using Application.Abstracts.Persistence.Repositories;
using Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection collection)
    {
        collection.AddScoped<IPersistenceContext, PersistenceContext>();

        collection.AddScoped<IMeasurementRepository, MeasurementRepository>();
        collection.AddScoped<IStatisticsRepository, StatisticsRepository>();

        return collection;
    }
}
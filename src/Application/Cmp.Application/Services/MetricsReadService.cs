using Application.Abstracts.Persistence;
using Application.Contracts.Interfaces;
using Application.Contracts.Operations;
using Application.Contracts.Options;
using Application.Mapping;
using Microsoft.Extensions.Options;
using MeasurementQuery = Application.Abstracts.Persistence.Queries.MeasurementQuery;
using StatisticsQuery = Application.Abstracts.Persistence.Queries.StatisticsQuery;

namespace Application.Services;

public sealed class MetricsReadService : IMetricsReadService
{
    private readonly IPersistenceContext _context;
    private readonly MeasurementOptions _options;

    public MetricsReadService(IPersistenceContext context, IOptions<MeasurementOptions> options)
    {
        _context = context;
        _options = options.Value;
    }

    public async Task<GetStatistics.Response> GetStatistics(
        GetStatistics.Request request, CancellationToken ct = default)
    {
        var query = StatisticsQuery.Build(builder => builder
            .WithFileName(request.FileNames)
            .WithAvgExecutionTimeRange(request.AvgExecutionTimeRange)
            .WithAvgValueRange(request.AvgValueRange)
            .WithStartTimeRange(request.StartTimeRange)
        );

        var statisticsEntities = await _context.Statistics
            .QueryAsync(query, ct);

        return new GetStatistics.Response.Success(statisticsEntities.MapToDto());
    }

    public async Task<GetFileMeasurements.Response> GetLastMeasurements(
        GetFileMeasurements.Request request, CancellationToken ct = default)
    {
        var query = MeasurementQuery.Build(builder => builder
            .WithFileName(request.FileName)
            .WithLatestLimit(_options.LatestMetricsLimit)
        );

        var measurements = await _context.Measurements
            .QueryAsync(query, ct);

        return new GetFileMeasurements.Response.Success(measurements.MapToDto());
    }
}
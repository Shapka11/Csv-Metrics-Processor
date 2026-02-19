using Application.Abstracts.Persistence.Repositories;
using Cmp.Domain.Entities;
using Infrastructure.Persistence.FilterExtensions;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using StatisticsQuery = Application.Abstracts.Persistence.Queries.StatisticsQuery;

namespace Infrastructure.Persistence.Repositories;

public sealed class StatisticsRepository : IStatisticsRepository
{
    private readonly MetricsDbContext _dbContext;

    public StatisticsRepository(MetricsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Statistics stats, string filename, CancellationToken ct = default)
    {
        return _dbContext.Statistics.AddAsync(stats.MapToEntity(filename), ct).AsTask();
    }

    public Task DeleteByFileNameAsync(string fileName, CancellationToken ct = default)
    {
        return _dbContext.Statistics
            .FilterByFileName([fileName])
            .ExecuteDeleteAsync(ct);
    }

    public async Task<IEnumerable<Statistics>> QueryAsync(StatisticsQuery query, CancellationToken ct = default)
    {
        var entities = await _dbContext.Statistics
            .AsNoTracking()
            .FilterByFileName(query.FileNames)
            .FilterByStartTime(query.StartTimeRange)
            .FilterByAverageValue(query.AvgValueRange)
            .FilterByExecutionTime(query.AvgExecutionTimeRange)
            .ToListAsync(ct);

        return entities.Select(e => e.MapToDomain());
    }
}
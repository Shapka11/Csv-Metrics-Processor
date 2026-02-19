using Application.Abstracts.Persistence.Repositories;
using Cmp.Domain.ValueObjects;
using Infrastructure.Persistence.FilterExtensions;
using Infrastructure.Persistence.Mapping;
using Microsoft.EntityFrameworkCore;
using MeasurementQuery = Application.Abstracts.Persistence.Queries.MeasurementQuery;

namespace Infrastructure.Persistence.Repositories;

public sealed class MeasurementRepository : IMeasurementRepository
{
    private readonly MetricsDbContext _dbContext;

    public MeasurementRepository(MetricsDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(IEnumerable<Measurement> measurements, string filename, CancellationToken ct = default)
    {
        var entities = measurements.Select(m => m.MapToEntity(filename)).ToList();

        return _dbContext.Measurements.AddRangeAsync(entities, ct);
    }

    public Task DeleteByFileNameAsync(string fileName, CancellationToken ct = default)
    {
        return _dbContext.Measurements
            .FilterByFilename([fileName])
            .ExecuteDeleteAsync(ct);
    }

    public async Task<IEnumerable<Measurement>> QueryAsync(MeasurementQuery query, CancellationToken ct = default)
    {
        var entities = await _dbContext.Measurements
            .AsNoTracking()
            .FilterByFilename(query.FileNames)
            .OrderByDescending(m => m.Date)
            .Take(query.LatestLimit)
            .ToListAsync(ct);

        return entities.Select(m => m.MapToDomain());
    }
}
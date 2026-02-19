using Cmp.Domain.ValueObjects;
using MeasurementQuery = Application.Abstracts.Persistence.Queries.MeasurementQuery;

namespace Application.Abstracts.Persistence.Repositories;

public interface IMeasurementRepository
{
    Task AddAsync(IEnumerable<Measurement> measurements, string filename, CancellationToken ct = default);

    Task DeleteByFileNameAsync(string fileName, CancellationToken ct = default);

    Task<IEnumerable<Measurement>> QueryAsync(MeasurementQuery query, CancellationToken ct = default);
}
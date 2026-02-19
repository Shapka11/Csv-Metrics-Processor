using Application.Abstracts.Persistence.Queries;
using Cmp.Domain.Entities;

namespace Application.Abstracts.Persistence.Repositories;

public interface IStatisticsRepository
{
    Task AddAsync(Statistics stats, string filename, CancellationToken ct = default);

    Task DeleteByFileNameAsync(string fileName, CancellationToken ct = default);

    Task<IEnumerable<Statistics>> QueryAsync(StatisticsQuery query, CancellationToken ct = default);
}
using Application.Abstracts.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Application.Abstracts.Persistence;

public interface IPersistenceContext
{
    IMeasurementRepository Measurements { get; }

    IStatisticsRepository Statistics { get; }

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken ct = default);

    Task SaveChangesAsync(CancellationToken ct = default);
}
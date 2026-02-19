using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.FilterExtensions;

public static class MeasurementFilterExtensions
{
    public static IQueryable<MeasurementEntity> FilterByFilename(
        this IQueryable<MeasurementEntity> query,
        string[]? filenames)
    {
        return filenames is not null && filenames.Length > 0
            ? query.Where(f => filenames.Contains(f.FileName))
            : query;
    }
}
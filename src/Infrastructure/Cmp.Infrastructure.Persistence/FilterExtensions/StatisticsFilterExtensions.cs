using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.FilterExtensions;

public static class StatisticsFilterExtensions
{
    public static IQueryable<StatisticsEntity> FilterByFileName(
        this IQueryable<StatisticsEntity> query,
        string[]? fileName)
    {
        return fileName is not null && fileName.Length > 0
            ? query.Where(s => fileName.Contains(s.FileName))
            : query;
    }

    public static IQueryable<StatisticsEntity> FilterByStartTime(
        this IQueryable<StatisticsEntity> query,
        (DateTimeOffset from, DateTimeOffset to)? range)
    {
        if (range is null) return query;

        var from = range.Value.from;
        var to = range.Value.to;

        return query.Where(r => r.MinDate >= from && r.MinDate <= to);
    }

    public static IQueryable<StatisticsEntity> FilterByAverageValue(
        this IQueryable<StatisticsEntity> query,
        (double min, double max)? range)
    {
        if (range is null) return query;

        var min = range.Value.min;
        var max = range.Value.max;

        return query.Where(r => r.AvgValue >= min && r.AvgValue <= max);
    }

    public static IQueryable<StatisticsEntity> FilterByExecutionTime(
        this IQueryable<StatisticsEntity> query,
        (double min, double max)? range)
    {
        if (range is null) return query;

        var min = range.Value.min;
        var max = range.Value.max;

        return query.Where(r => r.AvgExecutionTime >= min && r.AvgExecutionTime <= max);
    }
}
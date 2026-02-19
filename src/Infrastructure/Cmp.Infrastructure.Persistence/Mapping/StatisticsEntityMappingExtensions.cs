using Cmp.Domain.Entities;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public static class StatisticsEntityMappingExtensions
{
    public static Statistics MapToDomain(this StatisticsEntity entity)
    {
        return new Statistics(
            entity.TimeDelta,
            entity.MinDate,
            entity.AvgExecutionTime,
            entity.AvgValue,
            entity.MedianValue,
            entity.MaxValue,
            entity.MinValue);
    }

    public static StatisticsEntity MapToEntity(this Statistics statistic, string fileName)
    {
        return new StatisticsEntity
        {
            Id = Guid.NewGuid(),
            FileName = fileName,
            TimeDelta = statistic.TimeDelta,
            MinDate = statistic.MinDate,
            AvgExecutionTime = statistic.AvgExecutionTime,
            AvgValue = statistic.AvgValue,
            MedianValue = statistic.MedianValue,
            MaxValue = statistic.MaxValue,
            MinValue = statistic.MinValue
        };
    }
}
using Cmp.Domain.ValueObjects;
using Infrastructure.Persistence.Entities;

namespace Infrastructure.Persistence.Mapping;

public static class MeasurementEntityMappingExtension
{
    public static MeasurementEntity MapToEntity(this Measurement measurement, string filename)
        => new MeasurementEntity
        {
            Id = Guid.NewGuid(),
            FileName = filename,
            Date = measurement.Date,
            Value = measurement.Value,
            ExecutionTime = measurement.ExecutionTime
        };

    public static Measurement MapToDomain(this MeasurementEntity entity)
        => new Measurement(entity.Date, entity.ExecutionTime, entity.Value);
}
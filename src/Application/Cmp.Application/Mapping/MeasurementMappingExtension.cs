using Application.Contracts.Models;
using Cmp.Domain.ValueObjects;

namespace Application.Mapping;

public static class MeasurementMappingExtension
{
    public static MeasurementDto MapToDto(this Measurement measurement)
        => new MeasurementDto(measurement.Date, measurement.ExecutionTime, measurement.Value);

    public static MeasurementListDto MapToDto(this IEnumerable<Measurement> measurements)
        => new MeasurementListDto(measurements.Select(m => m.MapToDto()));
}
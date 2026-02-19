namespace Application.Contracts.Models;

public sealed record MeasurementListDto(IEnumerable<MeasurementDto> Measurements);
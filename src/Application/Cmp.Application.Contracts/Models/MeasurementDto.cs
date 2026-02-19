namespace Application.Contracts.Models;

public sealed record MeasurementDto(DateTimeOffset Date, double ExecutionTime, double Value);
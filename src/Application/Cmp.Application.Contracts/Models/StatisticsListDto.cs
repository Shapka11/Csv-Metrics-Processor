namespace Application.Contracts.Models;

public sealed record StatisticsListDto(IEnumerable<StatisticsDto> Statistics);
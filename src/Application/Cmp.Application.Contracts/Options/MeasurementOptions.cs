using System.ComponentModel.DataAnnotations;

namespace Application.Contracts.Options;

public sealed class MeasurementOptions
{
    [Range(1, 1000)]
    public int LatestMetricsLimit { get; set; }

    [Range(1, 100000)]
    public int MaxRowsPerImport { get; set; }

    [Range(0, 1000)]
    public int MinRowsPerImport { get; set; }
}
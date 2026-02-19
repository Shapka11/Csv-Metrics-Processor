using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Persistence.Entities;

[Table("Results")]
public sealed class StatisticsEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public string FileName { get; set; }

    public double TimeDelta { get; set; }

    public DateTimeOffset MinDate { get; set; }

    public double AvgExecutionTime { get; set; }

    public double AvgValue { get; set; }

    public double MedianValue { get; set; }

    public double MaxValue { get; set; }

    public double MinValue { get; set; }
}
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Interfaces;
using Application.Contracts.Models;
using Application.Contracts.Operations;
using Cmp.Presentation.Http.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cmp.Presentation.Http.Controllers;

[ApiController]
[Route("api/metrics")]
public sealed class MetricsController : ControllerBase
{
    private readonly IMetricsReadService _metricsReadService;

    public MetricsController(IMetricsReadService metricsReadService)
    {
        _metricsReadService = metricsReadService;
    }

    [HttpGet("statistics")]
    public async Task<ActionResult<StatisticsListDto>> GetStatistics(
        [FromQuery] GetStatisticsHttpRequest httpRequest,
        CancellationToken ct)
    {
        static (double, double)? ToRange(double? min, double? max) =>
            min.HasValue && max.HasValue ? (min.Value, max.Value) : null;

        static (DateTimeOffset, DateTimeOffset)? ToDateRange(DateTimeOffset? from, DateTimeOffset? to) =>
            from.HasValue && to.HasValue ? (from.Value, to.Value) : null;

        var request = new GetStatistics.Request(
            FileNames: httpRequest.FileName,
            StartTimeRange: ToDateRange(httpRequest.From, httpRequest.To),
            AvgValueRange: ToRange(httpRequest.MinAvgValue, httpRequest.MaxAvgValue),
            AvgExecutionTimeRange: ToRange(httpRequest.MinAvgExecutionTime, httpRequest.MaxAvgExecutionTime)
        );

        var response = await _metricsReadService.GetStatistics(request, ct);

        return response switch
        {
            GetStatistics.Response.Success success => Ok(success.Statistics),
            GetStatistics.Response.Failure failure => BadRequest(failure.ErrorMessage),
            _ => throw new UnreachableException()
        };
    }

    [HttpGet("measurements")]
    public async Task<ActionResult<MeasurementListDto>> GetMeasurements(
        [FromQuery] GetMeasurementsHttpRequest httpRequest, CancellationToken ct)
    {
        var request = new GetFileMeasurements.Request(httpRequest.FileName);

        GetFileMeasurements.Response response = await _metricsReadService.GetLastMeasurements(request, ct);

        return response switch
        {
            GetFileMeasurements.Response.Success success => Ok(success.Measurements),
            GetFileMeasurements.Response.Failure failure => BadRequest(failure.ErrorMessage),
            _ => throw new UnreachableException(),
        };
    }
}
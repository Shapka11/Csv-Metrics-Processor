using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Interfaces;
using Application.Contracts.Operations;
using Cmp.Presentation.Http.Models;
using Microsoft.AspNetCore.Mvc;

namespace Cmp.Presentation.Http.Controllers;

[ApiController]
[Route("api/files")]
public sealed class FilesController : ControllerBase
{
    private readonly IFileProcessingService _fileProcessingService;

    public FilesController(IFileProcessingService fileProcessingService)
    {
        _fileProcessingService = fileProcessingService;
    }

    [HttpPost("upload")]
    public async Task<ActionResult<string>> Upload(
        [FromForm] UploadMetricsHttpRequest httpRequest,
        CancellationToken ct)
    {
        var stream = httpRequest.File.OpenReadStream();
        var request = new UploadMetrics.Request(stream, httpRequest.File.FileName);

        UploadMetrics.Response response = await _fileProcessingService.UploadMetrics(request, ct);

        return response switch
        {
            UploadMetrics.Response.Success success => Ok(success.Message),
            UploadMetrics.Response.Failure failure => BadRequest(failure.ErrorMessage),
            _ => throw new UnreachableException(),
        };
    }
}
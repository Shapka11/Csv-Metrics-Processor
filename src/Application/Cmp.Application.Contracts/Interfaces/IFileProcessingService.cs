using Application.Contracts.Operations;

namespace Application.Contracts.Interfaces;

public interface IFileProcessingService
{
    Task<UploadMetrics.Response> UploadMetrics(UploadMetrics.Request request, CancellationToken ct = default);
}
using Application.Abstracts.Parsing;
using Application.Abstracts.Persistence;
using Application.Contracts.Interfaces;
using Application.Contracts.Operations;
using Cmp.Domain.Entities;
using Cmp.Domain.Entities.ResultTypes;

namespace Application.Services;

public sealed class FileProcessingService : IFileProcessingService
{
    private readonly IFileParser _fileParser;
    private readonly IPersistenceContext _context;

    public FileProcessingService(
        IFileParser fileParser,
        IPersistenceContext context)
    {
        _fileParser = fileParser;
        _context = context;
    }

    public async Task<UploadMetrics.Response> UploadMetrics(
        UploadMetrics.Request request,
        CancellationToken ct = default)
    {
        var parseResult = await _fileParser.Parse(request.Content, ct);

        if (parseResult is not ParsingResult.Success parseSuccess)
        {
            var error = (parseResult as ParsingResult.Failure)?.Message ?? "Unknown parsing error";
            return new UploadMetrics.Response.Failure(error);
        }

        var measurements = parseSuccess.Measurements.ToList();
        var fileName = request.FileName;
        var statsCreateResult = Statistics.Create(measurements);

        if (statsCreateResult is not StatisticsCreateResult.Success statsSuccess)
        {
            var error = (statsCreateResult as StatisticsCreateResult.Failure)?.Message ??
                        "Statistics calculation failed";
            return new UploadMetrics.Response.Failure(error);
        }

        var stats = statsSuccess.Statistics;

        await using var transaction = await _context.BeginTransactionAsync(ct);

        try
        {
            await _context.Statistics.DeleteByFileNameAsync(fileName, ct);
            await _context.Measurements.DeleteByFileNameAsync(fileName, ct);

            await _context.Statistics.AddAsync(stats, fileName, ct);
            await _context.Measurements.AddAsync(measurements, fileName, ct);

            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return new UploadMetrics.Response.Success("The file has been successfully processed and saved.");
        }
        catch (Exception ex)
        {
            return new UploadMetrics.Response.Failure($"Database error: {ex.Message}");
        }
    }
}
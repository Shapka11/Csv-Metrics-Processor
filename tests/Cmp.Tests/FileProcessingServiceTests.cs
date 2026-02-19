using Application.Abstracts.Parsing;
using Application.Abstracts.Persistence;
using Application.Contracts.Operations;
using Application.Services;
using Cmp.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.EntityFrameworkCore.Storage;
using NSubstitute;
using Xunit;

namespace Cmp.Tests;

public class FileProcessingServiceTests
{
    private readonly IFileParser _parser = Substitute.For<IFileParser>();
    private readonly IPersistenceContext _context = Substitute.For<IPersistenceContext>();
    private readonly IDbContextTransaction _transaction = Substitute.For<IDbContextTransaction>();

    public FileProcessingServiceTests()
    {
        _context.BeginTransactionAsync(Arg.Any<CancellationToken>())
                .Returns(_transaction);
    }

    [Fact]
    public async Task UploadMetrics_IfParserFails_ShouldNotSaveToDb()
    {
        // Arrange
        _parser.Parse(Arg.Any<Stream>(), Arg.Any<CancellationToken>())
               .Returns(new ParsingResult.Failure("Parse error"));

        var service = new FileProcessingService(_parser, _context);
        var request = new UploadMetrics.Request(new MemoryStream(), "test.csv");

        // Act
        var result = await service.UploadMetrics(request);

        // Assert
        result.Should().BeOfType<UploadMetrics.Response.Failure>();
        await _context.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UploadMetrics_IfSuccess_ShouldExecuteFullPipeline()
    {
        // Arrange
        var metrics = new List<Measurement> { new(DateTime.UtcNow, 0.5, 10.0) };
        _parser.Parse(Arg.Any<Stream>(), Arg.Any<CancellationToken>())
               .Returns(new ParsingResult.Success(metrics));

        var service = new FileProcessingService(_parser, _context);
        var request = new UploadMetrics.Request(new MemoryStream(), "test.csv");

        // Act
        var result = await service.UploadMetrics(request);

        // Assert
        result.Should().BeOfType<UploadMetrics.Response.Success>();
        await _context.Received().BeginTransactionAsync(Arg.Any<CancellationToken>());

        await _context.Statistics.Received().DeleteByFileNameAsync("test.csv", Arg.Any<CancellationToken>());
        await _context.Measurements.Received().DeleteByFileNameAsync("test.csv", Arg.Any<CancellationToken>());

        await _context.Received().SaveChangesAsync(Arg.Any<CancellationToken>());
        await _transaction.Received().CommitAsync(Arg.Any<CancellationToken>());
    }
}
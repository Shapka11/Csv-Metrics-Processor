using System.Text;
using Application.Abstracts.Parsing;
using Application.Contracts.Options;
using Cmp.Parser.Parsers;
using FluentAssertions;
using Microsoft.Extensions.Options;
using NSubstitute;
using Xunit;

namespace Cmp.Tests;

public class CsvParserTests
{
    private readonly IOptions<MeasurementOptions> _options;

    public CsvParserTests()
    {
        _options = Substitute.For<IOptions<MeasurementOptions>>();
        _options.Value.Returns(new MeasurementOptions
        {
            MaxRowsPerImport = 3,
            MinRowsPerImport = 1
        });
    }

    [Fact]
    public async Task Parse_ValidCsv_ShouldReturnSuccess()
    {
        // Arrange
        var parser = new CsvParser(_options);
        var csv = "Date;ExecutionTime;Value\n" +
                  "2024-01-20T10-00-00.0000Z;1.0;100.0";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        // Act
        var result = await parser.Parse(stream, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ParsingResult.Success>();
        var success = (ParsingResult.Success)result;
        success.Measurements.Should().HaveCount(1);
    }

    [Fact]
    public async Task Parse_WhenRowsExceedLimit_ShouldReturnFailure()
    {
        // Arrange
        var parser = new CsvParser(_options);
        var csv = "Date;ExecutionTime;Value\n" +
                  "2024-01-20T10-00-00.0000Z;1;1\n" +
                  "2024-01-20T10-00-00.0000Z;1;1\n" +
                  "2024-01-20T10-00-00.0000Z;1;1\n" +
                  "2024-01-20T10-00-00.0000Z;1;1";
        var stream = new MemoryStream(Encoding.UTF8.GetBytes(csv));

        // Act
        var result = await parser.Parse(stream, CancellationToken.None);

        // Assert
        result.Should().BeOfType<ParsingResult.Failure>()
            .Which.Message.Should().Contain("Too many rows");
    }
}
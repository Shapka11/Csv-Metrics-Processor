using System.Globalization;
using Application.Abstracts.Parsing;
using Application.Contracts.Options;
using Cmp.Domain.ValueObjects;
using Cmp.Domain.ValueObjects.Builders;
using Cmp.Domain.ValueObjects.ResultTypes;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Options;

namespace Cmp.Parser.Parsers;

public sealed class CsvParser : IFileParser
{
    private readonly MeasurementOptions _options;

    public CsvParser(IOptions<MeasurementOptions> options)
    {
        _options = options.Value;
    }

    private readonly CsvConfiguration _config = new(CultureInfo.InvariantCulture)
    {
        Delimiter = ";",
        HasHeaderRecord = true,
        TrimOptions = TrimOptions.Trim
    };

    private abstract record RowResult
    {
        private RowResult() { }

        public sealed record Success(Measurement Measurement) : RowResult;

        public sealed record Failure(string Message) : RowResult;
    }

    public async Task<ParsingResult> Parse(Stream stream, CancellationToken ct)
    {
        using var reader = new StreamReader(stream);
        using var csv = new CsvReader(reader, _config);

        if (await csv.ReadAsync() is false || csv.ReadHeader() is false)
        {
            return new ParsingResult.Failure("File is empty or header is missing");
        }

        var metrics = new List<Measurement>();
        var builder = new MeasurementBuilder();
        int rowCount = 0;

        while (await csv.ReadAsync())
        {
            if (ct.IsCancellationRequested)
            {
                ct.ThrowIfCancellationRequested();
            }

            rowCount++;

            if (rowCount > _options.MaxRowsPerImport)
            {
                return new ParsingResult.Failure($"Too many rows. Maximum allowed is {_options.MaxRowsPerImport}");
            }

            var rowResult = ParseRow(csv, builder, rowCount);

            if (rowResult is RowResult.Failure failure)
            {
                return new ParsingResult.Failure(failure.Message);
            }

            if (rowResult is RowResult.Success success)
            {
                metrics.Add(success.Measurement);
            }
        }

        if (rowCount < _options.MinRowsPerImport)
        {
            return new ParsingResult.Failure($"Not enough rows. Minimum required is {_options.MinRowsPerImport}");
        }

        return new ParsingResult.Success(metrics);
    }

    private RowResult ParseRow(CsvReader csv, MeasurementBuilder builder, int rowIndex)
    {
        var dateStr = csv.GetField("Date");
        var timeStr = csv.GetField("ExecutionTime");
        var valueStr = csv.GetField("Value");

        if (string.IsNullOrWhiteSpace(dateStr)
            || string.IsNullOrWhiteSpace(timeStr)
            || string.IsNullOrWhiteSpace(valueStr))
        {
            return new RowResult.Failure("Not enough data");
        }

        builder.Reset();

        if (builder.WithDate(dateStr) is MeasurementBuilderSettingResult.Failure dateErr)
            return new RowResult.Failure($"Row {rowIndex} [Date]: {dateErr.Message}");

        if (builder.WithExecutionTime(timeStr) is MeasurementBuilderSettingResult.Failure timeErr)
            return new RowResult.Failure($"Row {rowIndex} [Time]: {timeErr.Message}");

        if (builder.WithValue(valueStr) is MeasurementBuilderSettingResult.Failure valErr)
            return new RowResult.Failure($"Row {rowIndex} [Value]: {valErr.Message}");

        var buildResult = builder.Build();

        return buildResult switch
        {
            MeasurementBuilderResult.Success s => new RowResult.Success(s.Measurement),
            MeasurementBuilderResult.Failure f => new RowResult.Failure($"Row {rowIndex}: {f.Message}"),
            _ => new RowResult.Failure($"Row {rowIndex}: Unknown error")
        };
    }

}
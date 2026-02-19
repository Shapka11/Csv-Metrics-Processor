using System.Globalization;
using Cmp.Domain.ValueObjects.ResultTypes;

namespace Cmp.Domain.ValueObjects.Builders;

public sealed class MeasurementBuilder
{
    private DateTimeOffset? _date;
    private double? _executionTime;
    private double? _value;
    private const string DateFormat = "yyyy-MM-ddTHH-mm-ss.ffff'Z'";
    private static readonly DateTimeOffset MinAllowedDate =
        new DateTimeOffset(
            year: 2000,
            month: 1,
            day: 1,
            hour: 0,
            minute: 0,
            second: 0,
            offset: TimeSpan.Zero);

    public MeasurementBuilderSettingResult WithDate(string date)
    {
        if (DateTimeOffset.TryParseExact(
                date,
                DateFormat,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal,
                out var result) is false)
        {
            return new MeasurementBuilderSettingResult.Failure("Wrong date format");
        }

        if (result < MinAllowedDate)
        {
            return new MeasurementBuilderSettingResult.Failure("Date cannot be less than 01.01.2000");
        }

        if (result > DateTimeOffset.UtcNow)
        {
            return new MeasurementBuilderSettingResult.Failure("Date cannot be in the future");
        }

        _date = result;

        return new MeasurementBuilderSettingResult.Success(this);
    }

    public MeasurementBuilderSettingResult WithExecutionTime(string executionTime)
    {
        if (!double.TryParse(executionTime, CultureInfo.InvariantCulture, out var result))
        {
            return new MeasurementBuilderSettingResult.Failure("ExecutionTime must be a number");
        }

        if (result < 0)
        {
            return new MeasurementBuilderSettingResult.Failure("ExecutionTime cannot be negative");
        }

        _executionTime = result;

        return new MeasurementBuilderSettingResult.Success(this);
    }

    public MeasurementBuilderSettingResult WithValue(string value)
    {
        if (!double.TryParse(value, CultureInfo.InvariantCulture, out var result))
        {
            return new MeasurementBuilderSettingResult.Failure("Value must be a number");
        }

        if (result < 0)
        {
            return new MeasurementBuilderSettingResult.Failure("Value cannot be negative");
        }

        _value = result;

        return new MeasurementBuilderSettingResult.Success(this);
    }

    public MeasurementBuilder Reset()
    {
        _date = null;
        _executionTime = null;
        _value = null;

        return this;
    }

    public MeasurementBuilderResult Build()
    {
        if (_date is null)
        {
            return new MeasurementBuilderResult.Failure("You must provide a date");
        }

        if (_executionTime is null)
        {
            return new MeasurementBuilderResult.Failure("You must provide a execution time");
        }

        if (_value is null)
        {
            return new MeasurementBuilderResult.Failure("You must provide a value");
        }

        var metric = new Measurement(_date.Value, _executionTime.Value, _value.Value);

        return new MeasurementBuilderResult.Success(metric);
    }
}
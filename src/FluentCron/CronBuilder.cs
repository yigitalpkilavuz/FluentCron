using System.Text;

namespace FluentCron;

/// <summary>
/// Fluent builder for constructing cron expressions.
/// </summary>
public class CronBuilder : ICronBuilder
{
    private readonly CronFormat _format;
    private string? _second;
    private string? _minute;
    private string? _hour;
    private string? _dayOfMonth;
    private string? _month;
    private string? _dayOfWeek;
    private string? _year;

    /// <summary>
    /// Initializes a new instance of the CronBuilder class with the specified format.
    /// </summary>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    public CronBuilder(CronFormat format = CronFormat.Unix)
    {
        _format = format;

        // Set defaults based on format
        if (_format == CronFormat.Quartz)
        {
            _second = "*";
        }
        _minute = "*";
        _hour = "*";
        _dayOfMonth = "*";
        _month = "*";
        _dayOfWeek = "?";

        if (_format == CronFormat.Quartz)
        {
            _year = "*";
        }
    }

    /// <inheritdoc/>
    public CronFormat Format => _format;

    /// <inheritdoc/>
    public ICronBuilder AtSecond(params int[] seconds)
    {
        ValidateFormat(CronFormat.Quartz, nameof(AtSecond));
        ValidateRange(seconds, 0, 59, "seconds");
        _second = FormatValues(seconds);
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder AtMinute(params int[] minutes)
    {
        ValidateRange(minutes, 0, 59, "minutes");
        _minute = FormatValues(minutes);
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder AtHour(params int[] hours)
    {
        ValidateRange(hours, 0, 23, "hours");
        _hour = FormatValues(hours);
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder OnDayOfMonth(params int[] days)
    {
        ValidateRange(days, 1, 31, "days");
        _dayOfMonth = FormatValues(days);
        _dayOfWeek = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder InMonth(params int[] months)
    {
        ValidateRange(months, 1, 12, "months");
        _month = FormatValues(months);
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder OnDayOfWeek(params DayOfWeek[] daysOfWeek)
    {
        if (daysOfWeek == null || daysOfWeek.Length == 0)
        {
            throw new ArgumentException("At least one day of week must be specified.", nameof(daysOfWeek));
        }

        var values = daysOfWeek.Select(d => ConvertDayOfWeek(d)).ToArray();
        _dayOfWeek = FormatValues(values);
        _dayOfMonth = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder InYear(params int[] years)
    {
        ValidateFormat(CronFormat.Quartz, nameof(InYear));
        ValidateRange(years, 1970, 2099, "years");
        _year = FormatValues(years);
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EverySecond()
    {
        ValidateFormat(CronFormat.Quartz, nameof(EverySecond));
        _second = "*";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryMinute()
    {
        _minute = "*";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryHour()
    {
        _hour = "*";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryDay()
    {
        _dayOfMonth = "*";
        _dayOfWeek = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryMonth()
    {
        _month = "*";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryDayOfWeek()
    {
        _dayOfWeek = "*";
        _dayOfMonth = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryNSeconds(int interval)
    {
        ValidateFormat(CronFormat.Quartz, nameof(EveryNSeconds));
        ValidateInterval(interval, 1, 59, "seconds");
        _second = $"*/{interval}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryNMinutes(int interval)
    {
        ValidateInterval(interval, 1, 59, "minutes");
        _minute = $"*/{interval}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryNHours(int interval)
    {
        ValidateInterval(interval, 1, 23, "hours");
        _hour = $"*/{interval}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder EveryNDays(int interval)
    {
        ValidateInterval(interval, 1, 31, "days");
        _dayOfMonth = $"*/{interval}";
        _dayOfWeek = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder SecondRange(int start, int end)
    {
        ValidateFormat(CronFormat.Quartz, nameof(SecondRange));
        ValidateRange(start, end, 0, 59, "second");
        _second = $"{start}-{end}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder MinuteRange(int start, int end)
    {
        ValidateRange(start, end, 0, 59, "minute");
        _minute = $"{start}-{end}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder HourRange(int start, int end)
    {
        ValidateRange(start, end, 0, 23, "hour");
        _hour = $"{start}-{end}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder DayRange(int start, int end)
    {
        ValidateRange(start, end, 1, 31, "day");
        _dayOfMonth = $"{start}-{end}";
        _dayOfWeek = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder MonthRange(int start, int end)
    {
        ValidateRange(start, end, 1, 12, "month");
        _month = $"{start}-{end}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder YearRange(int start, int end)
    {
        ValidateFormat(CronFormat.Quartz, nameof(YearRange));
        ValidateRange(start, end, 1970, 2099, "year");
        _year = $"{start}-{end}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder DayOfWeekRange(DayOfWeek start, DayOfWeek end)
    {
        var startValue = ConvertDayOfWeek(start);
        var endValue = ConvertDayOfWeek(end);

        if (startValue >= endValue)
        {
            throw new ArgumentException("Start day must come before end day.", nameof(start));
        }

        _dayOfWeek = $"{startValue}-{endValue}";
        _dayOfMonth = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder OnLastDayOfMonth()
    {
        ValidateFormat(CronFormat.Quartz, nameof(OnLastDayOfMonth));
        _dayOfMonth = "L";
        _dayOfWeek = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder OnNearestWeekday(int day)
    {
        ValidateFormat(CronFormat.Quartz, nameof(OnNearestWeekday));
        ValidateRange(new[] { day }, 1, 31, "day");
        _dayOfMonth = $"{day}W";
        _dayOfWeek = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder OnLastWeekdayOfMonth(DayOfWeek dayOfWeek)
    {
        ValidateFormat(CronFormat.Quartz, nameof(OnLastWeekdayOfMonth));
        var dayValue = ConvertDayOfWeek(dayOfWeek);
        _dayOfWeek = $"{dayValue}L";
        _dayOfMonth = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder OnNthWeekdayOfMonth(DayOfWeek dayOfWeek, int occurrence)
    {
        ValidateFormat(CronFormat.Quartz, nameof(OnNthWeekdayOfMonth));
        if (occurrence < 1 || occurrence > 5)
        {
            throw new ArgumentOutOfRangeException(nameof(occurrence), occurrence, "Occurrence must be between 1 and 5.");
        }
        var dayValue = ConvertDayOfWeek(dayOfWeek);
        _dayOfWeek = $"{dayValue}#{occurrence}";
        _dayOfMonth = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder OnLastWeekday()
    {
        ValidateFormat(CronFormat.Quartz, nameof(OnLastWeekday));
        _dayOfMonth = "LW";
        _dayOfWeek = "?";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder SecondRangeWithStep(int start, int end, int step)
    {
        ValidateFormat(CronFormat.Quartz, nameof(SecondRangeWithStep));
        ValidateRange(start, end, 0, 59, "second");
        ValidateInterval(step, 1, 59, "second step");
        _second = $"{start}-{end}/{step}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder MinuteRangeWithStep(int start, int end, int step)
    {
        ValidateRange(start, end, 0, 59, "minute");
        ValidateInterval(step, 1, 59, "minute step");
        _minute = $"{start}-{end}/{step}";
        return this;
    }

    /// <inheritdoc/>
    public ICronBuilder HourRangeWithStep(int start, int end, int step)
    {
        ValidateRange(start, end, 0, 23, "hour");
        ValidateInterval(step, 1, 23, "hour step");
        _hour = $"{start}-{end}/{step}";
        return this;
    }

    /// <inheritdoc/>
    public string Build()
    {
        var sb = new StringBuilder();

        if (_format == CronFormat.Quartz)
        {
            sb.Append(_second);
            sb.Append(' ');
        }

        sb.Append(_minute);
        sb.Append(' ');
        sb.Append(_hour);
        sb.Append(' ');
        // Convert '?' to '*' for Unix format (Unix doesn't support '?')
        sb.Append(_format == CronFormat.Unix && _dayOfMonth == "?" ? "*" : _dayOfMonth);
        sb.Append(' ');
        sb.Append(_month);
        sb.Append(' ');

        // Convert day of week for Unix format
        if (_format == CronFormat.Unix)
        {
            sb.Append(ConvertDayOfWeekForUnix(_dayOfWeek!));
        }
        else
        {
            sb.Append(_dayOfWeek);

            if (!string.IsNullOrEmpty(_year))
            {
                sb.Append(' ');
                sb.Append(_year);
            }
        }

        return sb.ToString();
    }

    private int ConvertDayOfWeek(DayOfWeek dayOfWeek)
    {
        return _format switch
        {
            CronFormat.Unix => (int)dayOfWeek,
            CronFormat.Quartz => dayOfWeek == DayOfWeek.Sunday ? 1 : ((int)dayOfWeek + 1),
            _ => throw new InvalidOperationException($"Unsupported format: {_format}")
        };
    }

    private string ConvertDayOfWeekForUnix(string dayOfWeek)
    {
        // Unix uses 0-6 (Sunday=0), Quartz uses 1-7 (Sunday=1)
        // If dayOfWeek contains Quartz values and we're in Unix mode, no conversion needed as we already handle it in ConvertDayOfWeek
        // This handles special characters like ?, *, ranges, etc.
        if (dayOfWeek == "?")
        {
            return "*";
        }
        return dayOfWeek;
    }

    private static string FormatValues(int[] values)
    {
        if (values.Length == 1)
        {
            return values[0].ToString();
        }
        return string.Join(",", values.OrderBy(v => v));
    }

    private void ValidateFormat(CronFormat requiredFormat, string methodName)
    {
        if (_format != requiredFormat)
        {
            throw new InvalidOperationException($"{methodName} is only supported in {requiredFormat} format.");
        }
    }

    private static void ValidateRange(int[] values, int min, int max, string fieldName)
    {
        if (values == null || values.Length == 0)
        {
            throw new ArgumentException($"At least one {fieldName} value must be specified.", fieldName);
        }

        foreach (var value in values)
        {
            if (value < min || value > max)
            {
                throw new ArgumentOutOfRangeException(fieldName, value, $"{fieldName} must be between {min} and {max}.");
            }
        }
    }

    private static void ValidateInterval(int interval, int min, int max, string fieldName)
    {
        if (interval < min || interval > max)
        {
            throw new ArgumentOutOfRangeException(nameof(interval), interval, $"{fieldName} interval must be between {min} and {max}.");
        }
    }

    private static void ValidateRange(int start, int end, int min, int max, string fieldName)
    {
        if (start < min || start > max)
        {
            throw new ArgumentOutOfRangeException(nameof(start), start, $"{fieldName} start must be between {min} and {max}.");
        }

        if (end < min || end > max)
        {
            throw new ArgumentOutOfRangeException(nameof(end), end, $"{fieldName} end must be between {min} and {max}.");
        }

        if (start >= end)
        {
            throw new ArgumentException($"{fieldName} start must be less than end.", nameof(start));
        }
    }
}

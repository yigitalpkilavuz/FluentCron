namespace FluentCron;

/// <summary>
/// Entry point for creating cron expressions using a fluent interface.
/// </summary>
public static class Cron
{
    /// <summary>
    /// Creates a new cron builder with Unix format (5 fields).
    /// </summary>
    /// <returns>A new instance of ICronBuilder configured for Unix format.</returns>
    public static ICronBuilder Unix()
    {
        return new CronBuilder(CronFormat.Unix);
    }

    /// <summary>
    /// Creates a new cron builder with Quartz format (6-7 fields).
    /// </summary>
    /// <returns>A new instance of ICronBuilder configured for Quartz format.</returns>
    public static ICronBuilder Quartz()
    {
        return new CronBuilder(CronFormat.Quartz);
    }

    /// <summary>
    /// Creates a new cron builder with the specified format.
    /// </summary>
    /// <param name="format">The cron format to use.</param>
    /// <returns>A new instance of ICronBuilder.</returns>
    public static ICronBuilder Create(CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format);
    }

    // Predefined patterns for common schedules

    /// <summary>
    /// Creates a cron expression that runs every minute.
    /// </summary>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string EveryMinute(CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format).Build();
    }

    /// <summary>
    /// Creates a cron expression that runs every hour at minute 0.
    /// </summary>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string Hourly(CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format).AtMinute(0).Build();
    }

    /// <summary>
    /// Creates a cron expression that runs daily at midnight (00:00).
    /// </summary>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string Daily(CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format).AtMinute(0).AtHour(0).Build();
    }

    /// <summary>
    /// Creates a cron expression that runs daily at a specific time.
    /// </summary>
    /// <param name="hour">The hour (0-23).</param>
    /// <param name="minute">The minute (0-59).</param>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string DailyAt(int hour, int minute, CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format).AtMinute(minute).AtHour(hour).Build();
    }

    /// <summary>
    /// Creates a cron expression that runs weekly on Sunday at midnight.
    /// </summary>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string Weekly(CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format)
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfWeek(DayOfWeek.Sunday)
            .Build();
    }

    /// <summary>
    /// Creates a cron expression that runs weekly on a specific day at a specific time.
    /// </summary>
    /// <param name="dayOfWeek">The day of the week.</param>
    /// <param name="hour">The hour (0-23).</param>
    /// <param name="minute">The minute (0-59).</param>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string WeeklyOn(DayOfWeek dayOfWeek, int hour, int minute, CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format)
            .AtMinute(minute)
            .AtHour(hour)
            .OnDayOfWeek(dayOfWeek)
            .Build();
    }

    /// <summary>
    /// Creates a cron expression that runs monthly on the first day at midnight.
    /// </summary>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string Monthly(CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format)
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(1)
            .Build();
    }

    /// <summary>
    /// Creates a cron expression that runs monthly on a specific day at a specific time.
    /// </summary>
    /// <param name="dayOfMonth">The day of the month (1-31).</param>
    /// <param name="hour">The hour (0-23).</param>
    /// <param name="minute">The minute (0-59).</param>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string MonthlyOn(int dayOfMonth, int hour, int minute, CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format)
            .AtMinute(minute)
            .AtHour(hour)
            .OnDayOfMonth(dayOfMonth)
            .Build();
    }

    /// <summary>
    /// Creates a cron expression that runs yearly on January 1st at midnight.
    /// </summary>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string Yearly(CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format)
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(1)
            .InMonth(1)
            .Build();
    }

    /// <summary>
    /// Creates a cron expression that runs on weekdays (Monday-Friday) at a specific time.
    /// </summary>
    /// <param name="hour">The hour (0-23).</param>
    /// <param name="minute">The minute (0-59).</param>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string Weekdays(int hour, int minute, CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format)
            .AtMinute(minute)
            .AtHour(hour)
            .OnDayOfWeek(
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday)
            .Build();
    }

    /// <summary>
    /// Creates a cron expression that runs on weekends (Saturday-Sunday) at a specific time.
    /// </summary>
    /// <param name="hour">The hour (0-23).</param>
    /// <param name="minute">The minute (0-59).</param>
    /// <param name="format">The cron format to use (defaults to Unix).</param>
    /// <returns>A cron expression string.</returns>
    public static string Weekends(int hour, int minute, CronFormat format = CronFormat.Unix)
    {
        return new CronBuilder(format)
            .AtMinute(minute)
            .AtHour(hour)
            .OnDayOfWeek(DayOfWeek.Saturday, DayOfWeek.Sunday)
            .Build();
    }
}

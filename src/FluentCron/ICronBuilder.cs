namespace FluentCron;

/// <summary>
/// Defines the fluent interface for building cron expressions.
/// </summary>
public interface ICronBuilder
{
    /// <summary>
    /// Specifies the minute field(s) of the cron expression.
    /// </summary>
    /// <param name="minutes">The minute values (0-59).</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder AtMinute(params int[] minutes);

    /// <summary>
    /// Specifies the hour field(s) of the cron expression.
    /// </summary>
    /// <param name="hours">The hour values (0-23).</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder AtHour(params int[] hours);

    /// <summary>
    /// Specifies the day of month field(s) of the cron expression.
    /// </summary>
    /// <param name="days">The day values (1-31).</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder OnDayOfMonth(params int[] days);

    /// <summary>
    /// Specifies the month field(s) of the cron expression.
    /// </summary>
    /// <param name="months">The month values (1-12).</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder InMonth(params int[] months);

    /// <summary>
    /// Specifies the day of week field(s) of the cron expression.
    /// </summary>
    /// <param name="daysOfWeek">The day of week values.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder OnDayOfWeek(params DayOfWeek[] daysOfWeek);

    /// <summary>
    /// Specifies the second field(s) of the cron expression (Quartz format only).
    /// </summary>
    /// <param name="seconds">The second values (0-59).</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder AtSecond(params int[] seconds);

    /// <summary>
    /// Specifies the year field(s) of the cron expression (Quartz format only).
    /// </summary>
    /// <param name="years">The year values.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder InYear(params int[] years);

    /// <summary>
    /// Sets all minute values (every minute).
    /// </summary>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryMinute();

    /// <summary>
    /// Sets all hour values (every hour).
    /// </summary>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryHour();

    /// <summary>
    /// Sets all day of month values (every day).
    /// </summary>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryDay();

    /// <summary>
    /// Sets all month values (every month).
    /// </summary>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryMonth();

    /// <summary>
    /// Sets all day of week values (every day of week).
    /// </summary>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryDayOfWeek();

    /// <summary>
    /// Sets all second values (every second, Quartz format only).
    /// </summary>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EverySecond();

    /// <summary>
    /// Sets minute interval (e.g., */5 for every 5 minutes).
    /// </summary>
    /// <param name="interval">The minute interval.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryNMinutes(int interval);

    /// <summary>
    /// Sets hour interval (e.g., */2 for every 2 hours).
    /// </summary>
    /// <param name="interval">The hour interval.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryNHours(int interval);

    /// <summary>
    /// Sets day interval (e.g., */3 for every 3 days).
    /// </summary>
    /// <param name="interval">The day interval.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryNDays(int interval);

    /// <summary>
    /// Sets second interval (e.g., */10 for every 10 seconds, Quartz format only).
    /// </summary>
    /// <param name="interval">The second interval.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder EveryNSeconds(int interval);

    /// <summary>
    /// Sets a range for seconds (e.g., 10-20, Quartz format only).
    /// </summary>
    /// <param name="start">The start second.</param>
    /// <param name="end">The end second.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder SecondRange(int start, int end);

    /// <summary>
    /// Sets a range for minutes (e.g., 10-20).
    /// </summary>
    /// <param name="start">The start minute.</param>
    /// <param name="end">The end minute.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder MinuteRange(int start, int end);

    /// <summary>
    /// Sets a range for hours (e.g., 9-17).
    /// </summary>
    /// <param name="start">The start hour.</param>
    /// <param name="end">The end hour.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder HourRange(int start, int end);

    /// <summary>
    /// Sets a range for days (e.g., 1-15).
    /// </summary>
    /// <param name="start">The start day.</param>
    /// <param name="end">The end day.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder DayRange(int start, int end);

    /// <summary>
    /// Sets a range for months (e.g., 6-8 for June through August).
    /// </summary>
    /// <param name="start">The start month (1-12).</param>
    /// <param name="end">The end month (1-12).</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder MonthRange(int start, int end);

    /// <summary>
    /// Sets a range for years (e.g., 2025-2030, Quartz format only).
    /// </summary>
    /// <param name="start">The start year.</param>
    /// <param name="end">The end year.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder YearRange(int start, int end);

    /// <summary>
    /// Sets a range for days of the week (e.g., Monday through Friday).
    /// </summary>
    /// <param name="start">The start day of the week.</param>
    /// <param name="end">The end day of the week.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder DayOfWeekRange(DayOfWeek start, DayOfWeek end);

    /// <summary>
    /// Specifies the last day of the month (Quartz format only).
    /// Outputs 'L' in the day-of-month field.
    /// </summary>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder OnLastDayOfMonth();

    /// <summary>
    /// Specifies the nearest weekday to a specific day of the month (Quartz format only).
    /// Outputs '{day}W' in the day-of-month field (e.g., '15W' = nearest weekday to the 15th).
    /// </summary>
    /// <param name="day">The day of the month (1-31).</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder OnNearestWeekday(int day);

    /// <summary>
    /// Specifies the last occurrence of a specific day of the week in the month (Quartz format only).
    /// Outputs '{day}L' in the day-of-week field (e.g., '6L' = last Friday).
    /// </summary>
    /// <param name="dayOfWeek">The day of the week.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder OnLastWeekdayOfMonth(DayOfWeek dayOfWeek);

    /// <summary>
    /// Specifies the Nth occurrence of a specific day of the week in the month (Quartz format only).
    /// Outputs '{day}#{n}' in the day-of-week field (e.g., '3#2' = second Tuesday).
    /// </summary>
    /// <param name="dayOfWeek">The day of the week.</param>
    /// <param name="occurrence">The occurrence number (1-5).</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder OnNthWeekdayOfMonth(DayOfWeek dayOfWeek, int occurrence);

    /// <summary>
    /// Specifies the last weekday (Monday-Friday) of the month (Quartz format only).
    /// Outputs 'LW' in the day-of-month field.
    /// </summary>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder OnLastWeekday();

    /// <summary>
    /// Sets a step value within a range for minutes (e.g., 10-40/5 for every 5 minutes between 10 and 40).
    /// </summary>
    /// <param name="start">The start minute.</param>
    /// <param name="end">The end minute.</param>
    /// <param name="step">The step interval.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder MinuteRangeWithStep(int start, int end, int step);

    /// <summary>
    /// Sets a step value within a range for hours (e.g., 9-17/2 for every 2 hours between 9 AM and 5 PM).
    /// </summary>
    /// <param name="start">The start hour.</param>
    /// <param name="end">The end hour.</param>
    /// <param name="step">The step interval.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder HourRangeWithStep(int start, int end, int step);

    /// <summary>
    /// Sets a step value within a range for seconds (e.g., 0-30/5, Quartz format only).
    /// </summary>
    /// <param name="start">The start second.</param>
    /// <param name="end">The end second.</param>
    /// <param name="step">The step interval.</param>
    /// <returns>The builder instance for chaining.</returns>
    ICronBuilder SecondRangeWithStep(int start, int end, int step);

    /// <summary>
    /// Builds the cron expression string.
    /// </summary>
    /// <returns>The cron expression string.</returns>
    string Build();

    /// <summary>
    /// Gets the current cron format being used.
    /// </summary>
    CronFormat Format { get; }
}

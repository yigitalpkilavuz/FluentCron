namespace FluentCron;

/// <summary>
/// Specifies the cron expression format.
/// </summary>
public enum CronFormat
{
    /// <summary>
    /// Standard Unix cron format (5 fields: minute hour day month day-of-week).
    /// </summary>
    Unix,

    /// <summary>
    /// Quartz cron format (6-7 fields: second minute hour day month day-of-week [year]).
    /// </summary>
    Quartz
}

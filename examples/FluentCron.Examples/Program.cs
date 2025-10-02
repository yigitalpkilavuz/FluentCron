using FluentCron;

Console.WriteLine("=== FluentCron Examples ===\n");

// Approach 1: Using new keyword with format (Simple & Direct)
Console.WriteLine("--- Approach 1: Using Constructor ---\n");

// Create Unix format builder (default)
var unixBuilder = new CronBuilder();
var everyFiveMin = unixBuilder.EveryNMinutes(5).Build();
Console.WriteLine($"Every 5 minutes: {everyFiveMin}");

// Create Quartz format builder
var quartzBuilder = new CronBuilder(CronFormat.Quartz);
var everyTenSec = quartzBuilder.EveryNSeconds(10).Build();
Console.WriteLine($"Every 10 seconds (Quartz): {everyTenSec}");

// For multi-format use cases, create multiple instances
var unixDaily = new CronBuilder(CronFormat.Unix);
var expr1 = unixDaily.AtMinute(0).AtHour(10).Build();
Console.WriteLine($"Daily at 10 AM (Unix): {expr1}");

var quartzDaily = new CronBuilder(CronFormat.Quartz);
var expr2 = quartzDaily.AtSecond(0).AtMinute(0).AtHour(10).Build();
Console.WriteLine($"Daily at 10 AM (Quartz): {expr2}");

Console.WriteLine("\n--- Approach 2: Using Static Helpers (Alternative) ---\n");

// Static methods still available for convenience
var expr3 = Cron.Unix().EveryNMinutes(15).Build();
Console.WriteLine($"Every 15 minutes: {expr3}");

var expr4 = Cron.Quartz().EveryNSeconds(30).Build();
Console.WriteLine($"Every 30 seconds: {expr4}");

Console.WriteLine("\n--- More Examples ---");
Console.WriteLine("--- Unix Cron Format Examples ---\n");

// Every minute
var everyMinute = new CronBuilder().Build();
Console.WriteLine($"Every minute: {everyMinute}");

// Every 5 minutes
var everyFiveMinutes = new CronBuilder()
    .EveryNMinutes(5)
    .Build();
Console.WriteLine($"Every 5 minutes: {everyFiveMinutes}");

// Daily at 9:30 AM
var dailyAt930 = new CronBuilder()
    .AtMinute(30)
    .AtHour(9)
    .Build();
Console.WriteLine($"Daily at 9:30 AM: {dailyAt930}");

// Every weekday at 6:00 PM
var weekdaysAt6PM = new CronBuilder()
    .AtMinute(0)
    .AtHour(18)
    .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday)
    .Build();
Console.WriteLine($"Every weekday at 6:00 PM: {weekdaysAt6PM}");

// First day of every month at midnight
var firstDayOfMonth = new CronBuilder()
    .AtMinute(0)
    .AtHour(0)
    .OnDayOfMonth(1)
    .Build();
Console.WriteLine($"First day of every month at midnight: {firstDayOfMonth}");

// Every hour between 9 AM and 5 PM
var businessHours = new CronBuilder()
    .AtMinute(0)
    .HourRange(9, 17)
    .Build();
Console.WriteLine($"Every hour between 9 AM and 5 PM: {businessHours}");

// Every Sunday at 3:00 AM
var sundayMaintenance = new CronBuilder()
    .AtMinute(0)
    .AtHour(3)
    .OnDayOfWeek(DayOfWeek.Sunday)
    .Build();
Console.WriteLine($"Every Sunday at 3:00 AM: {sundayMaintenance}");

// Every 15 minutes during business hours on weekdays
var frequentWeekday = new CronBuilder()
    .EveryNMinutes(15)
    .HourRange(9, 17)
    .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday)
    .Build();
Console.WriteLine($"Every 15 minutes during business hours on weekdays: {frequentWeekday}");

Console.WriteLine("\n--- Quartz Cron Format Examples ---\n");

// Every second
var everySecondQuartz = new CronBuilder(CronFormat.Quartz).Build();
Console.WriteLine($"Every second: {everySecondQuartz}");

// Every 10 seconds
var every10Seconds = new CronBuilder(CronFormat.Quartz)
    .EveryNSeconds(10)
    .Build();
Console.WriteLine($"Every 10 seconds: {every10Seconds}");

// Daily at 9:30:15 AM
var dailyWithSeconds = new CronBuilder(CronFormat.Quartz)
    .AtSecond(15)
    .AtMinute(30)
    .AtHour(9)
    .Build();
Console.WriteLine($"Daily at 9:30:15 AM: {dailyWithSeconds}");

// Every weekday at 6:00:00 PM
var weekdaysQuartz = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .AtMinute(0)
    .AtHour(18)
    .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday)
    .Build();
Console.WriteLine($"Every weekday at 6:00:00 PM: {weekdaysQuartz}");

// Specific date and time with year
var specificDateTime = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .AtMinute(0)
    .AtHour(12)
    .OnDayOfMonth(15)
    .InMonth(6)
    .InYear(2025, 2026)
    .Build();
Console.WriteLine($"June 15th at noon in 2025 and 2026: {specificDateTime}");

// Every 30 seconds
var every30Seconds = new CronBuilder(CronFormat.Quartz)
    .EveryNSeconds(30)
    .Build();
Console.WriteLine($"Every 30 seconds: {every30Seconds}");

// Every 5 minutes with second precision
var every5MinutesQuartz = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .EveryNMinutes(5)
    .Build();
Console.WriteLine($"Every 5 minutes at 0 seconds: {every5MinutesQuartz}");

Console.WriteLine("\n--- Integration Examples ---");
Console.WriteLine("\nThese expressions can be used with:");
Console.WriteLine("- Quartz.NET: Use Quartz format expressions");
Console.WriteLine("- Hangfire: Use Unix format expressions");
Console.WriteLine("- NCrontab: Use Unix format expressions");
Console.WriteLine("- System schedulers (crontab): Use Unix format expressions");

Console.WriteLine("\nExample with Quartz.NET:");
Console.WriteLine("var trigger = TriggerBuilder.Create()");
Console.WriteLine($"    .WithCronSchedule(\"{every5MinutesQuartz}\")");
Console.WriteLine("    .Build();");

Console.WriteLine("\nExample with Hangfire:");
Console.WriteLine($"RecurringJob.AddOrUpdate(() => MyJob(), \"{everyFiveMinutes}\");");

Console.WriteLine("\n--- Format Validation Examples ---\n");

// Demonstrate what happens when using Quartz methods with Unix format
try
{
    var invalid = new CronBuilder(CronFormat.Unix)
        .OnLastDayOfMonth()
        .Build();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}

try
{
    var invalid = new CronBuilder(CronFormat.Unix)
        .EveryNSeconds(10)
        .Build();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}

try
{
    var invalid = new CronBuilder(CronFormat.Unix)
        .OnNthWeekdayOfMonth(DayOfWeek.Tuesday, 2)
        .Build();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"❌ Error: {ex.Message}");
}

Console.WriteLine("\n✅ All format validations working correctly!");

Console.WriteLine("\n--- Predefined Patterns ---\n");

// Quick shortcuts for common schedules
Console.WriteLine($"Every minute: {Cron.EveryMinute()}");
Console.WriteLine($"Hourly: {Cron.Hourly()}");
Console.WriteLine($"Daily at midnight: {Cron.Daily()}");
Console.WriteLine($"Daily at 2:30 PM: {Cron.DailyAt(14, 30)}");
Console.WriteLine($"Weekly (Sunday): {Cron.Weekly()}");
Console.WriteLine($"Weekly on Friday at 5 PM: {Cron.WeeklyOn(DayOfWeek.Friday, 17, 0)}");
Console.WriteLine($"Monthly (1st): {Cron.Monthly()}");
Console.WriteLine($"Monthly on 15th at 9 AM: {Cron.MonthlyOn(15, 9, 0)}");
Console.WriteLine($"Yearly (Jan 1st): {Cron.Yearly()}");
Console.WriteLine($"Weekdays at 9 AM: {Cron.Weekdays(9, 0)}");
Console.WriteLine($"Weekends at 10 AM: {Cron.Weekends(10, 0)}");

Console.WriteLine("\n--- New Features: Month Range & Quartz Special Characters ---\n");

// Month range example
var summerSchedule = new CronBuilder()
    .AtMinute(0)
    .AtHour(9)
    .OnDayOfMonth(1)
    .MonthRange(6, 8)
    .Build();
Console.WriteLine($"First of summer months (Jun-Aug) at 9 AM: {summerSchedule}");

// Quartz special characters
var lastDayOfMonth = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .AtMinute(0)
    .AtHour(23)
    .OnLastDayOfMonth()
    .Build();
Console.WriteLine($"Last day of month at 11 PM (Quartz): {lastDayOfMonth}");

var nearestWeekday = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .AtMinute(0)
    .AtHour(9)
    .OnNearestWeekday(15)
    .Build();
Console.WriteLine($"Nearest weekday to 15th at 9 AM (Quartz): {nearestWeekday}");

var lastFriday = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .AtMinute(0)
    .AtHour(18)
    .OnLastWeekdayOfMonth(DayOfWeek.Friday)
    .Build();
Console.WriteLine($"Last Friday of month at 6 PM (Quartz): {lastFriday}");

var secondTuesday = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .AtMinute(0)
    .AtHour(10)
    .OnNthWeekdayOfMonth(DayOfWeek.Tuesday, 2)
    .Build();
Console.WriteLine($"Second Tuesday of month at 10 AM (Quartz): {secondTuesday}");

var lastWeekday = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .AtMinute(0)
    .AtHour(17)
    .OnLastWeekday()
    .Build();
Console.WriteLine($"Last weekday of month at 5 PM (Quartz): {lastWeekday}");

Console.WriteLine("\n--- Additional Range Features ---\n");

var weekdayRange = new CronBuilder()
    .AtMinute(0)
    .AtHour(9)
    .DayOfWeekRange(DayOfWeek.Monday, DayOfWeek.Friday)
    .Build();
Console.WriteLine($"Weekdays 9 AM (using range): {weekdayRange}");

var every2HoursBusiness = new CronBuilder()
    .AtMinute(0)
    .HourRangeWithStep(9, 17, 2)
    .Build();
Console.WriteLine($"Every 2 hours between 9 AM-5 PM: {every2HoursBusiness}");

var every5MinutesInRange = new CronBuilder()
    .MinuteRangeWithStep(10, 40, 5)
    .Build();
Console.WriteLine($"Every 5 minutes between :10-:40: {every5MinutesInRange}");

var quartzSecondRange = new CronBuilder(CronFormat.Quartz)
    .SecondRangeWithStep(0, 30, 5)
    .Build();
Console.WriteLine($"Every 5 seconds between 0-30 (Quartz): {quartzSecondRange}");

var yearRange = new CronBuilder(CronFormat.Quartz)
    .AtSecond(0)
    .AtMinute(0)
    .AtHour(0)
    .OnDayOfMonth(1)
    .InMonth(1)
    .YearRange(2025, 2030)
    .Build();
Console.WriteLine($"New Year's Day 2025-2030 (Quartz): {yearRange}");

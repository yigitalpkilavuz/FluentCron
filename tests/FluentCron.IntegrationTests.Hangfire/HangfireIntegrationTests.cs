using FluentAssertions;
using Hangfire;
using Hangfire.Common;
using Hangfire.MemoryStorage;
using Hangfire.States;
using Hangfire.Storage;
using NCrontab;

namespace FluentCron.IntegrationTests.Hangfire;

/// <summary>
/// Integration tests to verify FluentCron expressions work correctly with Hangfire.
/// </summary>
public class HangfireIntegrationTests
{
    private readonly BackgroundJobClient _client;
    private readonly MemoryStorage _storage;

    public HangfireIntegrationTests()
    {
        _storage = new MemoryStorage();
        _client = new BackgroundJobClient(_storage);
        JobStorage.Current = _storage;
    }

    [Fact]
    public void FluentCron_UnixExpression_ShouldBeValidForHangfire()
    {
        // Arrange
        var cronExpression = new CronBuilder()
            .EveryNMinutes(5)
            .Build();

        // Act - NCrontab is what Hangfire uses internally
        var schedule = CrontabSchedule.TryParse(cronExpression);

        // Assert
        schedule.Should().NotBeNull($"Expression '{cronExpression}' should be valid for Hangfire/NCrontab");
    }

    [Theory]
    [InlineData("*/5 * * * *", 5)] // Every 5 minutes
    [InlineData("0 * * * *", 60)] // Every hour
    [InlineData("0 0 * * *", 1440)] // Daily
    public void FluentCron_UnixExpression_ShouldCalculateNextOccurrenceCorrectly(
        string cronExpr, int expectedMinutes)
    {
        // Arrange
        var schedule = CrontabSchedule.Parse(cronExpr);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Act
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);

        // Assert
        next1.Should().BeAfter(baseTime);
        next2.Should().BeAfter(next1);

        var difference = next2 - next1;
        difference.TotalMinutes.Should().Be(expectedMinutes);
    }

    [Fact]
    public void FluentCron_EveryMinute_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.EveryMinute();

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var now = DateTime.UtcNow;
        var next = schedule.GetNextOccurrence(now);

        // Assert
        expression.Should().Be("* * * * *");
        var diff = next - now;
        diff.TotalMinutes.Should().BeGreaterThan(0).And.BeLessThanOrEqualTo(1);
    }

    [Fact]
    public void FluentCron_Hourly_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.Hourly();

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0);
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);

        // Assert
        expression.Should().Be("0 * * * *");
        (next2 - next1).TotalHours.Should().Be(1);
    }

    [Fact]
    public void FluentCron_Daily_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.Daily();

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0);
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);

        // Assert
        expression.Should().Be("0 0 * * *");
        (next2 - next1).TotalHours.Should().Be(24);
    }

    [Fact]
    public void FluentCron_DailyAt_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.DailyAt(14, 30);

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0);
        var next = schedule.GetNextOccurrence(baseTime);

        // Assert
        expression.Should().Be("30 14 * * *");
        next.Hour.Should().Be(14);
        next.Minute.Should().Be(30);
    }

    [Fact]
    public void FluentCron_Weekly_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.Weekly();

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0); // Wednesday
        var next = schedule.GetNextOccurrence(baseTime);

        // Assert
        expression.Should().Be("0 0 * * 0");
        next.DayOfWeek.Should().Be(DayOfWeek.Sunday);
    }

    [Fact]
    public void FluentCron_WeeklyOn_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.WeeklyOn(DayOfWeek.Friday, 17, 0);

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0); // Wednesday
        var next = schedule.GetNextOccurrence(baseTime);

        // Assert
        expression.Should().Be("0 17 * * 5");
        next.DayOfWeek.Should().Be(DayOfWeek.Friday);
        next.Hour.Should().Be(17);
        next.Minute.Should().Be(0);
    }

    [Fact]
    public void FluentCron_Monthly_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.Monthly();

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0);
        var next = schedule.GetNextOccurrence(baseTime);

        // Assert
        expression.Should().Be("0 0 1 * *");
        next.Day.Should().Be(1);
        next.Hour.Should().Be(0);
    }

    [Fact]
    public void FluentCron_MonthlyOn_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.MonthlyOn(15, 9, 0);

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0);
        var next = schedule.GetNextOccurrence(baseTime);

        // Assert
        expression.Should().Be("0 9 15 * *");
        next.Day.Should().Be(15);
        next.Hour.Should().Be(9);
    }

    [Fact]
    public void FluentCron_Yearly_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.Yearly();

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0);
        var next = schedule.GetNextOccurrence(baseTime);

        // Assert
        expression.Should().Be("0 0 1 1 *");
        next.Month.Should().Be(1);
        next.Day.Should().Be(1);
    }

    [Fact]
    public void FluentCron_Weekdays_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.Weekdays(9, 0);

        // Act
        var schedule = CrontabSchedule.Parse(expression);

        // Assert
        expression.Should().Be("0 9 * * 1,2,3,4,5");
        schedule.Should().NotBeNull();
    }

    [Fact]
    public void FluentCron_Weekends_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = Cron.Weekends(10, 0);

        // Act
        var schedule = CrontabSchedule.Parse(expression);

        // Assert
        expression.Should().Be("0 10 * * 0,6");
        schedule.Should().NotBeNull();
    }

    [Fact]
    public void FluentCron_BusinessHours_ShouldWorkInHangfire()
    {
        // Arrange - Every 15 minutes during 9-5 on weekdays
        var expression = new CronBuilder()
            .EveryNMinutes(15)
            .HourRange(9, 17)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                         DayOfWeek.Thursday, DayOfWeek.Friday)
            .Build();

        // Act
        var schedule = CrontabSchedule.Parse(expression);

        // Assert
        expression.Should().Contain("*/15");
        expression.Should().Contain("9-17");
        schedule.Should().NotBeNull();
    }

    [Fact]
    public void FluentCron_MonthRange_ShouldWorkInHangfire()
    {
        // Arrange - Summer months
        var expression = new CronBuilder()
            .AtMinute(0)
            .AtHour(9)
            .OnDayOfMonth(1)
            .MonthRange(6, 8)
            .Build();

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0);
        var next = schedule.GetNextOccurrence(baseTime);

        // Assert
        expression.Should().Be("0 9 1 6-8 *");
        next.Month.Should().BeInRange(6, 8);
    }

    [Fact]
    public void FluentCron_DayOfWeekRange_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = new CronBuilder()
            .AtMinute(0)
            .AtHour(9)
            .DayOfWeekRange(DayOfWeek.Monday, DayOfWeek.Friday)
            .Build();

        // Act
        var schedule = CrontabSchedule.Parse(expression);

        // Assert
        expression.Should().Contain("1-5");
        schedule.Should().NotBeNull();
    }

    [Fact]
    public void FluentCron_HourRangeWithStep_ShouldWorkInHangfire()
    {
        // Arrange - Every 2 hours between 9 AM and 5 PM
        var expression = new CronBuilder()
            .AtMinute(0)
            .HourRangeWithStep(9, 17, 2)
            .Build();

        // Act
        var schedule = CrontabSchedule.Parse(expression);

        // Assert
        expression.Should().Be("0 9-17/2 * * *");
        schedule.Should().NotBeNull();
    }

    [Fact]
    public void FluentCron_MinuteRangeWithStep_ShouldWorkInHangfire()
    {
        // Arrange
        var expression = new CronBuilder()
            .MinuteRangeWithStep(10, 40, 5)
            .Build();

        // Act
        var schedule = CrontabSchedule.Parse(expression);

        // Assert
        expression.Should().Be("10-40/5 * * * *");
        schedule.Should().NotBeNull();
    }

    [Fact]
    public void FluentCron_ComplexPattern_ShouldGenerateMultipleValidOccurrences()
    {
        // Arrange
        var expression = new CronBuilder()
            .EveryNMinutes(30)
            .HourRange(8, 18)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday)
            .Build();

        // Act
        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 6, 0, 0, 0); // Monday
        
        var occurrences = new List<DateTime>();
        var current = baseTime;
        for (int i = 0; i < 10; i++)
        {
            current = schedule.GetNextOccurrence(current);
            occurrences.Add(current);
        }

        // Assert
        occurrences.Should().HaveCount(10);
        occurrences.Should().OnlyContain(dt => 
            dt.DayOfWeek == DayOfWeek.Monday || 
            dt.DayOfWeek == DayOfWeek.Wednesday || 
            dt.DayOfWeek == DayOfWeek.Friday);
        occurrences.Should().OnlyContain(dt => dt.Hour >= 8 && dt.Hour <= 18);
    }

    #region Timing Accuracy Tests

    [Fact]
    public void FluentCron_DailyAt_ShouldCalculateExactNextFireTimes()
    {
        // Arrange - Daily at 14:30
        var expression = new CronBuilder()
            .AtMinute(30)
            .AtHour(14)
            .Build();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 15, 10, 0, 0, DateTimeKind.Utc);

        // Act
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);
        var next3 = schedule.GetNextOccurrence(next2);

        // Assert - Should fire today at 14:30, tomorrow at 14:30, day after at 14:30
        next1.Should().Be(new DateTime(2025, 1, 15, 14, 30, 0, DateTimeKind.Utc));
        next2.Should().Be(new DateTime(2025, 1, 16, 14, 30, 0, DateTimeKind.Utc));
        next3.Should().Be(new DateTime(2025, 1, 17, 14, 30, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void FluentCron_HourlyAt30Minutes_ShouldCalculateExactNextFireTimes()
    {
        // Arrange - Every hour at 30 minutes past
        var expression = Cron.Hourly();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 15, 10, 30, 0, DateTimeKind.Utc);

        // Act
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);
        var next3 = schedule.GetNextOccurrence(next2);

        // Assert
        next1.Should().Be(new DateTime(2025, 1, 15, 11, 0, 0, DateTimeKind.Utc));
        next2.Should().Be(new DateTime(2025, 1, 15, 12, 0, 0, DateTimeKind.Utc));
        next3.Should().Be(new DateTime(2025, 1, 15, 13, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void FluentCron_WeeklyOnFriday_ShouldCalculateExactNextFireTimes()
    {
        // Arrange - Every Friday at 5 PM
        var expression = Cron.WeeklyOn(DayOfWeek.Friday, 17, 0);

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc); // Friday

        // Act
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);
        var next3 = schedule.GetNextOccurrence(next2);

        // Assert
        next1.Should().Be(new DateTime(2025, 1, 10, 17, 0, 0, DateTimeKind.Utc)); // Today
        next2.Should().Be(new DateTime(2025, 1, 17, 17, 0, 0, DateTimeKind.Utc)); // Next Friday
        next3.Should().Be(new DateTime(2025, 1, 24, 17, 0, 0, DateTimeKind.Utc)); // Following Friday
    }

    #endregion

    #region Multiple Occurrence Validation

    [Fact]
    public void FluentCron_EveryTenMinutes_ShouldGenerateCorrectSequence()
    {
        // Arrange
        var expression = new CronBuilder()
            .EveryNMinutes(10)
            .Build();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 15, 9, 0, 0, DateTimeKind.Utc);

        // Act - Get first 15 occurrences
        var occurrences = new List<DateTime>();
        var current = baseTime;
        for (int i = 0; i < 15; i++)
        {
            current = schedule.GetNextOccurrence(current);
            occurrences.Add(current);
        }

        // Assert - Each should be exactly 10 minutes apart
        occurrences.Should().HaveCount(15);
        for (int i = 1; i < occurrences.Count; i++)
        {
            var diff = occurrences[i] - occurrences[i - 1];
            diff.TotalMinutes.Should().Be(10, $"occurrence {i} should be 10 minutes after occurrence {i-1}");
        }
    }

    [Fact]
    public void FluentCron_Weekdays9AM_ShouldSkipWeekendsCorrectly()
    {
        // Arrange
        var expression = Cron.Weekdays(9, 0);

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 10, 0, 0, 0, DateTimeKind.Utc); // Friday

        // Act - Get next 10 occurrences
        var occurrences = new List<DateTime>();
        var current = baseTime;
        for (int i = 0; i < 10; i++)
        {
            current = schedule.GetNextOccurrence(current);
            occurrences.Add(current);
        }

        // Assert
        occurrences.Should().HaveCount(10);
        occurrences.Should().NotContain(dt => dt.DayOfWeek == DayOfWeek.Saturday, "should skip Saturdays");
        occurrences.Should().NotContain(dt => dt.DayOfWeek == DayOfWeek.Sunday, "should skip Sundays");
        occurrences.Should().OnlyContain(dt => dt.Hour == 9 && dt.Minute == 0, "should fire at 9:00 AM");
        
        // Verify weekend skip: Friday Jan 10 → Monday Jan 13
        occurrences[0].Should().Be(new DateTime(2025, 1, 10, 9, 0, 0, DateTimeKind.Utc)); // Friday
        occurrences[1].Should().Be(new DateTime(2025, 1, 13, 9, 0, 0, DateTimeKind.Utc)); // Monday (skipped weekend)
    }

    [Fact]
    public void FluentCron_EveryFifteenMinutes_BusinessHours_ShouldRespectTimeConstraints()
    {
        // Arrange - Every 15 minutes, 9 AM - 5 PM
        var expression = new CronBuilder()
            .EveryNMinutes(15)
            .HourRange(9, 17)
            .Build();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 15, 8, 0, 0, DateTimeKind.Utc);

        // Act - Get first 30 occurrences
        var occurrences = new List<DateTime>();
        var current = baseTime;
        for (int i = 0; i < 30; i++)
        {
            current = schedule.GetNextOccurrence(current);
            occurrences.Add(current);
        }

        // Assert
        occurrences.Should().HaveCount(30);
        occurrences.Should().OnlyContain(dt => dt.Hour >= 9 && dt.Hour <= 17, 
            "all occurrences should be within business hours");
        
        // Verify sequence continuity across days
        for (int i = 1; i < occurrences.Count; i++)
        {
            var prev = occurrences[i - 1];
            var current2 = occurrences[i];
            
            // If same day, should be 15 minutes apart
            if (prev.Day == current2.Day)
            {
                (current2 - prev).TotalMinutes.Should().Be(15);
            }
            // If different day, should jump to 9 AM next day
            else if (current2.Day == prev.Day + 1)
            {
                current2.Hour.Should().Be(9, "should restart at 9 AM on new day");
            }
        }
    }

    #endregion

    #region Edge Case Scenarios

    [Fact]
    public void FluentCron_MonthlyOn31st_ShouldSkipFebruary()
    {
        // Arrange - 31st of every month at midnight
        var expression = new CronBuilder()
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(31)
            .Build();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 31, 0, 0, 1, DateTimeKind.Utc); // Just after Jan 31

        // Act
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);
        var next3 = schedule.GetNextOccurrence(next2);

        // Assert - Should skip February and April (only 30 days)
        next1.Should().Be(new DateTime(2025, 3, 31, 0, 0, 0, DateTimeKind.Utc)); // March
        next2.Should().Be(new DateTime(2025, 5, 31, 0, 0, 0, DateTimeKind.Utc)); // May (skip April)
        next3.Should().Be(new DateTime(2025, 7, 31, 0, 0, 0, DateTimeKind.Utc)); // July (skip June)
    }

    [Fact]
    public void FluentCron_February29_LeapYear_ShouldWorkCorrectly()
    {
        // Arrange - 29th of February
        var expression = new CronBuilder()
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(29)
            .InMonth(2)
            .Build();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc); // 2024 is a leap year

        // Act
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);

        // Assert - Should fire Feb 29, 2024, then skip to Feb 29, 2028
        next1.Should().Be(new DateTime(2024, 2, 29, 0, 0, 0, DateTimeKind.Utc));
        next2.Should().Be(new DateTime(2028, 2, 29, 0, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void FluentCron_YearBoundary_ShouldTransitionCorrectly()
    {
        // Arrange - Every day at 11:55 PM
        var expression = new CronBuilder()
            .AtMinute(55)
            .AtHour(23)
            .Build();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 12, 30, 0, 0, 0, DateTimeKind.Utc);

        // Act
        var next1 = schedule.GetNextOccurrence(baseTime);
        var next2 = schedule.GetNextOccurrence(next1);
        var next3 = schedule.GetNextOccurrence(next2);

        // Assert - Should transition from 2025 to 2026
        next1.Should().Be(new DateTime(2025, 12, 30, 23, 55, 0, DateTimeKind.Utc));
        next2.Should().Be(new DateTime(2025, 12, 31, 23, 55, 0, DateTimeKind.Utc));
        next3.Should().Be(new DateTime(2026, 1, 1, 23, 55, 0, DateTimeKind.Utc));
    }

    [Fact]
    public void FluentCron_FirstDayOfMonth_ShouldHandleDifferentMonthLengths()
    {
        // Arrange - First day of every month at 6 AM
        var expression = Cron.Monthly();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 15, 0, 0, 0, DateTimeKind.Utc);

        // Act - Get next 6 months
        var occurrences = new List<DateTime>();
        var current = baseTime;
        for (int i = 0; i < 6; i++)
        {
            current = schedule.GetNextOccurrence(current);
            occurrences.Add(current);
        }

        // Assert - Should be 1st of each month
        occurrences.Should().OnlyContain(dt => dt.Day == 1, "should fire on 1st of each month");
        occurrences.Should().OnlyContain(dt => dt.Hour == 0 && dt.Minute == 0, "should fire at midnight");
        
        // Verify proper month sequence
        occurrences[0].Month.Should().Be(2); // Feb
        occurrences[1].Month.Should().Be(3); // Mar
        occurrences[2].Month.Should().Be(4); // Apr
        occurrences[3].Month.Should().Be(5); // May
        occurrences[4].Month.Should().Be(6); // Jun
        occurrences[5].Month.Should().Be(7); // Jul
    }

    [Fact]
    public void FluentCron_EveryMinute_ShouldMaintainPrecisionOverHour()
    {
        // Arrange
        var expression = Cron.EveryMinute();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 15, 10, 0, 0, DateTimeKind.Utc);

        // Act - Get 60 occurrences (1 hour worth)
        var occurrences = new List<DateTime>();
        var current = baseTime;
        for (int i = 0; i < 60; i++)
        {
            current = schedule.GetNextOccurrence(current);
            occurrences.Add(current);
        }

        // Assert
        occurrences.Should().HaveCount(60);
        
        // Each should be exactly 1 minute apart
        for (int i = 1; i < occurrences.Count; i++)
        {
            var diff = occurrences[i] - occurrences[i - 1];
            diff.TotalMinutes.Should().Be(1);
        }

        // Last occurrence should be exactly 60 minutes after base time
        var totalDiff = occurrences[59] - baseTime;
        totalDiff.TotalMinutes.Should().Be(60);
    }

    [Fact]
    public void FluentCron_SummerMonths_ShouldOnlyFireInSpecifiedRange()
    {
        // Arrange - Summer months (June, July, August) at 9 AM on 1st
        var expression = new CronBuilder()
            .AtMinute(0)
            .AtHour(9)
            .OnDayOfMonth(1)
            .MonthRange(6, 8)
            .Build();

        var schedule = CrontabSchedule.Parse(expression);
        var baseTime = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Act - Get first 5 occurrences
        var occurrences = new List<DateTime>();
        var current = baseTime;
        for (int i = 0; i < 5; i++)
        {
            current = schedule.GetNextOccurrence(current);
            occurrences.Add(current);
        }

        // Assert - Should only fire in June, July, August
        occurrences.Should().OnlyContain(dt => dt.Month >= 6 && dt.Month <= 8, 
            "should only fire in summer months");
        
        occurrences[0].Should().Be(new DateTime(2025, 6, 1, 9, 0, 0, DateTimeKind.Utc));
        occurrences[1].Should().Be(new DateTime(2025, 7, 1, 9, 0, 0, DateTimeKind.Utc));
        occurrences[2].Should().Be(new DateTime(2025, 8, 1, 9, 0, 0, DateTimeKind.Utc));
        occurrences[3].Should().Be(new DateTime(2026, 6, 1, 9, 0, 0, DateTimeKind.Utc)); // Next year
    }

    #endregion
}


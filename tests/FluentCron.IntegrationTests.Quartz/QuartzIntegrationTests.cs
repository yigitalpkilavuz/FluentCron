using FluentAssertions;
using Quartz;
using Quartz.Impl;

namespace FluentCron.IntegrationTests.Quartz;

/// <summary>
/// Integration tests to verify FluentCron expressions work correctly with Quartz.NET scheduler.
/// </summary>
public class QuartzIntegrationTests
{
    [Fact]
    public void FluentCron_QuartzExpression_ShouldBeValidInQuartzScheduler()
    {
        // Arrange
        var cronExpression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .EveryNMinutes(5)
            .Build();

        // Act
        var isValid = CronExpression.IsValidExpression(cronExpression);

        // Assert
        isValid.Should().BeTrue($"Expression '{cronExpression}' should be valid for Quartz");
    }

    [Fact]
    public async Task FluentCron_QuartzExpression_ShouldScheduleJobCorrectly()
    {
        // Arrange
        var scheduler = await StdSchedulerFactory.GetDefaultScheduler();
        await scheduler.Start();

        var cronExpression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(9)
            .Build();

        var job = JobBuilder.Create<TestJob>()
            .WithIdentity("testJob", "testGroup")
            .Build();

        var trigger = TriggerBuilder.Create()
            .WithIdentity("testTrigger", "testGroup")
            .WithCronSchedule(cronExpression)
            .Build();

        // Act
        var scheduleDate = await scheduler.ScheduleJob(job, trigger);

        // Assert
        scheduleDate.Should().NotBe(DateTimeOffset.MinValue);
        
        var retrievedTrigger = await scheduler.GetTrigger(trigger.Key);
        retrievedTrigger.Should().NotBeNull();

        // Cleanup
        await scheduler.Shutdown();
    }

    [Theory]
    [InlineData("*/5 * * * * ? *", 5)] // Every 5 seconds
    [InlineData("0 */10 * * * ? *", 10)] // Every 10 minutes
    [InlineData("0 0 9-17 * * ? *", 9)] // Business hours
    public void FluentCron_QuartzExpression_ShouldCalculateNextFireTimeCorrectly(
        string cronExpr, int expectedInterval)
    {
        // Arrange
        var expression = new CronExpression(cronExpr);
        var now = DateTimeOffset.UtcNow;

        // Act
        var nextFireTime = expression.GetNextValidTimeAfter(now);
        var secondFireTime = expression.GetNextValidTimeAfter(nextFireTime!.Value);

        // Assert
        nextFireTime.Should().NotBeNull();
        secondFireTime.Should().NotBeNull();
        
        var difference = secondFireTime!.Value - nextFireTime!.Value;
        
        // For business hours, we just verify it calculates a next time
        if (expectedInterval == 9)
        {
            difference.Should().BeGreaterThan(TimeSpan.Zero);
        }
        else if (cronExpr.Contains("*/5 * * * * ? *"))
        {
            difference.TotalSeconds.Should().Be(5);
        }
        else if (cronExpr.Contains("0 */10"))
        {
            difference.TotalMinutes.Should().Be(10);
        }
    }

    [Fact]
    public void FluentCron_EveryNSeconds_ShouldWorkInQuartz()
    {
        // Arrange
        var expression = new CronBuilder(CronFormat.Quartz)
            .EveryNSeconds(30)
            .Build();

        // Act
        var cronExpr = new CronExpression(expression);
        var now = DateTimeOffset.UtcNow;
        var next1 = cronExpr.GetNextValidTimeAfter(now);
        var next2 = cronExpr.GetNextValidTimeAfter(next1!.Value);

        // Assert
        expression.Should().Be("*/30 * * * * ? *");
        var diff = next2!.Value - next1!.Value;
        diff.TotalSeconds.Should().Be(30);
    }

    [Fact]
    public void FluentCron_OnLastDayOfMonth_ShouldWorkInQuartz()
    {
        // Arrange
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(23)
            .OnLastDayOfMonth()
            .Build();

        // Act
        var cronExpr = new CronExpression(expression);
        var isValid = CronExpression.IsValidExpression(expression);

        // Assert
        isValid.Should().BeTrue();
        expression.Should().Contain("L");
    }

    [Fact]
    public void FluentCron_OnNthWeekdayOfMonth_ShouldWorkInQuartz()
    {
        // Arrange - Second Tuesday of the month
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(10)
            .OnNthWeekdayOfMonth(DayOfWeek.Tuesday, 2)
            .Build();

        // Act
        var cronExpr = new CronExpression(expression);
        var isValid = CronExpression.IsValidExpression(expression);

        // Assert
        isValid.Should().BeTrue();
        expression.Should().Contain("#2");
    }

    [Fact]
    public void FluentCron_OnNearestWeekday_ShouldWorkInQuartz()
    {
        // Arrange - Nearest weekday to 15th
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(9)
            .OnNearestWeekday(15)
            .Build();

        // Act
        var cronExpr = new CronExpression(expression);
        var isValid = CronExpression.IsValidExpression(expression);

        // Assert
        isValid.Should().BeTrue();
        expression.Should().Contain("15W");
    }

    [Fact]
    public void FluentCron_YearRange_ShouldWorkInQuartz()
    {
        // Arrange
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(1)
            .InMonth(1)
            .YearRange(2025, 2030)
            .Build();

        // Act
        var cronExpr = new CronExpression(expression);
        var isValid = CronExpression.IsValidExpression(expression);

        // Assert
        isValid.Should().BeTrue();
        expression.Should().Contain("2025-2030");
    }

    [Fact]
    public void FluentCron_ComplexBusinessHoursPattern_ShouldWorkInQuartz()
    {
        // Arrange - Every 15 minutes during business hours on weekdays
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .EveryNMinutes(15)
            .HourRange(9, 17)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, 
                         DayOfWeek.Thursday, DayOfWeek.Friday)
            .Build();

        // Act
        var cronExpr = new CronExpression(expression);
        var isValid = CronExpression.IsValidExpression(expression);

        // Assert
        isValid.Should().BeTrue();
        expression.Should().Contain("*/15");
        expression.Should().Contain("9-17");
    }

    [Fact]
    public void FluentCron_RangeWithStep_ShouldWorkInQuartz()
    {
        // Arrange - Every 5 seconds between 0-30 seconds
        var expression = new CronBuilder(CronFormat.Quartz)
            .SecondRangeWithStep(0, 30, 5)
            .Build();

        // Act
        var cronExpr = new CronExpression(expression);
        var isValid = CronExpression.IsValidExpression(expression);

        // Assert
        isValid.Should().BeTrue();
        expression.Should().Contain("0-30/5");
    }

    #region Timing Accuracy Tests

    [Fact]
    public void FluentCron_DailyAt_ShouldCalculateExactNextFireTimes()
    {
        // Arrange - Daily at 14:30 UTC
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(30)
            .AtHour(14)
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2025, 1, 15, 10, 0, 0, TimeSpan.Zero);

        // Act
        var next1 = cronExpr.GetNextValidTimeAfter(baseTime);
        var next2 = cronExpr.GetNextValidTimeAfter(next1!.Value);
        var next3 = cronExpr.GetNextValidTimeAfter(next2!.Value);

        // Assert - Should fire today at 14:30, tomorrow at 14:30, day after at 14:30 (all UTC)
        next1.Should().Be(new DateTimeOffset(2025, 1, 15, 14, 30, 0, TimeSpan.Zero));
        next2.Should().Be(new DateTimeOffset(2025, 1, 16, 14, 30, 0, TimeSpan.Zero));
        next3.Should().Be(new DateTimeOffset(2025, 1, 17, 14, 30, 0, TimeSpan.Zero));
    }

    [Fact]
    public void FluentCron_WeeklyOnMonday_ShouldCalculateExactNextFireTimes()
    {
        // Arrange - Every Monday at 9:00 AM UTC
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(9)
            .OnDayOfWeek(DayOfWeek.Monday)
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2025, 1, 13, 10, 0, 0, TimeSpan.Zero); // Monday, Jan 13

        // Act
        var next1 = cronExpr.GetNextValidTimeAfter(baseTime);
        var next2 = cronExpr.GetNextValidTimeAfter(next1!.Value);
        var next3 = cronExpr.GetNextValidTimeAfter(next2!.Value);

        // Assert - Should fire next Monday at 9 AM, then the following Monday, etc.
        next1.Should().Be(new DateTimeOffset(2025, 1, 20, 9, 0, 0, TimeSpan.Zero));
        next2.Should().Be(new DateTimeOffset(2025, 1, 27, 9, 0, 0, TimeSpan.Zero));
        next3.Should().Be(new DateTimeOffset(2025, 2, 3, 9, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void FluentCron_MonthlyOnFirst_ShouldCalculateExactNextFireTimes()
    {
        // Arrange - First day of every month at midnight UTC
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(1)
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2025, 1, 15, 10, 0, 0, TimeSpan.Zero);

        // Act
        var next1 = cronExpr.GetNextValidTimeAfter(baseTime);
        var next2 = cronExpr.GetNextValidTimeAfter(next1!.Value);
        var next3 = cronExpr.GetNextValidTimeAfter(next2!.Value);

        // Assert
        next1.Should().Be(new DateTimeOffset(2025, 2, 1, 0, 0, 0, TimeSpan.Zero));
        next2.Should().Be(new DateTimeOffset(2025, 3, 1, 0, 0, 0, TimeSpan.Zero));
        next3.Should().Be(new DateTimeOffset(2025, 4, 1, 0, 0, 0, TimeSpan.Zero));
    }

    #endregion

    #region Multiple Occurrence Validation

    [Fact]
    public void FluentCron_EveryFiveMinutes_ShouldGenerateCorrectSequence()
    {
        // Arrange
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .EveryNMinutes(5)
            .Build();

        var cronExpr = new CronExpression(expression);
        var baseTime = new DateTimeOffset(2025, 1, 15, 10, 0, 0, TimeSpan.Zero);

        // Act - Get first 10 occurrences
        var occurrences = new List<DateTimeOffset>();
        var current = baseTime;
        for (int i = 0; i < 10; i++)
        {
            current = cronExpr.GetNextValidTimeAfter(current)!.Value;
            occurrences.Add(current);
        }

        // Assert - Each should be exactly 5 minutes apart
        occurrences.Should().HaveCount(10);
        for (int i = 1; i < occurrences.Count; i++)
        {
            var diff = occurrences[i] - occurrences[i - 1];
            diff.TotalMinutes.Should().Be(5, $"occurrence {i} should be 5 minutes after occurrence {i-1}");
        }
    }

    [Fact]
    public void FluentCron_BusinessHours_ShouldOnlyFireDuringWorkingHours()
    {
        // Arrange - Every 30 minutes, 9 AM to 5 PM UTC, Monday to Friday
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .EveryNMinutes(30)
            .HourRange(9, 17)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, 
                         DayOfWeek.Thursday, DayOfWeek.Friday)
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2025, 1, 13, 8, 0, 0, TimeSpan.Zero); // Monday morning

        // Act - Get first 20 occurrences
        var occurrences = new List<DateTimeOffset>();
        var current = baseTime;
        for (int i = 0; i < 20; i++)
        {
            current = cronExpr.GetNextValidTimeAfter(current)!.Value;
            occurrences.Add(current);
        }

        // Assert
        occurrences.Should().HaveCount(20);
        occurrences.Should().OnlyContain(dt => 
            dt.DayOfWeek != DayOfWeek.Saturday && 
            dt.DayOfWeek != DayOfWeek.Sunday,
            "should only fire on weekdays");
        occurrences.Should().OnlyContain(dt => 
            dt.Hour >= 9 && dt.Hour <= 17,
            "should only fire during business hours");
    }

    [Fact]
    public void FluentCron_Weekdays_ShouldSkipWeekends()
    {
        // Arrange - Every day at 9 AM UTC, Monday to Friday
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(9)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                         DayOfWeek.Thursday, DayOfWeek.Friday)
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2025, 1, 10, 0, 0, 0, TimeSpan.Zero); // Friday

        // Act - Get next 10 occurrences
        var occurrences = new List<DateTimeOffset>();
        var current = baseTime;
        for (int i = 0; i < 10; i++)
        {
            current = cronExpr.GetNextValidTimeAfter(current)!.Value;
            occurrences.Add(current);
        }

        // Assert - Should skip Jan 11-12 (Sat-Sun) and Jan 18-19 (Sat-Sun)
        occurrences.Should().HaveCount(10);
        occurrences.Should().NotContain(dt => dt.DayOfWeek == DayOfWeek.Saturday);
        occurrences.Should().NotContain(dt => dt.DayOfWeek == DayOfWeek.Sunday);
        occurrences.Should().OnlyContain(dt => dt.Hour == 9 && dt.Minute == 0);
    }

    #endregion

    #region Edge Case Scenarios

    [Fact]
    public void FluentCron_MonthlyOn31st_ShouldHandleFebruaryCorrectly()
    {
        // Arrange - 31st of every month at midnight UTC
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(31)
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2025, 1, 31, 0, 0, 1, TimeSpan.Zero); // Jan 31

        // Act - Get next occurrences
        var next1 = cronExpr.GetNextValidTimeAfter(baseTime);
        var next2 = cronExpr.GetNextValidTimeAfter(next1!.Value);

        // Assert - Should skip February (only 28 days), go to March 31, then May 31
        next1.Should().Be(new DateTimeOffset(2025, 3, 31, 0, 0, 0, TimeSpan.Zero));
        next2.Should().Be(new DateTimeOffset(2025, 5, 31, 0, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void FluentCron_LeapYear_February29_ShouldWorkCorrectly()
    {
        // Arrange - February 29th at midnight UTC (leap year only)
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(29)
            .InMonth(2)
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero); // 2024 is a leap year

        // Act
        var next1 = cronExpr.GetNextValidTimeAfter(baseTime);
        var next2 = cronExpr.GetNextValidTimeAfter(next1!.Value);

        // Assert - Should fire Feb 29, 2024, then skip to Feb 29, 2028 (next leap year)
        next1.Should().Be(new DateTimeOffset(2024, 2, 29, 0, 0, 0, TimeSpan.Zero));
        next2.Should().Be(new DateTimeOffset(2028, 2, 29, 0, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public void FluentCron_YearBoundary_ShouldTransitionCorrectly()
    {
        // Arrange - Every day at 11:59 PM UTC
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(59)
            .AtHour(23)
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2025, 12, 30, 0, 0, 0, TimeSpan.Zero);

        // Act
        var next1 = cronExpr.GetNextValidTimeAfter(baseTime);
        var next2 = cronExpr.GetNextValidTimeAfter(next1!.Value);
        var next3 = cronExpr.GetNextValidTimeAfter(next2!.Value);

        // Assert - Should transition from 2025 to 2026 correctly
        next1.Should().Be(new DateTimeOffset(2025, 12, 30, 23, 59, 0, TimeSpan.Zero));
        next2.Should().Be(new DateTimeOffset(2025, 12, 31, 23, 59, 0, TimeSpan.Zero));
        next3.Should().Be(new DateTimeOffset(2026, 1, 1, 23, 59, 0, TimeSpan.Zero));
    }

    [Fact]
    public void FluentCron_LastDayOfMonth_ShouldAdjustForDifferentMonthLengths()
    {
        // Arrange - Last day of every month at midnight UTC
        var expression = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(0)
            .OnLastDayOfMonth()
            .Build();

        var cronExpr = new CronExpression(expression);
        cronExpr.TimeZone = TimeZoneInfo.Utc; // Use UTC timezone
        
        var baseTime = new DateTimeOffset(2025, 1, 15, 0, 0, 0, TimeSpan.Zero);

        // Act
        var next1 = cronExpr.GetNextValidTimeAfter(baseTime);
        var next2 = cronExpr.GetNextValidTimeAfter(next1!.Value);
        var next3 = cronExpr.GetNextValidTimeAfter(next2!.Value);

        // Assert - Should handle Jan (31), Feb (28), Mar (31)
        next1!.Value.Day.Should().Be(31, "January has 31 days");
        next1!.Value.Month.Should().Be(1);
        
        next2!.Value.Day.Should().Be(28, "February 2025 has 28 days");
        next2!.Value.Month.Should().Be(2);
        
        next3!.Value.Day.Should().Be(31, "March has 31 days");
        next3!.Value.Month.Should().Be(3);
    }

    [Fact]
    public void FluentCron_EverySecond_ShouldMaintainPrecisionOverMultipleOccurrences()
    {
        // Arrange
        var expression = new CronBuilder(CronFormat.Quartz)
            .EverySecond()
            .Build();

        var cronExpr = new CronExpression(expression);
        var baseTime = new DateTimeOffset(2025, 1, 15, 10, 30, 45, TimeSpan.Zero);

        // Act - Get 60 occurrences (1 minute worth)
        var occurrences = new List<DateTimeOffset>();
        var current = baseTime;
        for (int i = 0; i < 60; i++)
        {
            current = cronExpr.GetNextValidTimeAfter(current)!.Value;
            occurrences.Add(current);
        }

        // Assert
        occurrences.Should().HaveCount(60);
        
        // Each should be exactly 1 second apart
        for (int i = 1; i < occurrences.Count; i++)
        {
            var diff = occurrences[i] - occurrences[i - 1];
            diff.TotalSeconds.Should().Be(1);
        }

        // Last occurrence should be exactly 60 seconds after base time
        var totalDiff = occurrences[59] - baseTime;
        totalDiff.TotalSeconds.Should().Be(60);
    }

    #endregion
}

/// <summary>
/// Simple test job for Quartz integration tests.
/// </summary>
public class TestJob : IJob
{
    public static int ExecutionCount = 0;
    
    public Task Execute(IJobExecutionContext context)
    {
        ExecutionCount++;
        return Task.CompletedTask;
    }
}


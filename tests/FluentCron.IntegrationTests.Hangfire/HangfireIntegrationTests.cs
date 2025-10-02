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
}


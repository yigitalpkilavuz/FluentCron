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
    public async Task FluentCron_QuartzExpression_ShouldBeValidInQuartzScheduler()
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
    public async Task FluentCron_QuartzExpression_ShouldCalculateNextFireTimeCorrectly(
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
    public async Task FluentCron_EveryNSeconds_ShouldWorkInQuartz()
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
    public async Task FluentCron_OnLastDayOfMonth_ShouldWorkInQuartz()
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
    public async Task FluentCron_OnNthWeekdayOfMonth_ShouldWorkInQuartz()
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
    public async Task FluentCron_OnNearestWeekday_ShouldWorkInQuartz()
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
    public async Task FluentCron_YearRange_ShouldWorkInQuartz()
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
    public async Task FluentCron_ComplexBusinessHoursPattern_ShouldWorkInQuartz()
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
    public async Task FluentCron_RangeWithStep_ShouldWorkInQuartz()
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


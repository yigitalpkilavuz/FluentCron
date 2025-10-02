using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for method chaining and complex combinations.
/// </summary>
public class CronBuilderChainingTests
{
    [Fact]
    public void ChainMultipleMethods_ShouldReturnSameInstance()
    {
        // Arrange
        var builder = new CronBuilder();

        // Act
        var result = builder
            .AtMinute(30)
            .AtHour(14);

        // Assert
        result.Should().BeSameAs(builder);
    }

    [Fact]
    public void ChainMultipleMethods_ShouldCombineAllFields()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(30)
            .AtHour(14)
            .OnDayOfMonth(15)
            .InMonth(6)
            .Build();

        // Assert
        result.Should().Be("30 14 15 6 *");
    }

    [Fact]
    public void ChainWithRanges_ShouldCombineCorrectly()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .MinuteRange(10, 20)
            .HourRange(9, 17)
            .MonthRange(6, 8)
            .Build();

        // Assert
        result.Should().Be("10-20 9-17 * 6-8 *");
    }

    [Fact]
    public void ChainWithIntervals_ShouldCombineCorrectly()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .EveryNMinutes(15)
            .EveryNHours(2)
            .Build();

        // Assert
        result.Should().Be("*/15 */2 * * *");
    }

    [Fact]
    public void ChainWithStepValues_ShouldCombineCorrectly()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .MinuteRangeWithStep(10, 40, 5)
            .HourRangeWithStep(9, 17, 2)
            .Build();

        // Assert
        result.Should().Be("10-40/5 9-17/2 * * *");
    }

    [Fact]
    public void ComplexQuartzExpression_ShouldChainCorrectly()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(30)
            .AtHour(14)
            .OnDayOfMonth(15)
            .InMonth(6)
            .InYear(2025)
            .Build();

        // Assert
        result.Should().Be("0 30 14 15 6 ? 2025");
    }

    [Fact]
    public void BusinessHoursPattern_ShouldChainCorrectly()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .EveryNMinutes(15)
            .HourRange(9, 17)
            .DayOfWeekRange(DayOfWeek.Monday, DayOfWeek.Friday)
            .Build();

        // Assert
        result.Should().Be("*/15 9-17 * * 1-5");
    }

    [Fact]
    public void MonthlyMaintenancePattern_ShouldChainCorrectly()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(3)
            .OnLastDayOfMonth()
            .Build();

        // Assert
        result.Should().Be("0 0 3 L * ? *");
    }

    [Fact]
    public void SecondTuesdayPattern_ShouldChainCorrectly()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(10)
            .OnNthWeekdayOfMonth(DayOfWeek.Tuesday, 2)
            .Build();

        // Assert
        result.Should().Be("0 0 10 ? * 3#2 *");
    }

    [Fact]
    public void MethodOverwriting_LastCallWins_Minute()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(5)
            .AtMinute(10)
            .AtMinute(15)
            .Build();

        // Assert
        result.Should().Be("15 * * * *");
    }

    [Fact]
    public void MethodOverwriting_LastCallWins_Hour()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtHour(9)
            .AtHour(14)
            .Build();

        // Assert
        result.Should().Be("* 14 * * *");
    }

    [Fact]
    public void MethodOverwriting_IntervalOverwritesSpecific()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(30)
            .EveryNMinutes(5)
            .Build();

        // Assert
        result.Should().Be("*/5 * * * *");
    }

    [Fact]
    public void MethodOverwriting_SpecificOverwritesInterval()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .EveryNMinutes(5)
            .AtMinute(30)
            .Build();

        // Assert
        result.Should().Be("30 * * * *");
    }

    [Fact]
    public void MethodOverwriting_RangeOverwritesSpecific()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(30)
            .MinuteRange(10, 20)
            .Build();

        // Assert
        result.Should().Be("10-20 * * * *");
    }

    [Fact]
    public void MethodOverwriting_StepValueOverwritesRange()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .MinuteRange(10, 20)
            .MinuteRangeWithStep(10, 40, 5)
            .Build();

        // Assert
        result.Should().Be("10-40/5 * * * *");
    }

    [Fact]
    public void LongChain_ShouldMaintainCorrectState()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(0)
            .AtHour(9)
            .OnDayOfMonth(1)
            .InMonth(1)
            .Build();

        // Assert
        result.Should().Be("0 9 1 1 *");
    }

    [Fact]
    public void LongChainWithQuartz_ShouldMaintainCorrectState()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(1)
            .InMonth(1)
            .InYear(2025)
            .Build();

        // Assert
        result.Should().Be("0 0 0 1 1 ? 2025");
    }

    [Fact]
    public void BuildMultipleTimes_ShouldProduceSameResult()
    {
        // Arrange
        var builder = new CronBuilder()
            .AtMinute(30)
            .AtHour(14);

        // Act
        var result1 = builder.Build();
        var result2 = builder.Build();

        // Assert
        result1.Should().Be(result2);
        result1.Should().Be("30 14 * * *");
    }

    [Fact]
    public void ModifyAfterBuild_ShouldAffectNextBuild()
    {
        // Arrange
        var builder = new CronBuilder()
            .AtMinute(30);

        var result1 = builder.Build();

        // Act
        builder.AtHour(14);
        var result2 = builder.Build();

        // Assert
        result1.Should().Be("30 * * * *");
        result2.Should().Be("30 14 * * *");
    }

    [Fact]
    public void EmptyChain_ShouldBuildDefault()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .Build();

        // Assert
        result.Should().Be("* * * * *");
    }

    [Fact]
    public void ComplexRealWorldExample_DailyBackup()
    {
        // Arrange & Act - Daily at 2 AM
        var result = new CronBuilder()
            .AtMinute(0)
            .AtHour(2)
            .Build();

        // Assert
        result.Should().Be("0 2 * * *");
    }

    [Fact]
    public void ComplexRealWorldExample_WeeklyReport()
    {
        // Arrange & Act - Every Monday at 9 AM
        var result = new CronBuilder()
            .AtMinute(0)
            .AtHour(9)
            .OnDayOfWeek(DayOfWeek.Monday)
            .Build();

        // Assert
        result.Should().Be("0 9 * * 1");
    }

    [Fact]
    public void ComplexRealWorldExample_MonthlyInvoice()
    {
        // Arrange & Act - First day of month at midnight
        var result = new CronBuilder()
            .AtMinute(0)
            .AtHour(0)
            .OnDayOfMonth(1)
            .Build();

        // Assert
        result.Should().Be("0 0 1 * *");
    }

    [Fact]
    public void ComplexRealWorldExample_QuarterlyReport()
    {
        // Arrange & Act - First day of Jan, Apr, Jul, Oct at 8 AM
        var result = new CronBuilder()
            .AtMinute(0)
            .AtHour(8)
            .OnDayOfMonth(1)
            .InMonth(1, 4, 7, 10)
            .Build();

        // Assert
        result.Should().Be("0 8 1 1,4,7,10 *");
    }
}

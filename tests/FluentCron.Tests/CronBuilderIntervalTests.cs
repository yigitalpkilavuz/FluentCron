using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for interval methods (EveryNMinutes, EveryNHours, EveryNDays, EveryNSeconds).
/// </summary>
public class CronBuilderIntervalTests
{
    [Theory]
    [InlineData(1, "*/1 * * * *")]
    [InlineData(5, "*/5 * * * *")]
    [InlineData(15, "*/15 * * * *")]
    [InlineData(30, "*/30 * * * *")]
    [InlineData(59, "*/59 * * * *")]
    public void EveryNMinutes_ShouldGenerateCorrectExpression(int interval, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNMinutes(interval).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, "* */1 * * *")]
    [InlineData(2, "* */2 * * *")]
    [InlineData(6, "* */6 * * *")]
    [InlineData(12, "* */12 * * *")]
    [InlineData(23, "* */23 * * *")]
    public void EveryNHours_ShouldGenerateCorrectExpression(int interval, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNHours(interval).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, "* * */1 * *")]
    [InlineData(2, "* * */2 * *")]
    [InlineData(7, "* * */7 * *")]
    [InlineData(15, "* * */15 * *")]
    [InlineData(31, "* * */31 * *")]
    public void EveryNDays_ShouldGenerateCorrectExpression(int interval, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNDays(interval).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void EveryNDays_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNDays(5).Build();

        // Assert - Unix format converts ? to *
        result.Should().Be("* * */5 * *");
    }

    [Theory]
    [InlineData(1, "*/1 * * * * ? *")]
    [InlineData(5, "*/5 * * * * ? *")]
    [InlineData(10, "*/10 * * * * ? *")]
    [InlineData(30, "*/30 * * * * ? *")]
    [InlineData(59, "*/59 * * * * ? *")]
    public void EveryNSeconds_Quartz_ShouldGenerateCorrectExpression(int interval, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).EveryNSeconds(interval).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void EveryMinute_ShouldGenerateWildcardExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryMinute().Build();

        // Assert
        result.Should().Be("* * * * *");
    }

    [Fact]
    public void EveryHour_ShouldGenerateWildcardExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryHour().Build();

        // Assert
        result.Should().Be("* * * * *");
    }

    [Fact]
    public void EveryDay_ShouldGenerateWildcardExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryDay().Build();

        // Assert
        result.Should().Be("* * * * *");
    }

    [Fact]
    public void EveryMonth_ShouldGenerateWildcardExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryMonth().Build();

        // Assert
        result.Should().Be("* * * * *");
    }

    [Fact]
    public void EveryDayOfWeek_ShouldGenerateWildcardExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryDayOfWeek().Build();

        // Assert - Unix format with wildcard for day of week
        result.Should().Be("* * * * *");
    }

    [Fact]
    public void EverySecond_Quartz_ShouldGenerateWildcardExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).EverySecond().Build();

        // Assert
        result.Should().Be("* * * * * ? *");
    }

    [Fact]
    public void CombineIntervalWithSpecificTime_ShouldOverwritePreviousValue()
    {
        // Arrange & Act - later call should win
        var result = new CronBuilder()
            .EveryNMinutes(5)
            .AtMinute(30)
            .Build();

        // Assert
        result.Should().Be("30 * * * *");
    }

    [Fact]
    public void CombineSpecificTimeWithInterval_ShouldOverwritePreviousValue()
    {
        // Arrange & Act - later call should win
        var result = new CronBuilder()
            .AtMinute(30)
            .EveryNMinutes(5)
            .Build();

        // Assert
        result.Should().Be("*/5 * * * *");
    }

    [Fact]
    public void MultipleIntervals_ShouldWorkTogether()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .EveryNMinutes(15)
            .EveryNHours(2)
            .Build();

        // Assert
        result.Should().Be("*/15 */2 * * *");
    }
}

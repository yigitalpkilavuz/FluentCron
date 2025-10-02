using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for predefined pattern shortcuts.
/// </summary>
public class CronPredefinedPatternsTests
{
    [Theory]
    [InlineData(CronFormat.Unix, "* * * * *")]
    [InlineData(CronFormat.Quartz, "* * * * * ? *")]
    public void EveryMinute_ShouldGenerateCorrectExpression(CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.EveryMinute(format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(CronFormat.Unix, "0 * * * *")]
    [InlineData(CronFormat.Quartz, "* 0 * * * ? *")]
    public void Hourly_ShouldGenerateCorrectExpression(CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Hourly(format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(CronFormat.Unix, "0 0 * * *")]
    [InlineData(CronFormat.Quartz, "* 0 0 * * ? *")]
    public void Daily_ShouldGenerateCorrectExpression(CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Daily(format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(9, 0, CronFormat.Unix, "0 9 * * *")]
    [InlineData(14, 30, CronFormat.Unix, "30 14 * * *")]
    [InlineData(23, 59, CronFormat.Unix, "59 23 * * *")]
    public void DailyAt_Unix_ShouldGenerateCorrectExpression(int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.DailyAt(hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(9, 0, CronFormat.Quartz, "* 0 9 * * ? *")]
    [InlineData(14, 30, CronFormat.Quartz, "* 30 14 * * ? *")]
    public void DailyAt_Quartz_ShouldGenerateCorrectExpression(int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.DailyAt(hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(CronFormat.Unix, "0 0 * * 0")]
    [InlineData(CronFormat.Quartz, "* 0 0 ? * 1 *")]
    public void Weekly_ShouldGenerateCorrectExpression(CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Weekly(format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, 9, 0, CronFormat.Unix, "0 9 * * 1")]
    [InlineData(DayOfWeek.Friday, 17, 0, CronFormat.Unix, "0 17 * * 5")]
    [InlineData(DayOfWeek.Saturday, 10, 30, CronFormat.Unix, "30 10 * * 6")]
    public void WeeklyOn_Unix_ShouldGenerateCorrectExpression(DayOfWeek day, int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.WeeklyOn(day, hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, 9, 0, CronFormat.Quartz, "* 0 9 ? * 2 *")]
    [InlineData(DayOfWeek.Friday, 17, 0, CronFormat.Quartz, "* 0 17 ? * 6 *")]
    public void WeeklyOn_Quartz_ShouldGenerateCorrectExpression(DayOfWeek day, int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.WeeklyOn(day, hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(CronFormat.Unix, "0 0 1 * *")]
    [InlineData(CronFormat.Quartz, "* 0 0 1 * ? *")]
    public void Monthly_ShouldGenerateCorrectExpression(CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Monthly(format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, 0, 0, CronFormat.Unix, "0 0 1 * *")]
    [InlineData(15, 9, 0, CronFormat.Unix, "0 9 15 * *")]
    [InlineData(31, 23, 59, CronFormat.Unix, "59 23 31 * *")]
    public void MonthlyOn_Unix_ShouldGenerateCorrectExpression(int day, int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.MonthlyOn(day, hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, 0, 0, CronFormat.Quartz, "* 0 0 1 * ? *")]
    [InlineData(15, 9, 0, CronFormat.Quartz, "* 0 9 15 * ? *")]
    public void MonthlyOn_Quartz_ShouldGenerateCorrectExpression(int day, int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.MonthlyOn(day, hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(CronFormat.Unix, "0 0 1 1 *")]
    [InlineData(CronFormat.Quartz, "* 0 0 1 1 ? *")]
    public void Yearly_ShouldGenerateCorrectExpression(CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Yearly(format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(9, 0, CronFormat.Unix, "0 9 * * 1,2,3,4,5")]
    [InlineData(8, 30, CronFormat.Unix, "30 8 * * 1,2,3,4,5")]
    public void Weekdays_Unix_ShouldGenerateCorrectExpression(int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Weekdays(hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(9, 0, CronFormat.Quartz, "* 0 9 ? * 2,3,4,5,6 *")]
    [InlineData(8, 30, CronFormat.Quartz, "* 30 8 ? * 2,3,4,5,6 *")]
    public void Weekdays_Quartz_ShouldGenerateCorrectExpression(int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Weekdays(hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(10, 0, CronFormat.Unix, "0 10 * * 0,6")]
    [InlineData(11, 30, CronFormat.Unix, "30 11 * * 0,6")]
    public void Weekends_Unix_ShouldGenerateCorrectExpression(int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Weekends(hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(10, 0, CronFormat.Quartz, "* 0 10 ? * 1,7 *")]
    [InlineData(11, 30, CronFormat.Quartz, "* 30 11 ? * 1,7 *")]
    public void Weekends_Quartz_ShouldGenerateCorrectExpression(int hour, int minute, CronFormat format, string expected)
    {
        // Arrange & Act
        var result = Cron.Weekends(hour, minute, format);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void DefaultFormat_ShouldBeUnix()
    {
        // Arrange & Act
        var result = Cron.Daily();

        // Assert
        result.Should().Be("0 0 * * *");
    }
}

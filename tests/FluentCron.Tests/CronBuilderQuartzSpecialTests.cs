using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for Quartz special characters (L, W, LW, #).
/// </summary>
public class CronBuilderQuartzSpecialTests
{
    [Fact]
    public void OnLastDayOfMonth_ShouldGenerateLCharacter()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).OnLastDayOfMonth().Build();

        // Assert
        result.Should().Be("* * * L * ? *");
    }

    [Fact]
    public void OnLastDayOfMonth_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnLastDayOfMonth()
            .Build();

        // Assert
        result.Should().Contain("?");
        result.Should().Match("* * * L * ? *");
    }

    [Theory]
    [InlineData(1, "* * * 1W * ? *")]
    [InlineData(15, "* * * 15W * ? *")]
    [InlineData(31, "* * * 31W * ? *")]
    public void OnNearestWeekday_ShouldGenerateWCharacter(int day, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).OnNearestWeekday(day).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void OnNearestWeekday_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnNearestWeekday(15)
            .Build();

        // Assert
        result.Should().Contain("?");
    }

    [Fact]
    public void OnLastWeekday_ShouldGenerateLWCharacters()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).OnLastWeekday().Build();

        // Assert
        result.Should().Be("* * * LW * ? *");
    }

    [Fact]
    public void OnLastWeekday_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnLastWeekday()
            .Build();

        // Assert
        result.Should().Contain("?");
    }

    [Theory]
    [InlineData(DayOfWeek.Sunday, "* * * ? * 1L *")]
    [InlineData(DayOfWeek.Monday, "* * * ? * 2L *")]
    [InlineData(DayOfWeek.Friday, "* * * ? * 6L *")]
    [InlineData(DayOfWeek.Saturday, "* * * ? * 7L *")]
    public void OnLastWeekdayOfMonth_ShouldGenerateDayLCharacter(DayOfWeek day, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).OnLastWeekdayOfMonth(day).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void OnLastWeekdayOfMonth_ShouldSetDayOfMonthToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnLastWeekdayOfMonth(DayOfWeek.Friday)
            .Build();

        // Assert
        result.Should().Contain("?");
    }

    [Theory]
    [InlineData(DayOfWeek.Sunday, 1, "* * * ? * 1#1 *")]
    [InlineData(DayOfWeek.Monday, 1, "* * * ? * 2#1 *")]
    [InlineData(DayOfWeek.Tuesday, 2, "* * * ? * 3#2 *")]
    [InlineData(DayOfWeek.Wednesday, 3, "* * * ? * 4#3 *")]
    [InlineData(DayOfWeek.Thursday, 4, "* * * ? * 5#4 *")]
    [InlineData(DayOfWeek.Friday, 5, "* * * ? * 6#5 *")]
    [InlineData(DayOfWeek.Saturday, 2, "* * * ? * 7#2 *")]
    public void OnNthWeekdayOfMonth_ShouldGenerateHashCharacter(DayOfWeek day, int occurrence, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).OnNthWeekdayOfMonth(day, occurrence).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void OnNthWeekdayOfMonth_ShouldSetDayOfMonthToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnNthWeekdayOfMonth(DayOfWeek.Tuesday, 2)
            .Build();

        // Assert
        result.Should().Contain("?");
    }

    [Fact]
    public void LastDayOfMonth_CombinedWithTime_ShouldGenerateCorrectExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(23)
            .OnLastDayOfMonth()
            .Build();

        // Assert
        result.Should().Be("0 0 23 L * ? *");
    }

    [Fact]
    public void NearestWeekday_CombinedWithTime_ShouldGenerateCorrectExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(9)
            .OnNearestWeekday(15)
            .Build();

        // Assert
        result.Should().Be("0 0 9 15W * ? *");
    }

    [Fact]
    public void SecondTuesday_CombinedWithTime_ShouldGenerateCorrectExpression()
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
    public void LastFriday_CombinedWithTime_ShouldGenerateCorrectExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(18)
            .OnLastWeekdayOfMonth(DayOfWeek.Friday)
            .Build();

        // Assert
        result.Should().Be("0 0 18 ? * 6L *");
    }

    [Fact]
    public void LastWeekdayOfMonth_CombinedWithTime_ShouldGenerateCorrectExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(17)
            .OnLastWeekday()
            .Build();

        // Assert
        result.Should().Be("0 0 17 LW * ? *");
    }
}

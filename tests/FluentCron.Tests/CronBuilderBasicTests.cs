using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for basic time specifications (AtMinute, AtHour, AtSecond, OnDayOfMonth, InMonth, OnDayOfWeek, InYear).
/// </summary>
public class CronBuilderBasicTests
{
    [Theory]
    [InlineData(0, "0 * * * *")]
    [InlineData(30, "30 * * * *")]
    [InlineData(59, "59 * * * *")]
    public void AtMinute_SingleValue_ShouldGenerateCorrectExpression(int minute, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().AtMinute(minute).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void AtMinute_MultipleValues_ShouldGenerateCommaSeparatedExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().AtMinute(0, 15, 30, 45).Build();

        // Assert
        result.Should().Be("0,15,30,45 * * * *");
    }

    [Theory]
    [InlineData(0, "* 0 * * *")]
    [InlineData(12, "* 12 * * *")]
    [InlineData(23, "* 23 * * *")]
    public void AtHour_SingleValue_ShouldGenerateCorrectExpression(int hour, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().AtHour(hour).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void AtHour_MultipleValues_ShouldGenerateCommaSeparatedExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().AtHour(9, 12, 17).Build();

        // Assert
        result.Should().Be("* 9,12,17 * * *");
    }

    [Theory]
    [InlineData(1, "* * 1 * *")]
    [InlineData(15, "* * 15 * *")]
    [InlineData(31, "* * 31 * *")]
    public void OnDayOfMonth_SingleValue_ShouldGenerateCorrectExpression(int day, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().OnDayOfMonth(day).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void OnDayOfMonth_MultipleValues_ShouldGenerateCommaSeparatedExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().OnDayOfMonth(1, 15, 30).Build();

        // Assert
        result.Should().Be("* * 1,15,30 * *");
    }

    [Fact]
    public void OnDayOfMonth_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder().OnDayOfMonth(1).Build();

        // Assert - Unix format converts ? to *
        result.Should().Be("* * 1 * *");
    }

    [Theory]
    [InlineData(1, "* * * 1 *")]
    [InlineData(6, "* * * 6 *")]
    [InlineData(12, "* * * 12 *")]
    public void InMonth_SingleValue_ShouldGenerateCorrectExpression(int month, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().InMonth(month).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void InMonth_MultipleValues_ShouldGenerateCommaSeparatedExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().InMonth(1, 6, 12).Build();

        // Assert
        result.Should().Be("* * * 1,6,12 *");
    }

    [Theory]
    [InlineData(DayOfWeek.Sunday, "* * * * 0")]
    [InlineData(DayOfWeek.Monday, "* * * * 1")]
    [InlineData(DayOfWeek.Saturday, "* * * * 6")]
    public void OnDayOfWeek_SingleValue_Unix_ShouldGenerateCorrectExpression(DayOfWeek day, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix).OnDayOfWeek(day).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void OnDayOfWeek_MultipleValues_Unix_ShouldGenerateCommaSeparatedExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday)
            .Build();

        // Assert
        result.Should().Be("* * * * 1,3,5");
    }

    [Theory]
    [InlineData(DayOfWeek.Sunday, "* * * ? * 1 *")]
    [InlineData(DayOfWeek.Monday, "* * * ? * 2 *")]
    [InlineData(DayOfWeek.Saturday, "* * * ? * 7 *")]
    public void OnDayOfWeek_SingleValue_Quartz_ShouldGenerateCorrectExpression(DayOfWeek day, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).OnDayOfWeek(day).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void OnDayOfWeek_ShouldSetDayOfMonthToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder().OnDayOfWeek(DayOfWeek.Monday).Build();

        // Assert
        result.Should().Be("* * * * 1");
    }

    [Theory]
    [InlineData(0, "0 * * * * ? *")]
    [InlineData(30, "30 * * * * ? *")]
    [InlineData(59, "59 * * * * ? *")]
    public void AtSecond_Quartz_SingleValue_ShouldGenerateCorrectExpression(int second, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).AtSecond(second).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void AtSecond_Quartz_MultipleValues_ShouldGenerateCommaSeparatedExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).AtSecond(0, 15, 30, 45).Build();

        // Assert
        result.Should().Be("0,15,30,45 * * * * ? *");
    }

    [Theory]
    [InlineData(2025, "* * * * * ? 2025")]
    [InlineData(2030, "* * * * * ? 2030")]
    public void InYear_Quartz_SingleValue_ShouldGenerateCorrectExpression(int year, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).InYear(year).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void InYear_Quartz_MultipleValues_ShouldGenerateCommaSeparatedExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).InYear(2025, 2026, 2030).Build();

        // Assert
        result.Should().Be("* * * * * ? 2025,2026,2030");
    }

    [Fact]
    public void DefaultBuilder_ShouldGenerateEveryMinuteExpression()
    {
        // Arrange & Act
        var result = new CronBuilder().Build();

        // Assert
        result.Should().Be("* * * * *");
    }

    [Fact]
    public void DefaultBuilder_Quartz_ShouldGenerateEverySecondExpression()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).Build();

        // Assert
        result.Should().Be("* * * * * ? *");
    }

    [Fact]
    public void ComplexExpression_Unix_ShouldCombineMultipleFields()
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
    public void ComplexExpression_Quartz_ShouldCombineMultipleFields()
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
}

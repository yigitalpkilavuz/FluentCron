using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for range methods (SecondRange, MinuteRange, HourRange, DayRange, MonthRange, YearRange, DayOfWeekRange).
/// </summary>
public class CronBuilderRangeTests
{
    [Theory]
    [InlineData(0, 30, "0-30 * * * *")]
    [InlineData(10, 20, "10-20 * * * *")]
    [InlineData(15, 45, "15-45 * * * *")]
    public void MinuteRange_ShouldGenerateCorrectExpression(int start, int end, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().MinuteRange(start, end).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(9, 17, "* 9-17 * * *")]
    [InlineData(0, 12, "* 0-12 * * *")]
    [InlineData(13, 23, "* 13-23 * * *")]
    public void HourRange_ShouldGenerateCorrectExpression(int start, int end, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().HourRange(start, end).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(1, 15, "* * 1-15 * *")]
    [InlineData(10, 20, "* * 10-20 * *")]
    [InlineData(15, 31, "* * 15-31 * *")]
    public void DayRange_ShouldGenerateCorrectExpression(int start, int end, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().DayRange(start, end).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void DayRange_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder().DayRange(1, 15).Build();

        // Assert
        result.Should().Be("* * 1-15 * *");
    }

    [Theory]
    [InlineData(1, 6, "* * * 1-6 *")]
    [InlineData(6, 8, "* * * 6-8 *")]
    [InlineData(3, 9, "* * * 3-9 *")]
    public void MonthRange_ShouldGenerateCorrectExpression(int start, int end, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().MonthRange(start, end).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(0, 30, "0-30 * * * * ? *")]
    [InlineData(10, 45, "10-45 * * * * ? *")]
    [InlineData(0, 59, "0-59 * * * * ? *")]
    public void SecondRange_Quartz_ShouldGenerateCorrectExpression(int start, int end, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).SecondRange(start, end).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(2025, 2030, "* * * * * ? 2025-2030")]
    [InlineData(2020, 2025, "* * * * * ? 2020-2025")]
    [InlineData(1970, 2099, "* * * * * ? 1970-2099")]
    public void YearRange_Quartz_ShouldGenerateCorrectExpression(int start, int end, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).YearRange(start, end).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, DayOfWeek.Friday, "* * * * 1-5")]
    [InlineData(DayOfWeek.Sunday, DayOfWeek.Wednesday, "* * * * 0-3")]
    [InlineData(DayOfWeek.Thursday, DayOfWeek.Saturday, "* * * * 4-6")]
    public void DayOfWeekRange_Unix_ShouldGenerateCorrectExpression(DayOfWeek start, DayOfWeek end, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix).DayOfWeekRange(start, end).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(DayOfWeek.Monday, DayOfWeek.Friday, "* * * ? * 2-6 *")]
    [InlineData(DayOfWeek.Sunday, DayOfWeek.Wednesday, "* * * ? * 1-4 *")]
    public void DayOfWeekRange_Quartz_ShouldGenerateCorrectExpression(DayOfWeek start, DayOfWeek end, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).DayOfWeekRange(start, end).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void DayOfWeekRange_ShouldSetDayOfMonthToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder().DayOfWeekRange(DayOfWeek.Monday, DayOfWeek.Friday).Build();

        // Assert
        result.Should().Be("* * * * 1-5");
    }

    [Fact]
    public void CombineMultipleRanges_ShouldWorkTogether()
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
    public void CombineRangeWithSpecificValue_LastCallWins()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .MinuteRange(10, 20)
            .AtMinute(30)
            .Build();

        // Assert
        result.Should().Be("30 * * * *");
    }

    [Fact]
    public void BusinessHoursExample_ShouldUseHourRange()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(0)
            .HourRange(9, 17)
            .Build();

        // Assert
        result.Should().Be("0 9-17 * * *");
    }
}

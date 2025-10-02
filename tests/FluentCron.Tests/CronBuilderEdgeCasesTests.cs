using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for edge cases and boundary values.
/// </summary>
public class CronBuilderEdgeCasesTests
{
    #region Boundary Values

    [Fact]
    public void AtMinute_BoundaryValue0_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().AtMinute(0).Build();

        // Assert
        result.Should().Be("0 * * * *");
    }

    [Fact]
    public void AtMinute_BoundaryValue59_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().AtMinute(59).Build();

        // Assert
        result.Should().Be("59 * * * *");
    }

    [Fact]
    public void AtHour_BoundaryValue0_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().AtHour(0).Build();

        // Assert
        result.Should().Be("* 0 * * *");
    }

    [Fact]
    public void AtHour_BoundaryValue23_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().AtHour(23).Build();

        // Assert
        result.Should().Be("* 23 * * *");
    }

    [Fact]
    public void OnDayOfMonth_BoundaryValue1_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().OnDayOfMonth(1).Build();

        // Assert
        result.Should().Be("* * 1 * *");
    }

    [Fact]
    public void OnDayOfMonth_BoundaryValue31_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().OnDayOfMonth(31).Build();

        // Assert
        result.Should().Be("* * 31 * *");
    }

    [Fact]
    public void InMonth_BoundaryValue1_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().InMonth(1).Build();

        // Assert
        result.Should().Be("* * * 1 *");
    }

    [Fact]
    public void InMonth_BoundaryValue12_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().InMonth(12).Build();

        // Assert
        result.Should().Be("* * * 12 *");
    }

    [Fact]
    public void AtSecond_Quartz_BoundaryValue0_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).AtSecond(0).Build();

        // Assert
        result.Should().Be("0 * * * * ? *");
    }

    [Fact]
    public void AtSecond_Quartz_BoundaryValue59_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).AtSecond(59).Build();

        // Assert
        result.Should().Be("59 * * * * ? *");
    }

    [Fact]
    public void InYear_Quartz_BoundaryValue1970_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).InYear(1970).Build();

        // Assert
        result.Should().Be("* * * * * ? 1970");
    }

    [Fact]
    public void InYear_Quartz_BoundaryValue2099_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).InYear(2099).Build();

        // Assert
        result.Should().Be("* * * * * ? 2099");
    }

    #endregion

    #region Interval Edge Cases

    [Fact]
    public void EveryNMinutes_MinValue1_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNMinutes(1).Build();

        // Assert
        result.Should().Be("*/1 * * * *");
    }

    [Fact]
    public void EveryNMinutes_MaxValue59_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNMinutes(59).Build();

        // Assert
        result.Should().Be("*/59 * * * *");
    }

    [Fact]
    public void EveryNHours_MinValue1_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNHours(1).Build();

        // Assert
        result.Should().Be("* */1 * * *");
    }

    [Fact]
    public void EveryNHours_MaxValue23_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNHours(23).Build();

        // Assert
        result.Should().Be("* */23 * * *");
    }

    [Fact]
    public void EveryNDays_MinValue1_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNDays(1).Build();

        // Assert
        result.Should().Be("* * */1 * *");
    }

    [Fact]
    public void EveryNDays_MaxValue31_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().EveryNDays(31).Build();

        // Assert
        result.Should().Be("* * */31 * *");
    }

    [Fact]
    public void EveryNSeconds_Quartz_MinValue1_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).EveryNSeconds(1).Build();

        // Assert
        result.Should().Be("*/1 * * * * ? *");
    }

    [Fact]
    public void EveryNSeconds_Quartz_MaxValue59_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).EveryNSeconds(59).Build();

        // Assert
        result.Should().Be("*/59 * * * * ? *");
    }

    #endregion

    #region Range Edge Cases

    [Fact]
    public void MinuteRange_FullRange_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().MinuteRange(0, 59).Build();

        // Assert
        result.Should().Be("0-59 * * * *");
    }

    [Fact]
    public void HourRange_FullRange_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().HourRange(0, 23).Build();

        // Assert
        result.Should().Be("* 0-23 * * *");
    }

    [Fact]
    public void DayRange_FullRange_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().DayRange(1, 31).Build();

        // Assert
        result.Should().Be("* * 1-31 * *");
    }

    [Fact]
    public void MonthRange_FullRange_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().MonthRange(1, 12).Build();

        // Assert
        result.Should().Be("* * * 1-12 *");
    }

    [Fact]
    public void YearRange_Quartz_FullRange_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).YearRange(1970, 2099).Build();

        // Assert
        result.Should().Be("* * * * * ? 1970-2099");
    }

    [Fact]
    public void MinuteRange_MinimalRange_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder().MinuteRange(0, 1).Build();

        // Assert
        result.Should().Be("0-1 * * * *");
    }

    #endregion

    #region Day of Week Edge Cases

    [Fact]
    public void OnDayOfWeek_AllDaysUnix_ShouldGenerateCommaSeparatedList()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix)
            .OnDayOfWeek(
                DayOfWeek.Sunday,
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday,
                DayOfWeek.Saturday)
            .Build();

        // Assert
        result.Should().Be("* * * * 0,1,2,3,4,5,6");
    }

    [Fact]
    public void OnDayOfWeek_AllDaysQuartz_ShouldGenerateCommaSeparatedList()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnDayOfWeek(
                DayOfWeek.Sunday,
                DayOfWeek.Monday,
                DayOfWeek.Tuesday,
                DayOfWeek.Wednesday,
                DayOfWeek.Thursday,
                DayOfWeek.Friday,
                DayOfWeek.Saturday)
            .Build();

        // Assert
        result.Should().Be("* * * ? * 1,2,3,4,5,6,7 *");
    }

    [Fact]
    public void DayOfWeekRange_FullWeekUnix_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix)
            .DayOfWeekRange(DayOfWeek.Sunday, DayOfWeek.Saturday)
            .Build();

        // Assert
        result.Should().Be("* * * * 0-6");
    }

    #endregion

    #region Multiple Values Edge Cases

    [Fact]
    public void AtMinute_ManyValues_ShouldGenerateCommaSeparatedList()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(0, 5, 10, 15, 20, 25, 30, 35, 40, 45, 50, 55)
            .Build();

        // Assert
        result.Should().Be("0,5,10,15,20,25,30,35,40,45,50,55 * * * *");
    }

    [Fact]
    public void AtHour_ManyValues_ShouldGenerateCommaSeparatedList()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtHour(0, 6, 12, 18)
            .Build();

        // Assert
        result.Should().Be("* 0,6,12,18 * * *");
    }

    [Fact]
    public void AtMinute_DuplicateValues_ShouldSort()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(30, 15, 45, 0, 15) // 15 is duplicate
            .Build();

        // Assert
        result.Should().Contain("0");
        result.Should().Contain("15");
        result.Should().Contain("30");
        result.Should().Contain("45");
    }

    [Fact]
    public void AtMinute_UnorderedValues_ShouldBeSorted()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(45, 0, 30, 15)
            .Build();

        // Assert
        result.Should().Be("0,15,30,45 * * * *");
    }

    #endregion

    #region Nth Occurrence Edge Cases

    [Fact]
    public void OnNthWeekdayOfMonth_FirstOccurrence_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnNthWeekdayOfMonth(DayOfWeek.Monday, 1)
            .Build();

        // Assert
        result.Should().Be("* * * ? * 2#1 *");
    }

    [Fact]
    public void OnNthWeekdayOfMonth_FifthOccurrence_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnNthWeekdayOfMonth(DayOfWeek.Monday, 5)
            .Build();

        // Assert
        result.Should().Be("* * * ? * 2#5 *");
    }

    #endregion

    #region Step Value Edge Cases

    [Fact]
    public void MinuteRangeWithStep_Step1_ShouldNotSimplify()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .MinuteRangeWithStep(0, 59, 1)
            .Build();

        // Assert
        result.Should().Be("0-59/1 * * * *");
    }

    [Fact]
    public void HourRangeWithStep_LargeStep_ShouldSucceed()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .HourRangeWithStep(0, 23, 23)
            .Build();

        // Assert
        result.Should().Be("* 0-23/23 * * *");
    }

    #endregion
}

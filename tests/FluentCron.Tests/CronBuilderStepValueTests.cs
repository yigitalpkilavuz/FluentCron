using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for step value methods (range with step).
/// </summary>
public class CronBuilderStepValueTests
{
    [Theory]
    [InlineData(10, 40, 5, "10-40/5 * * * *")]
    [InlineData(0, 30, 10, "0-30/10 * * * *")]
    [InlineData(15, 45, 15, "15-45/15 * * * *")]
    public void MinuteRangeWithStep_ShouldGenerateCorrectExpression(int start, int end, int step, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().MinuteRangeWithStep(start, end, step).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(9, 17, 2, "* 9-17/2 * * *")]
    [InlineData(0, 23, 3, "* 0-23/3 * * *")]
    [InlineData(8, 20, 4, "* 8-20/4 * * *")]
    public void HourRangeWithStep_ShouldGenerateCorrectExpression(int start, int end, int step, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder().HourRangeWithStep(start, end, step).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Theory]
    [InlineData(0, 30, 5, "0-30/5 * * * * ? *")]
    [InlineData(10, 50, 10, "10-50/10 * * * * ? *")]
    [InlineData(0, 59, 15, "0-59/15 * * * * ? *")]
    public void SecondRangeWithStep_Quartz_ShouldGenerateCorrectExpression(int start, int end, int step, string expected)
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).SecondRangeWithStep(start, end, step).Build();

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void MinuteRangeWithStep_Step1_ShouldBeValid()
    {
        // Arrange & Act
        var result = new CronBuilder().MinuteRangeWithStep(10, 20, 1).Build();

        // Assert
        result.Should().Be("10-20/1 * * * *");
    }

    [Fact]
    public void HourRangeWithStep_LargeStep_ShouldBeValid()
    {
        // Arrange & Act
        var result = new CronBuilder().HourRangeWithStep(0, 23, 23).Build();

        // Assert
        result.Should().Be("* 0-23/23 * * *");
    }

    [Fact]
    public void BusinessHoursEvery2Hours_ShouldUseHourRangeWithStep()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(0)
            .HourRangeWithStep(9, 17, 2)
            .Build();

        // Assert
        result.Should().Be("0 9-17/2 * * *");
    }

    [Fact]
    public void Every5MinutesInFirstHalfHour_ShouldUseMinuteRangeWithStep()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .MinuteRangeWithStep(0, 30, 5)
            .Build();

        // Assert
        result.Should().Be("0-30/5 * * * *");
    }

    [Fact]
    public void CombineStepValueWithOtherFields_ShouldWorkTogether()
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
    public void StepValue_OverwritesPreviousValue()
    {
        // Arrange & Act
        var result = new CronBuilder()
            .AtMinute(30)
            .MinuteRangeWithStep(10, 40, 5)
            .Build();

        // Assert
        result.Should().Be("10-40/5 * * * *");
    }

    [Fact]
    public void QuartzSecondRangeWithStep_CombinedWithOtherFields()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .SecondRangeWithStep(0, 30, 5)
            .AtMinute(0)
            .AtHour(9)
            .Build();

        // Assert
        result.Should().Be("0-30/5 0 9 * * ? *");
    }
}

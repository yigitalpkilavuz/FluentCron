using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for input validation and error handling.
/// </summary>
public class CronBuilderValidationTests
{
    #region Minute Validation

    [Theory]
    [InlineData(-1)]
    [InlineData(60)]
    [InlineData(100)]
    public void AtMinute_InvalidValue_ShouldThrowArgumentOutOfRangeException(int minute)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.AtMinute(minute))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("minutes");
    }

    [Fact]
    public void AtMinute_EmptyArray_ShouldThrowArgumentException()
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.AtMinute())
            .Should().Throw<ArgumentException>();
    }

    #endregion

    #region Hour Validation

    [Theory]
    [InlineData(-1)]
    [InlineData(24)]
    [InlineData(25)]
    public void AtHour_InvalidValue_ShouldThrowArgumentOutOfRangeException(int hour)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.AtHour(hour))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("hours");
    }

    #endregion

    #region Day of Month Validation

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(32)]
    [InlineData(40)]
    public void OnDayOfMonth_InvalidValue_ShouldThrowArgumentOutOfRangeException(int day)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.OnDayOfMonth(day))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("days");
    }

    #endregion

    #region Month Validation

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(13)]
    [InlineData(20)]
    public void InMonth_InvalidValue_ShouldThrowArgumentOutOfRangeException(int month)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.InMonth(month))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("months");
    }

    #endregion

    #region Second Validation (Quartz)

    [Theory]
    [InlineData(-1)]
    [InlineData(60)]
    [InlineData(100)]
    public void AtSecond_Quartz_InvalidValue_ShouldThrowArgumentOutOfRangeException(int second)
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Quartz);

        // Act & Assert
        builder.Invoking(b => b.AtSecond(second))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("seconds");
    }

    #endregion

    #region Year Validation (Quartz)

    [Theory]
    [InlineData(1969)]
    [InlineData(2100)]
    [InlineData(1900)]
    public void InYear_Quartz_InvalidValue_ShouldThrowArgumentOutOfRangeException(int year)
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Quartz);

        // Act & Assert
        builder.Invoking(b => b.InYear(year))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("years");
    }

    #endregion

    #region Interval Validation

    [Theory]
    [InlineData(0)]
    [InlineData(60)]
    [InlineData(-1)]
    public void EveryNMinutes_InvalidInterval_ShouldThrowArgumentOutOfRangeException(int interval)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.EveryNMinutes(interval))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("interval");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(24)]
    [InlineData(-1)]
    public void EveryNHours_InvalidInterval_ShouldThrowArgumentOutOfRangeException(int interval)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.EveryNHours(interval))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("interval");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(32)]
    [InlineData(-1)]
    public void EveryNDays_InvalidInterval_ShouldThrowArgumentOutOfRangeException(int interval)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.EveryNDays(interval))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("interval");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(60)]
    [InlineData(-1)]
    public void EveryNSeconds_Quartz_InvalidInterval_ShouldThrowArgumentOutOfRangeException(int interval)
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Quartz);

        // Act & Assert
        builder.Invoking(b => b.EveryNSeconds(interval))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("interval");
    }

    #endregion

    #region Range Validation

    [Theory]
    [InlineData(10, 5)] // Start >= End
    [InlineData(30, 30)]
    [InlineData(-1, 20)] // Start out of range
    [InlineData(10, 60)] // End out of range
    public void MinuteRange_InvalidRange_ShouldThrowException(int start, int end)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.MinuteRange(start, end))
            .Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(17, 9)] // Start >= End
    [InlineData(12, 12)]
    [InlineData(-1, 12)] // Start out of range
    [InlineData(10, 24)] // End out of range
    public void HourRange_InvalidRange_ShouldThrowException(int start, int end)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.HourRange(start, end))
            .Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(15, 10)] // Start >= End
    [InlineData(20, 20)]
    [InlineData(0, 15)] // Start out of range (days are 1-31)
    [InlineData(15, 32)] // End out of range
    public void DayRange_InvalidRange_ShouldThrowException(int start, int end)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.DayRange(start, end))
            .Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(8, 6)] // Start >= End
    [InlineData(6, 6)]
    [InlineData(0, 6)] // Start out of range (months are 1-12)
    [InlineData(6, 13)] // End out of range
    public void MonthRange_InvalidRange_ShouldThrowException(int start, int end)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.MonthRange(start, end))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void DayOfWeekRange_StartAfterEnd_ShouldThrowArgumentException()
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.DayOfWeekRange(DayOfWeek.Friday, DayOfWeek.Monday))
            .Should().Throw<ArgumentException>()
            .WithParameterName("start");
    }

    [Fact]
    public void DayOfWeekRange_SameDay_ShouldThrowArgumentException()
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.DayOfWeekRange(DayOfWeek.Monday, DayOfWeek.Monday))
            .Should().Throw<ArgumentException>();
    }

    #endregion

    #region Step Value Validation

    [Theory]
    [InlineData(10, 40, 0)] // Step 0
    [InlineData(10, 40, -1)] // Negative step
    [InlineData(10, 40, 60)] // Step out of range
    public void MinuteRangeWithStep_InvalidStep_ShouldThrowException(int start, int end, int step)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.MinuteRangeWithStep(start, end, step))
            .Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(9, 17, 0)] // Step 0
    [InlineData(9, 17, -1)] // Negative step
    [InlineData(9, 17, 24)] // Step out of range
    public void HourRangeWithStep_InvalidStep_ShouldThrowException(int start, int end, int step)
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.HourRangeWithStep(start, end, step))
            .Should().Throw<ArgumentOutOfRangeException>();
    }

    #endregion

    #region Quartz Special Character Validation

    [Theory]
    [InlineData(0)] // 0 is out of range for days (1-31)
    [InlineData(-1)]
    [InlineData(32)]
    public void OnNearestWeekday_InvalidDay_ShouldThrowArgumentOutOfRangeException(int day)
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Quartz);

        // Act & Assert
        builder.Invoking(b => b.OnNearestWeekday(day))
            .Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(6)]
    [InlineData(10)]
    public void OnNthWeekdayOfMonth_InvalidOccurrence_ShouldThrowArgumentOutOfRangeException(int occurrence)
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Quartz);

        // Act & Assert
        builder.Invoking(b => b.OnNthWeekdayOfMonth(DayOfWeek.Monday, occurrence))
            .Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("occurrence");
    }

    #endregion

    #region Day of Week Validation

    [Fact]
    public void OnDayOfWeek_EmptyArray_ShouldThrowArgumentException()
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Invoking(b => b.OnDayOfWeek())
            .Should().Throw<ArgumentException>();
    }

    #endregion

    #region Format Validation

    [Fact]
    public void AtSecond_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.AtSecond(0))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void EveryNSeconds_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.EveryNSeconds(10))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void EverySecond_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.EverySecond())
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void InYear_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.InYear(2025))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void OnLastDayOfMonth_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.OnLastDayOfMonth())
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void OnNearestWeekday_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.OnNearestWeekday(15))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void OnLastWeekday_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.OnLastWeekday())
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void OnLastWeekdayOfMonth_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.OnLastWeekdayOfMonth(DayOfWeek.Friday))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void OnNthWeekdayOfMonth_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.OnNthWeekdayOfMonth(DayOfWeek.Tuesday, 2))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void SecondRange_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.SecondRange(0, 30))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void YearRange_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.YearRange(2025, 2030))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    [Fact]
    public void SecondRangeWithStep_Unix_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Invoking(b => b.SecondRangeWithStep(0, 30, 5))
            .Should().Throw<InvalidOperationException>()
            .WithMessage("*only supported in Quartz format*");
    }

    #endregion
}

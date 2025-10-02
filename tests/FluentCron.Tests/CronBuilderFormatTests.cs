using FluentAssertions;

namespace FluentCron.Tests;

/// <summary>
/// Tests for Unix vs Quartz format differences and day of week/month mutual exclusivity.
/// </summary>
public class CronBuilderFormatTests
{
    #region Format Property

    [Fact]
    public void Format_Unix_ShouldReturnUnix()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Unix);

        // Act & Assert
        builder.Format.Should().Be(CronFormat.Unix);
    }

    [Fact]
    public void Format_Quartz_ShouldReturnQuartz()
    {
        // Arrange
        var builder = new CronBuilder(CronFormat.Quartz);

        // Act & Assert
        builder.Format.Should().Be(CronFormat.Quartz);
    }

    [Fact]
    public void Format_DefaultConstructor_ShouldBeUnix()
    {
        // Arrange
        var builder = new CronBuilder();

        // Act & Assert
        builder.Format.Should().Be(CronFormat.Unix);
    }

    #endregion

    #region Unix vs Quartz Output Differences

    [Fact]
    public void SimpleExpression_Unix_ShouldHave5Fields()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix)
            .AtMinute(30)
            .AtHour(14)
            .Build();

        // Assert
        var fields = result.Split(' ');
        fields.Should().HaveCount(5);
    }

    [Fact]
    public void SimpleExpression_Quartz_ShouldHave6Or7Fields()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .AtMinute(30)
            .AtHour(14)
            .Build();

        // Assert
        var fields = result.Split(' ');
        fields.Should().HaveCountGreaterThanOrEqualTo(6);
    }

    [Fact]
    public void QuartzExpression_WithYear_ShouldHave7Fields()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .InYear(2025)
            .Build();

        // Assert
        var fields = result.Split(' ');
        fields.Should().HaveCount(7);
    }

    [Fact]
    public void DayOfWeek_Unix_ShouldUse0ForSunday()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix)
            .OnDayOfWeek(DayOfWeek.Sunday)
            .Build();

        // Assert
        result.Should().EndWith("0");
    }

    [Fact]
    public void DayOfWeek_Quartz_ShouldUse1ForSunday()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnDayOfWeek(DayOfWeek.Sunday)
            .Build();

        // Assert
        result.Should().Contain("1");
        result.Should().EndWith("1 *");
    }

    [Fact]
    public void DayOfWeek_Unix_Monday_ShouldBe1()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix)
            .OnDayOfWeek(DayOfWeek.Monday)
            .Build();

        // Assert
        result.Should().EndWith("1");
    }

    [Fact]
    public void DayOfWeek_Quartz_Monday_ShouldBe2()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnDayOfWeek(DayOfWeek.Monday)
            .Build();

        // Assert
        result.Should().Contain("2");
        result.Should().EndWith("2 *");
    }

    [Fact]
    public void QuestionMark_Unix_ShouldConvertToWildcard()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix)
            .OnDayOfWeek(DayOfWeek.Monday)
            .Build();

        // Assert - Unix format should not have ? but use *
        result.Should().NotContain("?");
        result.Should().Match("* * * * 1");
    }

    [Fact]
    public void QuestionMark_Quartz_ShouldBePresent()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnDayOfWeek(DayOfWeek.Monday)
            .Build();

        // Assert
        result.Should().Contain("?");
    }

    #endregion

    #region Day of Week/Month Mutual Exclusivity

    [Fact]
    public void OnDayOfMonth_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnDayOfMonth(15)
            .Build();

        // Assert
        result.Should().Match("* * * 15 * ? *");
    }

    [Fact]
    public void OnDayOfWeek_ShouldSetDayOfMonthToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnDayOfWeek(DayOfWeek.Monday)
            .Build();

        // Assert
        result.Should().Match("* * * ? * 2 *");
    }

    [Fact]
    public void DayRange_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .DayRange(1, 15)
            .Build();

        // Assert
        result.Should().Match("* * * 1-15 * ? *");
    }

    [Fact]
    public void DayOfWeekRange_ShouldSetDayOfMonthToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .DayOfWeekRange(DayOfWeek.Monday, DayOfWeek.Friday)
            .Build();

        // Assert
        result.Should().Match("* * * ? * 2-6 *");
    }

    [Fact]
    public void EveryNDays_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .EveryNDays(5)
            .Build();

        // Assert
        result.Should().Match("* * * */5 * ? *");
    }

    [Fact]
    public void OnLastDayOfMonth_ShouldSetDayOfWeekToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnLastDayOfMonth()
            .Build();

        // Assert
        result.Should().Match("* * * L * ? *");
    }

    [Fact]
    public void OnLastWeekdayOfMonth_ShouldSetDayOfMonthToQuestionMark()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnLastWeekdayOfMonth(DayOfWeek.Friday)
            .Build();

        // Assert
        result.Should().Match("* * * ? * 6L *");
    }

    [Fact]
    public void SwitchingBetweenDayOfMonthAndDayOfWeek_LastOneWins()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnDayOfMonth(15)
            .OnDayOfWeek(DayOfWeek.Monday)
            .Build();

        // Assert - day of week should win, day of month should be ?
        result.Should().Match("* * * ? * 2 *");
    }

    [Fact]
    public void SwitchingBetweenDayOfWeekAndDayOfMonth_LastOneWins()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz)
            .OnDayOfWeek(DayOfWeek.Monday)
            .OnDayOfMonth(15)
            .Build();

        // Assert - day of month should win, day of week should be ?
        result.Should().Match("* * * 15 * ? *");
    }

    #endregion

    #region Static Helpers Format

    [Fact]
    public void Cron_Unix_ShouldCreateUnixBuilder()
    {
        // Arrange & Act
        var builder = Cron.Unix();

        // Assert
        builder.Format.Should().Be(CronFormat.Unix);
    }

    [Fact]
    public void Cron_Quartz_ShouldCreateQuartzBuilder()
    {
        // Arrange & Act
        var builder = Cron.Quartz();

        // Assert
        builder.Format.Should().Be(CronFormat.Quartz);
    }

    [Fact]
    public void Cron_Create_DefaultShouldBeUnix()
    {
        // Arrange & Act
        var builder = Cron.Create();

        // Assert
        builder.Format.Should().Be(CronFormat.Unix);
    }

    [Fact]
    public void Cron_Create_WithQuartzFormat_ShouldCreateQuartzBuilder()
    {
        // Arrange & Act
        var builder = Cron.Create(CronFormat.Quartz);

        // Assert
        builder.Format.Should().Be(CronFormat.Quartz);
    }

    #endregion

    #region Default Values

    [Fact]
    public void DefaultUnixBuilder_ShouldHaveWildcardForDayOfWeek()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Unix).Build();

        // Assert
        result.Should().Be("* * * * *");
    }

    [Fact]
    public void DefaultQuartzBuilder_ShouldHaveQuestionMarkForDayOfWeek()
    {
        // Arrange & Act
        var result = new CronBuilder(CronFormat.Quartz).Build();

        // Assert
        result.Should().Contain("?");
        result.Should().Be("* * * * * ? *");
    }

    #endregion
}

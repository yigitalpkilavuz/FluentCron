using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;

namespace FluentCron.Benchmarks;

/// <summary>
/// Performance benchmarks for FluentCron expression building.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class CronBuilderBenchmarks
{
    [Benchmark(Description = "Simple: Every 5 minutes (Unix)")]
    public string SimpleEvery5Minutes()
    {
        return new CronBuilder()
            .EveryNMinutes(5)
            .Build();
    }

    [Benchmark(Description = "Simple: Daily at 9:30 AM (Unix)")]
    public string SimpleDailyAt930()
    {
        return new CronBuilder()
            .AtMinute(30)
            .AtHour(9)
            .Build();
    }

    [Benchmark(Description = "Medium: Business hours weekdays")]
    public string MediumBusinessHours()
    {
        return new CronBuilder()
            .EveryNMinutes(15)
            .HourRange(9, 17)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                         DayOfWeek.Thursday, DayOfWeek.Friday)
            .Build();
    }

    [Benchmark(Description = "Medium: Monthly pattern")]
    public string MediumMonthly()
    {
        return new CronBuilder()
            .AtMinute(0)
            .AtHour(9)
            .OnDayOfMonth(1, 15)
            .InMonth(1, 6, 12)
            .Build();
    }

    [Benchmark(Description = "Complex: Quartz with year")]
    public string ComplexQuartzWithYear()
    {
        return new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(30)
            .AtHour(14)
            .OnDayOfMonth(15)
            .InMonth(6, 9, 12)
            .InYear(2025, 2026, 2027)
            .Build();
    }

    [Benchmark(Description = "Complex: Multiple day ranges")]
    public string ComplexMultipleDayRanges()
    {
        return new CronBuilder()
            .AtMinute(0)
            .HourRange(8, 20)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                         DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday)
            .Build();
    }

    [Benchmark(Description = "Predefined: Daily()")]
    public string PredefinedDaily()
    {
        return Cron.Daily();
    }

    [Benchmark(Description = "Predefined: Weekdays()")]
    public string PredefinedWeekdays()
    {
        return Cron.Weekdays(9, 0);
    }

    [Benchmark(Description = "Predefined: WeeklyOn()")]
    public string PredefinedWeeklyOn()
    {
        return Cron.WeeklyOn(DayOfWeek.Friday, 17, 0);
    }

    [Benchmark(Description = "Quartz: Every 10 seconds")]
    public string QuartzEvery10Seconds()
    {
        return new CronBuilder(CronFormat.Quartz)
            .EveryNSeconds(10)
            .Build();
    }

    [Benchmark(Description = "Quartz: Last day of month")]
    public string QuartzLastDayOfMonth()
    {
        return new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(23)
            .OnLastDayOfMonth()
            .Build();
    }

    [Benchmark(Description = "Quartz: Nth weekday")]
    public string QuartzNthWeekday()
    {
        return new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(0)
            .AtHour(10)
            .OnNthWeekdayOfMonth(DayOfWeek.Tuesday, 2)
            .Build();
    }

    [Benchmark(Description = "Range: Hour with step")]
    public string RangeHourWithStep()
    {
        return new CronBuilder()
            .AtMinute(0)
            .HourRangeWithStep(9, 17, 2)
            .Build();
    }

    [Benchmark(Description = "Range: Minute with step")]
    public string RangeMinuteWithStep()
    {
        return new CronBuilder()
            .MinuteRangeWithStep(10, 40, 5)
            .Build();
    }

    [Benchmark(Description = "Constructor: Unix vs Quartz", Baseline = true)]
    public string ConstructorUnix()
    {
        return new CronBuilder(CronFormat.Unix)
            .EveryNMinutes(5)
            .Build();
    }

    [Benchmark(Description = "Constructor: Quartz")]
    public string ConstructorQuartz()
    {
        return new CronBuilder(CronFormat.Quartz)
            .EveryNMinutes(5)
            .Build();
    }
}

/// <summary>
/// Comparison benchmarks between FluentCron and manual string building.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class FluentVsManualBenchmarks
{
    [Benchmark(Description = "FluentCron: Business hours", Baseline = true)]
    public string FluentBusinessHours()
    {
        return new CronBuilder()
            .EveryNMinutes(15)
            .HourRange(9, 17)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                         DayOfWeek.Thursday, DayOfWeek.Friday)
            .Build();
    }

    [Benchmark(Description = "Manual: Business hours")]
    public string ManualBusinessHours()
    {
        return "*/15 9-17 * * 1,2,3,4,5";
    }

    [Benchmark(Description = "FluentCron: Daily at specific time")]
    public string FluentDailyAt()
    {
        return new CronBuilder()
            .AtMinute(30)
            .AtHour(14)
            .Build();
    }

    [Benchmark(Description = "Manual: Daily at specific time")]
    public string ManualDailyAt()
    {
        return "30 14 * * *";
    }

    [Benchmark(Description = "FluentCron: Complex pattern")]
    public string FluentComplex()
    {
        return new CronBuilder()
            .AtMinute(0)
            .HourRange(8, 20)
            .OnDayOfMonth(1, 15)
            .MonthRange(6, 8)
            .Build();
    }

    [Benchmark(Description = "Manual: Complex pattern")]
    public string ManualComplex()
    {
        return "0 8-20 1,15 6-8 *";
    }
}

/// <summary>
/// Memory allocation benchmarks.
/// </summary>
[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
public class MemoryAllocationBenchmarks
{
    [Benchmark(Description = "Allocations: Simple expression")]
    public string AllocationsSimple()
    {
        return new CronBuilder()
            .EveryNMinutes(5)
            .Build();
    }

    [Benchmark(Description = "Allocations: Medium complexity")]
    public string AllocationsMedium()
    {
        return new CronBuilder()
            .AtMinute(30)
            .AtHour(14)
            .OnDayOfWeek(DayOfWeek.Monday, DayOfWeek.Friday)
            .Build();
    }

    [Benchmark(Description = "Allocations: High complexity")]
    public string AllocationsComplex()
    {
        return new CronBuilder(CronFormat.Quartz)
            .AtSecond(0)
            .AtMinute(30)
            .AtHour(14)
            .OnDayOfMonth(15)
            .InMonth(6, 9, 12)
            .InYear(2025, 2026)
            .Build();
    }

    [Benchmark(Description = "Allocations: Predefined pattern")]
    public string AllocationsPredefined()
    {
        return Cron.Weekdays(9, 0);
    }
}

/// <summary>
/// Repeated building benchmarks (simulating cached vs non-cached scenarios).
/// </summary>
[MemoryDiagnoser]
public class RepeatedBuildBenchmarks
{
    private const int Iterations = 1000;

    [Benchmark(Description = "Build same expression 1000 times")]
    public List<string> BuildRepeated()
    {
        var results = new List<string>(Iterations);
        for (int i = 0; i < Iterations; i++)
        {
            results.Add(new CronBuilder()
                .EveryNMinutes(5)
                .Build());
        }
        return results;
    }

    [Benchmark(Description = "Build different expressions 1000 times")]
    public List<string> BuildDifferent()
    {
        var results = new List<string>(Iterations);
        for (int i = 0; i < Iterations; i++)
        {
            results.Add(new CronBuilder()
                .EveryNMinutes(i % 60)
                .Build());
        }
        return results;
    }

    [Benchmark(Description = "Reuse builder instance 1000 times")]
    public List<string> ReuseBuilder()
    {
        var results = new List<string>(Iterations);
        for (int i = 0; i < Iterations; i++)
        {
            var builder = new CronBuilder();
            results.Add(builder.EveryNMinutes(5).Build());
        }
        return results;
    }
}


namespace Orbital7.Extensions.Tests;

public class DateOnlyExtensionsTests
{
    [Theory]
    [InlineData("01/01/2023", false)]  // New Year's Day
    [InlineData("01/02/2023", false)]  // Monday after New Year's Day
    [InlineData("01/03/2023", true)]
    [InlineData("01/04/2023", true)]
    [InlineData("01/05/2023", true)]
    [InlineData("01/06/2023", true)]
    [InlineData("01/07/2023", false)]
    [InlineData("01/08/2023", false)]
    public void IsBusinessDay(
        string date,
        bool expected)
    {
        var dateOnly = DateOnly.Parse(date);
        var result = dateOnly.IsBusinessDay();
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("05/25/2025", "06/25/2025", 1)]
    [InlineData("05/25/2025", "05/25/2026", 12)]
    public void CalculateMonthsDifference(
        string date1,
        string date2,
        int expectedMonths)
    {
        var dateOnly1 = StringHelper.ParseDateOnly(date1);
        var dateOnly2 = StringHelper.ParseDateOnly(date2);

        var months = dateOnly2.CalculateMonthsDifference(dateOnly1);
        var roundedMonths = Math.Round(months, 0);

        Assert.Equal(expectedMonths, roundedMonths);
    }

    [Theory]
    [InlineData("2026-03-11", "Friday", "2026-03-13")]
    [InlineData("2026-03-11", "Monday", "2026-03-09")]
    [InlineData("2026-03-11", "Sunday", "2026-03-08")]  // 3 days back (furthest)
    [InlineData("2026-03-11", "Tuesday", "2026-03-10")]
    [InlineData("2026-03-11", "Wednesday", "2026-03-11")]  // Already on the day
    [InlineData("2026-03-11", "Thursday", "2026-03-12")]
    [InlineData("2026-03-11", "Saturday", "2026-03-14")]  // 3 days forward (furthest)
    [InlineData("2026-03-14", "Tuesday", "2026-03-17")]  // Forward into next week
    [InlineData("2026-03-01", "Friday", "2026-02-27")]  // Back across month
    [InlineData("2026-03-31", "Friday", "2026-04-03")]  // Forward across month
    [InlineData("2026-01-01", "Monday", "2025-12-29")]  // Back across year
    [InlineData("2026-12-31", "Sunday", "2027-01-03")]  // Forward across year
    [InlineData("2028-02-28", "Thursday", "2028-03-02")]  // Across leap day
    public void RoundToClosestDayOfWeek(
        string date,
        string dayOfWeek,
        string expectedDateResult)
    {
        var inputDate = DateOnly.Parse(date);
        var expectedDate = DateOnly.Parse(expectedDateResult);
        var dayOfWeekEnum = Enum.Parse<DayOfWeek>(dayOfWeek);
        var result = inputDate.RoundToClosestDayOfWeek(dayOfWeekEnum);

        Assert.Equal(expectedDate, result);
    }
}

namespace Orbital7.Extensions.Tests;

public class DateTimeExtensionsTests
{
    [Theory]
    [InlineData("2026-03-11T14:30:00", "Friday", "2026-03-13T14:30:00")]
    [InlineData("2026-03-11T14:30:00", "Monday", "2026-03-09T14:30:00")]
    [InlineData("2026-03-11T14:30:00", "Sunday", "2026-03-08T14:30:00")]  // 3 days back (furthest)
    [InlineData("2026-03-11T14:30:00", "Tuesday", "2026-03-10T14:30:00")]
    [InlineData("2026-03-11T14:30:00", "Wednesday", "2026-03-11T14:30:00")]  // Already on the day
    [InlineData("2026-03-11T14:30:00", "Thursday", "2026-03-12T14:30:00")]
    [InlineData("2026-03-11T14:30:00", "Saturday", "2026-03-14T14:30:00")]  // 3 days forward (furthest)
    [InlineData("2026-03-14T14:30:00", "Tuesday", "2026-03-17T14:30:00")]  // Forward into next week
    [InlineData("2026-03-01T14:30:00", "Friday", "2026-02-27T14:30:00")]  // Back across month
    [InlineData("2026-03-31T14:30:00", "Friday", "2026-04-03T14:30:00")]  // Forward across month
    [InlineData("2026-01-01T14:30:00", "Monday", "2025-12-29T14:30:00")]  // Back across year
    [InlineData("2026-12-31T14:30:00", "Sunday", "2027-01-03T14:30:00")]  // Forward across year
    [InlineData("2028-02-28T14:30:00", "Thursday", "2028-03-02T14:30:00")]  // Across leap day
    [InlineData("2026-03-11T00:00:00", "Saturday", "2026-03-14T00:00:00")]  // Start of day
    [InlineData("2026-03-11T23:59:59", "Sunday", "2026-03-08T23:59:59")]  // End of day
    public void RoundToClosestDayOfWeek_DateTime(
        string dateTime,
        string dayOfWeek,
        string expectedDateTimeResult)
    {
        var inputDateTime = DateTime.Parse(dateTime);
        var expectedDateTime = DateTime.Parse(expectedDateTimeResult);
        var dayOfWeekEnum = Enum.Parse<DayOfWeek>(dayOfWeek);
        var result = inputDateTime.RoundToClosestDayOfWeek(dayOfWeekEnum);

        Assert.Equal(expectedDateTime, result);
    }

    [Theory]
    [InlineData("2026-03-11T10:58:00", "2026-03-11T11:00:00")]
    [InlineData("2026-03-11T10:59:00", "2026-03-11T11:00:00")]
    [InlineData("2026-03-11T10:15:01", "2026-03-11T10:30:00")]
    [InlineData("2026-03-11T10:00:00", "2026-03-11T10:00:00")]
    [InlineData("2026-03-11T10:15:00", "2026-03-11T10:15:00")]
    [InlineData("2026-03-11T10:00:30", "2026-03-11T10:15:00")]
    [InlineData("2026-03-11T10:45:00.001", "2026-03-11T11:00:00")]
    [InlineData("2026-03-11T23:59:59", "2026-03-12T00:00:00")]
    public void RoundToEndOfQuarterHour(
        string dateTime,
        string expectedDateTimeResult)
    {
        var inputDateTime = DateTime.Parse(dateTime);
        var expectedDateTime = DateTime.Parse(expectedDateTimeResult);
        var result = inputDateTime.RoundUpToEndOfQuarterHour();

        Assert.Equal(expectedDateTime, result);
    }
}
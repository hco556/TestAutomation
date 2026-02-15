namespace Core.Utilities;

public static class DateTimeHelper
{
    public static string GetCurrentDateTime(string format = "yyyy-MM-dd HH:mm:ss")
    {
        return DateTime.Now.ToString(format);
    }

    public static string GetCurrentDate(string format = "yyyy-MM-dd")
    {
        return DateTime.Now.ToString(format);
    }

    public static string GetCurrentTime(string format = "HH:mm:ss")
    {
        return DateTime.Now.ToString(format);
    }

    public static string GetTimestamp()
    {
        return DateTime.Now.ToString("yyyyMMddHHmmss");
    }

    public static string GetTimestampWithMilliseconds()
    {
        return DateTime.Now.ToString("yyyyMMddHHmmssfff");
    }

    public static string FormatDateTime(DateTime dateTime, string format = "yyyy-MM-dd HH:mm:ss")
    {
        return dateTime.ToString(format);
    }

    public static DateTime ParseDateTime(string dateTimeString, string format = "yyyy-MM-dd HH:mm:ss")
    {
        return DateTime.ParseExact(dateTimeString, format, System.Globalization.CultureInfo.InvariantCulture);
    }

    public static bool TryParseDateTime(string dateTimeString, string format, out DateTime result)
    {
        return DateTime.TryParseExact(
            dateTimeString,
            format,
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None,
            out result);
    }

    public static string AddDays(int days, string format = "yyyy-MM-dd")
    {
        return DateTime.Now.AddDays(days).ToString(format);
    }

    public static string AddMonths(int months, string format = "yyyy-MM-dd")
    {
        return DateTime.Now.AddMonths(months).ToString(format);
    }

    public static string AddYears(int years, string format = "yyyy-MM-dd")
    {
        return DateTime.Now.AddYears(years).ToString(format);
    }

    public static string GetStartOfDay(string format = "yyyy-MM-dd HH:mm:ss")
    {
        return DateTime.Today.ToString(format);
    }

    public static string GetEndOfDay(string format = "yyyy-MM-dd HH:mm:ss")
    {
        return DateTime.Today.AddDays(1).AddTicks(-1).ToString(format);
    }

    public static int GetDaysDifference(DateTime date1, DateTime date2)
    {
        return (date2 - date1).Days;
    }

    public static bool IsWeekend(DateTime date)
    {
        return date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday;
    }

    public static bool IsDateInRange(DateTime date, DateTime startDate, DateTime endDate)
    {
        return date >= startDate && date <= endDate;
    }

    public static DateTime GetNextWeekday(DateTime date, DayOfWeek dayOfWeek)
    {
        int daysToAdd = ((int)dayOfWeek - (int)date.DayOfWeek + 7) % 7;
        if (daysToAdd == 0)
            daysToAdd = 7;

        return date.AddDays(daysToAdd);
    }

    public static long ToUnixTimestamp(DateTime dateTime)
    {
        return ((DateTimeOffset)dateTime).ToUnixTimeSeconds();
    }

    public static DateTime FromUnixTimestamp(long unixTimestamp)
    {
        return DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).DateTime;
    }
}
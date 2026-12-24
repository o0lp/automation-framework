namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides extension methods for <see cref="DateTime"/> and <see cref="Nullable{DateTime}"/> to support formatting and epoch conversions.
/// </summary>
public static class DateTimeExtensions
{
    extension(DateTime? dateTime)
    {
        /// <summary>
        /// Converts a nullable <see cref="DateTime"/> value to a formatted string.
        /// </summary>
        /// <param name="format">The format string to apply.</param>
        /// <returns>The formatted date string, or an empty string if the <see cref="DateTime"/> is null.</returns>
        public string ToString(string format)
        {
            if (!dateTime.HasValue)
            {
                return "";
            }

            var dateTimeToConvert = dateTime.Value;
            return dateTimeToConvert.ToString(format);
        }
    }

    extension(DateTime dateTime)
    {
        /// <summary>
        /// Converts a DateTime value to the equivalent string value in the specified format.
        /// </summary>
        /// <param name="format"></param>
        /// <returns><see cref="string"/></returns>
        public string ConvertToFormattedDate(string format = "yyyy-MM-ddTHH:mm:ss.fffZ")
        {
            if (dateTime.TimeOfDay != new TimeSpan(0, 0, 0))
            {
                return GetFormattedDate(dateTime, format);
            }

            var date = DateTime.Now;

            return GetFormattedDate(
                new DateTime(date.Year, date.Month, date.Day, date.Hour, date.Minute, date.Second, date.Millisecond),
                format);
        }

        /// <summary>
        /// Converts a <see cref="DateTime"/> into epoch time (seconds since Jan1,1970 UTC).
        /// </summary>
        /// <returns>The epoch time in seconds.</returns>
        public int GetEpochTimeFromDateTime()
        {
            return (int)(dateTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
        }

        /// <summary>
        /// Converts a <see cref="DateTime"/> object into a JSON-compatible epoch date string (e.g., "/Date(1617973123000)/").
        /// </summary>
        /// <returns>The JSON-compatible epoch date string.</returns>
        public string GetEpochJsonStringFromDateTime()
        {
            return $"/Date({dateTime.GetEpochTimeFromDateTime()})/";
        }
    }

    /// <summary>
    /// Returns a collection of DateTime values for all days in the specified month
    /// and year
    /// </summary>
    /// <param name="year"></param>
    /// <param name="month"></param>
    /// <returns>An <see cref="IList"/> collection of <see cref="DateTimeOffset"/> values</returns>
    public static IList<DateTimeOffset> AllDatesInMonth(int year, int month)
    {
        var list = new List<DateTimeOffset>();
        var days = DateTime.DaysInMonth(year, month);

        for (var day = 1; day <= days; day++)
        {
            list.Add(new DateTimeOffset(year, month, day, 0, 0, 0, new TimeSpan(0, 0, 0)));
        }

        return list;
    }

    /// <summary>
    /// Converts DateTimeOffset string to a DateTimeOffset value with the specified TimeZoneInfo
    /// ex: TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time").ConvertDateTimeStringToSpecifiedTimeZone(strDateTime)
    /// </summary>
    /// <param name="tz"></param>
    /// <param name="dateValue"></param>
    /// <returns></returns>
    public static DateTime ConvertStringToDateTimeForSpecifiedTimeZone(
        string dateValue,
        TimeZoneInfo tz = null) => TimeZoneInfo.ConvertTimeFromUtc(DateTime.Parse(dateValue),
        tz ?? TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));

    /// <summary>
    /// Converts DateTimeOffset string to a DateTimeOffset value with the specified TimeZoneInfo
    /// </summary>
    /// <param name="dateValue"></param>
    /// <param name="tz"></param>
    /// <returns></returns>
    public static DateTimeOffset ConvertStringToDateTimeOffsetForSpecifiedTimeZone(
        string dateValue,
        TimeZoneInfo tz = null)
    {
        var dt = TimeZoneInfo.ConvertTimeFromUtc(DateTime.Parse(dateValue),
            tz ?? TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));

        //return new DateTimeOffset(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Millisecond, new TimeSpan(0, 0, 0));
        return DateTimeOffset.Parse(dt.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// Get an IList of abbreviated names of days in the week
    /// </summary>
    /// <returns><see cref="IList"/></returns>
    public static IList<string> GetAbbreviatedDayNames() =>
    [
        .. CultureInfo.CreateSpecificCulture("en-US").DateTimeFormat.AbbreviatedDayNames.ToList()
    ];

    /// <summary>
    /// Get an IList of abbreviated month names in the year
    /// </summary>
    /// <returns></returns>
    public static IList<string> GetAbbreviatedMonthNames() =>
    [
        .. CultureInfo
            .CreateSpecificCulture("en-US").DateTimeFormat.AbbreviatedMonthNames.Take(12)
    ];

    /// <summary>
    /// Returns a DateTimeOffset value for the current UTC timestamp
    /// </summary>
    /// <returns></returns>
    public static DateTimeOffset GetCurrentUtcDateTime() => DateTimeOffset.UtcNow;

    /// <summary>
    /// Returns a DateTimeOffset value representing the current time in the eastern time zone
    /// </summary>
    /// <returns></returns>
    public static DateTimeOffset GetCurrentEasternDateTime() => TimeZoneInfo
        .ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time"));

    /// <summary>
    /// Returns a string value representing the current time in the eastern time zone
    /// </summary>
    /// <returns></returns>
    public static string GetCurrentEasternDateTimeAsString() => GetCurrentEasternDateTime()
        .ConvertToFormattedDate("yyyy-MM-dd HH:mm:ss");

    /// <summary>
    /// Get the date from the day of the week
    /// </summary>
    /// <param name="shortDayName"></param>
    /// <returns><see cref="DateTimeOffset"/> values</returns>
    public static DateTimeOffset GetDateFromDayOfTheWeek(string shortDayName)
    {
        var dt = DateTimeOffset.Now;
        var dtIndex = (int)dt.DayOfWeek;
        var days = EnumHelpers.EnumToList<DayOfWeek>();
        var day = days.First(d => d.ToString().HasValue(shortDayName));
        var index = days.IndexOf(day);
        var tDate = index.Equals(dtIndex)
            ? dt
            : dt.AddDays(index - dtIndex);
        return tDate;
    }

    /// <summary>
    /// Return a future DateTime value by adding the specified number of days to the specified  date and
    /// return the value as formated string
    /// </summary>
    /// <param name="date"></param>
    /// <param name="addNumDays"></param>
    /// <param name="format"></param>
    /// <returns><see cref="string"/></returns>
    public static string GetFutureDateAsLongString(
        string date,
        int addNumDays = 30,
        string format = "ddd MMMM dd, yyyy h:mm tt")
    {
        var dateValue = Convert.ToDateTime(date).AddDays(addNumDays);
        return dateValue.ToString(format);
    }

    /// <summary>
    /// Extension methods for DateTime
    /// </summary>
    /// <param name="dateTimeOffset"></param>
    extension(DateTimeOffset dateTimeOffset)
    {
        /// <summary>
        /// Returns a collection of DateTime values for all days in the specified month
        /// </summary>
        /// <returns>An <see cref="IList"/> collection of <see cref="DateTimeOffset"/> values</returns>
        public IList<DateTimeOffset> AllDatesInMonth()
        {
            var list = new List<DateTimeOffset>();
            var year = dateTimeOffset.Year;
            var month = dateTimeOffset.Month;
            var days = DateTime.DaysInMonth(year, month);

            for (var day = 1; day <= days; day++)
            {
                list.Add(new DateTimeOffset(year, month, day, 1, 0, 0, 0, new TimeSpan(1, 0, 0)));
            }

            return list;
        }

        /// <summary>
        /// Converts a DateTime value to the equivalent string value in the specified format.
        /// </summary>
        /// <param name="format"></param>
        /// <returns><see><cref>System.string</cref></see></returns>
        public string ConvertToFormattedDate(string format = "yyyy-MM-ddTHH:mm:ss.fffZ")
        {
            if (dateTimeOffset.TimeOfDay != new TimeSpan(0, 0, 0))
            {
                return GetFormattedDate(dateTimeOffset, format);
            }

            var dt = DateTime.Now;
            var (year, month, day) = dateTimeOffset.Date;
            var value = new DateTimeOffset(year, month, day, dt.Hour, dt.Minute, dt.Second, dt.Millisecond,
                new TimeSpan(0, 0, 0));

            return GetFormattedDate(value, format);
        }

        /// <summary>
        /// Returns the specified DateTime as a long string [ format: "MM/dd/yyyy ddd 0:HH:mm" ]
        /// </summary>
        /// <param name="format"></param>
        /// <returns></returns>
        public string DateTimeAndDayAsLongString(string format = "dddd MMMMMM dd, yyyy HH:mm") =>
            GetFormattedDate(dateTimeOffset, format);

        /// <summary>
        /// Converts the specified DateTime value to a formated string 
        /// </summary>
        /// <param name="incMilSecs"></param>
        /// <returns></returns>
        public string DateTimeAsContiguousString(bool incMilSecs = false) =>
            GetFormattedDate(dateTimeOffset, incMilSecs ? "yyyyMMddHHmmssfff" : "yyyyMMddHHmmss");

        /// <summary>
        /// Gets the first day of the week
        /// </summary>
        /// <param name="startOfWeek"></param>
        /// <returns><see cref="DateTime"/></returns>
        public DateTime FirstDayOfTheWeek(DayOfWeek startOfWeek = DayOfWeek.Monday)
        {
            var diff = (7 + (dateTimeOffset.DayOfWeek - startOfWeek)) % 7;
            return dateTimeOffset.AddDays(-1 * diff).Date;
        }

        /// <summary>
        /// Add the specified number of days to the current DateTime value and return resultant DateTime value as a formated string 
        /// </summary>
        /// <param name="addNumDays"></param>
        /// <param name="format"></param>
        /// <returns><see cref="string"/></returns>
        public string FutureDateAsString(int addNumDays = 7, string format = "yyyy-MM-dd")
        {
            var dateValue = dateTimeOffset.AddDays(addNumDays);

            return GetFormattedDate(dateValue, format);
        }

        /// <summary>
        /// Get a future date as a formatted string
        /// </summary>
        /// <param name="addNumDays"></param>
        /// <param name="format"></param>
        /// <returns></returns>
        public string GetFutureDateAsFormattedString(
            int addNumDays = 30,
            string format = "ddd MMMM dd, yyyy h:mm tt") => dateTimeOffset.AddDays(addNumDays)
            .ToString(format, CultureInfo.InvariantCulture);

        /// <summary>
        /// Return a future DateTime value by adding the specified number of days to the specified  date and
        /// return the value as formated string
        /// </summary>
        /// <param name="addNumDays"></param>
        /// <param name="format"></param>
        /// <returns><see cref="string"/></returns>
        public string GetFutureDateAsLongString(
            int addNumDays = 30,
            string format = "ddd MMMM dd, yyyy h:mm tt") => dateTimeOffset.AddDays(addNumDays).ToString(format);

        /// <summary>
        /// Uses randomization to return a DateTime value with a time of day that falls randomly
        /// within the 23 hours, 59 minutes, and 59-seconds of the specified <paramref><name>dto</name></paramref>
        /// </summary>
        /// <returns><see cref="DateTime"/></returns>
        public DateTimeOffset GetRandomTimeOfDay()
        {
            var dt = dateTimeOffset.Date;
            var dtEnd = new DateTime(dt.Year, dt.Month, dt.Day, 23, 59, 59);
            var dtStart = dtEnd.AddHours(-23).AddMinutes(-59).AddSeconds(-58);
            var dateTime = Randomization.GetFaker().Date.Between(dtStart, dtEnd);

            return DateTimeOffset.Parse(dateTime.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Returns the Month of specified DateTime value as a string in short format
        /// </summary>
        /// <returns><see cref="string"/></returns>
        public string GetShortMonthName() => dateTimeOffset.ToString("MMM");

        /// <summary>
        /// Returns the string representation of the Month of specified DateTime value
        /// </summary>
        /// <returns><see cref="string"/></returns>
        public string GetMonthName() => dateTimeOffset.ToString("MMMM");

        /// <summary>
        /// Calculates the last nth number of days before the specified start DateTime value
        /// and returns the result as a collection of DateTime values
        /// </summary>
        /// <param name="numberOfDays"></param>
        /// <returns>An <see cref="IList"/>of <see cref="DateTime"/> values</returns>
        public IList<DateTimeOffset> LastNthNumberOfDaysBeforeStartDate(int numberOfDays) =>
        [
            .. Enumerable
                .Range(0, numberOfDays)
                .Select(day => dateTimeOffset.AddDays(-day))
        ];

        /// <summary>
        /// Calculates the next nth number of days after the specified start DateTime value
        /// and returns the result as a collection of DateTime values
        /// </summary>
        /// <param name="numberOfDays"></param>
        /// <returns>An <see cref="IList"/>of <see cref="DateTime"/> values</returns>
        public IList<DateTimeOffset> NextNthNumberOfDaysAfterStartDate(int numberOfDays) =>
        [
            .. Enumerable
                .Range(0, numberOfDays)
                .Select(day => dateTimeOffset.AddDays(day))
        ];

        /// <summary>
        /// Uses randomization to return a random time or day as a DateTime value 
        /// </summary>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns><see cref="DateTime"/></returns>
        public DateTime RandomTimeOfDay(int min = 1, int max = 59)
        {
            var rndNumMinutes = Randomization.GetRandomInt(min, max);
            var value = (int)dateTimeOffset.TimeOfDay.TotalHours * 60 - rndNumMinutes;
            var minutes = Randomization.GetRandom().Next(value);

            //return DateTime.Today.AddMinutes(minutes);
            return dateTimeOffset.Date.AddMinutes(minutes);
        }

        /// <summary>
        /// Returns the number of seconds that have elapsed since the Unix epoch time of 1970-01-01
        /// </summary>
        /// <returns><see cref="Int64">long</see>/></returns>
        public long ToUnixTimeSecondsLong() => dateTimeOffset.ToUnixTimeSeconds();
    }

    /// <param name="offsetType"></param>
    extension(DateTimeOffsetTypes offsetType)
    {
        /// <summary>
        /// Get a past DateTime value based on <see cref="DateTimeOffsetTypes">offsetType</see>/>
        /// and the number of years to offset by
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        public DateTimeOffset GetPastDateByOffset(int offset) => offsetType.GetDateTimeByOffset(-offset);

        /// <summary>
        /// Get a past DateTime value based on <see cref="DateTimeOffsetTypes">offsetType</see>/>
        /// and the number of years to offset by
        /// </summary>
        /// <param name="offset"></param>
        /// <param name="format"></param>
        /// <returns><see cref="DateTime"/> values</returns>
        public string GetPastDateByOffsetAsFormattedString(int offset,
            string format = "ddd MMMM dd, yyyy h:mm tt") => offsetType.GetDateTimeByOffset(-offset)
            .ToString(format, CultureInfo.InvariantCulture);

        /// <summary>
        /// Get a DateTime value based on <see cref="DateTimeOffsetTypes">offsetType</see>/> 
        /// </summary>
        /// <param name="offset"></param>
        /// <returns><see cref="DateTime"/> values</returns>
        public DateTimeOffset GetDateTimeByOffset(int offset)
        {
            var dateTimeOffset = DateTimeOffset.Now;

            return offsetType switch
            {
                DateTimeOffsetTypes.Years => dateTimeOffset.Date.AddYears(offset),
                DateTimeOffsetTypes.Months => dateTimeOffset.Date.AddMonths(offset),
                DateTimeOffsetTypes.Days => dateTimeOffset.Date.AddDays(offset),
                DateTimeOffsetTypes.Hours => dateTimeOffset.AddHours(offset),
                DateTimeOffsetTypes.Minutes => dateTimeOffset.AddMinutes(offset),
                DateTimeOffsetTypes.Seconds => dateTimeOffset.AddSeconds(offset),
                _ => dateTimeOffset.AddMilliseconds(offset),
            };
        }
    }

    /// <param name="year"></param>
    extension(int year)
    {
        /// <summary>
        /// Uses randomization to return a random DateTime value
        /// </summary>
        /// <returns><see cref="DateTime"/></returns>
        public DateTimeOffset GetRandomDate()
        {
            var dtEnd = new DateTime(year, 12, 31, 23, 59, 59);
            var dtStart = new DateTime(year, 1, 1, 0, 0, 1);
            var result = Randomization.GetFaker().Date.Between(dtStart, dtEnd);

            //return new DateTimeOffset(result.Year, result.Month, result.Day, 0, 0, 0, new TimeSpan(0,0,1));
            return DateTimeOffset.Parse(result.ToString(CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// Calculates the last nth number of days and returns the result as a collection of DateTime values
        /// </summary>
        /// <param name="isUtc"></param>
        /// <returns>An <see cref="IList"/>of <see cref="DateTime"/> values</returns>
        public IList<DateTimeOffset> LastNthNumberOfDays(bool isUtc = false) =>
        [
            .. Enumerable
                .Range(0, year)
                .Select(day => isUtc ? DateTimeOffset.UtcNow.AddDays(-day) : DateTimeOffset.Now.AddDays(-day))
        ];

        /// <summary>
        /// Applies an aggregate function to match the <paramref name="year"/> value
        /// to the closest value in the ApplicationTimeouts enum
        /// </summary>
        /// <returns></returns>
        public ApplicationTimeouts MatchApplicationTimeout()
        {
            var timeouts = EnumHelpers
                .EnumToList<ApplicationTimeouts>()
                .Select(t => t.TimeoutToInt())
                .OrderBy(t => t)
                .ToList();
            return (ApplicationTimeouts)timeouts.Aggregate((min, next) =>
                Math.Abs(next - year) > Math.Abs(min - year) ? min : next);
        }
    }

    /// <param name="value"></param>
    extension(string value)
    {
        /// <summary>
        /// Use the ToDateTime method to convert a string representation of a date and/or time to a DateTime values.
        /// </summary>
        /// <returns><see cref="DateTime"/></returns>
        /// <exception cref="FormatException"></exception>
        public DateTime ConvertToDateTime()
        {
            try
            {
                return Convert.ToDateTime(value);
            } catch (FormatException)
            {
                throw new FormatException($"The input '{value}' is not in the proper format.");
            }
        }

        /// <summary>
        /// Use the DateTimeOffset.Parse method to convert a string representation of a date and/or time to a DateTimeOffset value.
        /// </summary>
        /// <returns><see cref="DateTimeOffset"/></returns>
        /// <exception cref="FormatException"></exception>
        public DateTimeOffset ConvertToDateTimeOffset() =>
            DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);

    }

    /// <summary>
    /// Converts the value of the current DateTime object to its equivalent string representation.
    /// </summary>
    /// <param name="dateTime"></param>
    /// <param name="dtFormat"></param>
    /// <returns></returns>
    private static string GetFormattedDate(
        DateTime dateTime,
        string dtFormat = "MMM/dd HH:mm:ss.fff") => dateTime.ToString(dtFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Converts the value of the current DateTime object to its equivalent string representation.
    /// </summary>
    /// <param name="dateTimeOffset"></param>
    /// <param name="dtFormat"></param>
    /// <returns></returns>
    private static string GetFormattedDate(
        DateTimeOffset dateTimeOffset,
        string dtFormat = "MMM/dd HH:mm:ss.fff") => dateTimeOffset.ToString(dtFormat, CultureInfo.InvariantCulture);
}
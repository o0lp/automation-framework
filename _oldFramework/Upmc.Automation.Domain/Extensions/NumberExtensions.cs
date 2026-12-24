namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides extension methods for numeric types to support file size formatting and time conversions.
/// </summary>
public static class NumberExtensions
{
    /// <summary>
    /// Suffixes used for formatting file sizes (bytes, KB, MB, etc.).
    /// </summary>
    static readonly string[] SizeSuffixes = ["bytes", "KB", "MB", "GB", "TB", "PB", "EB", "ZB", "YB"];

    /// <param name="value">The number of seconds.</param>
    extension(int value)
    {
        /// <summary>
        /// Formats a file size value (in bytes) with appropriate suffix (bytes, KB, MB, etc.).
        /// </summary>
        /// <param name="decimalPlaces">The number of decimal places to include.</param>
        /// <returns>The formatted file size string.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when decimalPlaces is negative.</exception>
        public string GetSizeSuffix(int decimalPlaces = 1)
        {
            return GetSizeSuffix((long)value, decimalPlaces);
        }

        /// <summary>
        /// Converts seconds to milliseconds.
        /// </summary>
        /// <returns>The equivalent milliseconds.</returns>
        public int GetMillisecondsFromSeconds()
        {
            return value * 1000;
        }
    }

    extension(long value)
    {
        /// <summary>
        /// Formats a file size value (in bytes) with appropriate suffix (bytes, KB, MB, etc.).
        /// </summary>
        /// <param name="decimalPlaces">The number of decimal places to include.</param>
        /// <returns>The formatted file size string.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when decimalPlaces is negative.</exception>
        public string GetSizeSuffix(int decimalPlaces = 1)
        {
            // Validate that decimalPlaces is non-negative
            if (decimalPlaces < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
            }

            switch (value)
            {
                case < 0:
                    return "-" + (-value).GetSizeSuffix(decimalPlaces);
                case 0:
                    // Return formatted string for 0 bytes
                    return string.Format("{0:n" + decimalPlaces + "} bytes", 0);
            }

            // Calculate the magnitude of the file size (0 for bytes, 1 for KB, etc.)
            var mag = (int)Math.Log(value, 1024);
            // Adjust the file size to the appropriate unit
            var adjustedSize = (decimal)value / (1L << mag * 10);

            // Check if value rounds up to 1000 or more
            if (Math.Round(adjustedSize, decimalPlaces) < 1000)
            {
                return string.Format("{0:n" + decimalPlaces + "} {1}",
                    adjustedSize,
                    SizeSuffixes[mag]); // Use the appropriate suffix
            }

            // Increment magnitude and adjust size further if needed
            mag += 1;
            adjustedSize /= 1024;

            return string.Format("{0:n" + decimalPlaces + "} {1}",
                adjustedSize,
                SizeSuffixes[mag]); // Return formatted string with suffix

            // Handle negative size values
        }
    }
}
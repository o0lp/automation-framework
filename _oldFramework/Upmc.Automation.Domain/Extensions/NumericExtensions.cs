namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// numeric extension methods
/// </summary>
public static class NumericExtensions
{
    extension(double value)
    {
        /// <summary>
        /// Check if the <paramref name="value"/> is greater than <paramref name="ceiling"/>
        /// </summary>
        /// <param name="ceiling"></param>
        /// <param name="argumentName"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public void ArgumentNotGreaterThan(double ceiling, string argumentName)
        {
            if (!(value > ceiling))
            {
                return;
            }

            var msg = $"The specified argument {argumentName} {value} value cannot be greater than its ceiling value of {ceiling}.";
            throw new ArgumentOutOfRangeException(argumentName, value, msg);
        }
    }

    extension(int value)
    {
        /// <summary>
        /// Check if the <paramref name="value"/> is a non-negative value
        /// </summary>
        /// <param name="argumentName"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public void ArgumentNotNegativeValue(string argumentName)
        {
            if (value >= 0)
            {
                return;
            }

            var msg = $"The specified argument {argumentName} cannot be initialized with a negative value!";
            throw new ArgumentOutOfRangeException(argumentName, value, msg);
        }
    }

    extension(long value)
    {
        /// <summary>
        /// Check if the <paramref name="value"/> is a non-negative value
        /// </summary>
        /// <param name="argumentName"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public void ArgumentNotNegativeValue(string argumentName)
        {
            if (value >= 0)
            {
                return;
            }

            var msg = $"The specified argument {argumentName} cannot be initialized with a negative value!";
            throw new ArgumentOutOfRangeException(argumentName, value, msg);
        }
    }

    extension(object value)
    {
        /// <summary>
        /// Check if the <paramref name="value"/> is not null
        /// </summary>
        /// <param name="argumentName"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public void ArgumentNotNull(string argumentName)
        {
            if (value is null)
            {
                throw new ArgumentNullException(argumentName);
            }
        }

        /// <summary>
        /// Check if the <paramref name="value"/> is not null or an empty string
        /// </summary>
        /// <param name="argumentName"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public void ArgumentNotNullOrEmptyString(string argumentName)
        {
            if (!ArgumentIsNull(value))
            {
                return;
            }

            var msg = $"The specified string argument {argumentName} must not be empty!";
            throw new ArgumentNullException(msg);
        }
    }

    private static bool ArgumentIsNull(object argumentValue) => argumentValue is null;
}
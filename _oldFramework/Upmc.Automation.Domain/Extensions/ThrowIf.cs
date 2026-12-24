namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// throw exception helpers
/// </summary>
public static class ThrowIf
{
    /// <summary>
    /// argument validation helpers
    /// </summary>
    public static class Argument
    {
        /// <summary>
        /// is null check
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="argument"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void IsNull<T>(T argument)
        {
            if (argument == null)
            {
                throw new ArgumentNullException(typeof(T).Name);
            }
        }

        /// <summary>
        /// isnull or empty check
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="argument"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void IsNullOrEmpty<T>(T argument)
        {
            if (argument == null || argument.ToString().IsNullOrEmpty())
            {
                throw new ArgumentNullException(typeof(T).Name);
            }
        }
    }
}
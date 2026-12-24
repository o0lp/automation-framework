using Upmc.Automation.Domain.Interfaces;

namespace Upmc.Automation.Selenium.Helpers;

/// <summary>
/// web control set or select retry policy
/// </summary>
public class WebControlSetOrSelectRetryPolicy : ITransientErrorDetectionStrategy
{
    /// <summary>
    /// is transient
    /// </summary>
    /// <param name="ex"></param>
    /// <returns></returns>
    public bool IsTransient(Exception ex) => ex is not WebControlNoAvailableValuesException;
}
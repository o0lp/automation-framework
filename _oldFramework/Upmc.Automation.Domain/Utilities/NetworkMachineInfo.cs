namespace Upmc.Automation.Domain.Utilities;

/// <summary>
/// Provides shared machine and network identity helpers for diagnostics.
/// </summary>
public static class NetworkMachineInfo
{
    /// <summary>
    /// Gets the current agent name from environment variables, falling back to machine name.
    /// </summary>
    /// <returns>
    /// The pipeline agent name when available; otherwise the local machine name.
    /// </returns>
    public static string GetAgentName()
    {
        return string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("AGENT_NAME"))
            ? Environment.MachineName
            : Environment.GetEnvironmentVariable("AGENT_NAME")!;
    }

    /// <summary>
    /// Gets IPv4 addresses assigned to the current machine, excluding loopback addresses.
    /// </summary>
    /// <param name="unavailableValue">
    /// The value to return when address resolution fails or no addresses are available.
    /// </param>
    /// <returns>
    /// A comma-separated list of private IPv4 addresses or the unavailable fallback value.
    /// </returns>
    public static string GetPrivateIpAddresses(string unavailableValue = "Unavailable")
    {
        try
        {
            var hostEntry = Dns.GetHostEntry(Dns.GetHostName());
            var privateAddresses = hostEntry.AddressList
                .Where(ipAddress => ipAddress.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork && !IPAddress.IsLoopback(ipAddress))
                .Select(ipAddress => ipAddress.ToString())
                .ToList();

            return privateAddresses.Count == 0 ? unavailableValue : string.Join(", ", privateAddresses);
        } catch
        {
            return unavailableValue;
        }
    }

    /// <summary>
    /// Gets the public IP address visible to outbound internet requests.
    /// </summary>
    /// <param name="timeout">The timeout duration for the external IP lookup request.</param>
    /// <param name="unavailableValue"> The value to return when public IP lookup fails. </param>
    /// <returns>
    /// The public IP string, or the unavailable fallback value.
    /// </returns>
    public static async Task<string> GetPublicIpAddressAsync(
        ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
        string unavailableValue = "Unavailable")
    {
        try
        {
            using var httpClient = new System.Net.Http.HttpClient();
            httpClient.Timeout = TimeSpan.FromMilliseconds(timeout.TimeoutToInt());
            return (await httpClient.GetStringAsync("https://api.ipify.org")).Trim();
        } catch
        {
            return unavailableValue;
        }
    }

    /// <summary>
    /// Gets public IP address and falls back to private IP addresses when public lookup fails.
    /// </summary>
    /// <param name="timeout">The timeout duration for the external IP lookup request.</param>
    /// <param name="unknownValue">The value to return when neither public nor private addresses are available.</param>
    /// <returns>
    /// Public IP when available; otherwise private IPs; otherwise the unknown fallback value.
    /// </returns>
    public static async Task<string> GetPublicIpOrPrivateFallbackAsync(
        ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate,
        string unknownValue = "unknown")
    {
        var publicIp = await GetPublicIpAddressAsync(timeout, string.Empty);
        if (!string.IsNullOrWhiteSpace(publicIp))
        {
            return publicIp;
        }

        return GetPrivateIpAddresses(unknownValue);
    }
}

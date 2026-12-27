namespace WebsiteTests.Suites.Support;

/// <summary>The website under test.</summary>
public static class Site
{
    /// <summary>Where the website answers, without a slash at the end. Set <c>BASE_URL</c> to test a published copy.</summary>
    public static string BaseUrl { get; } = (Environment.GetEnvironmentVariable("BASE_URL") is { Length: > 0 } url ? url : "http://localhost:8080").TrimEnd('/');

    public static HttpClient Http { get; } = new() { Timeout = TimeSpan.FromSeconds(30) };

    /// <summary>The address that the website gives itself. It differs from <see cref="BaseUrl"/> when the website runs on this computer.</summary>
    public static async Task<string> PublicUrlAsync() =>
        Regex.Match(await Http.GetStringAsync($"{BaseUrl}/robots.txt"), "Sitemap: (.+)/sitemap\\.xml").Groups[1].Value;

    /// <summary>The path of every page in the sitemap, such as <c>/docs/getting-started.html</c>.</summary>
    public static async Task<IReadOnlyList<string>> PagesAsync()
    {
        var address = await PublicUrlAsync();
        return [.. Regex.Matches(await Http.GetStringAsync($"{BaseUrl}/sitemap.xml"), "<loc>([^<]+)</loc>").Select(page => page.Groups[1].Value[address.Length..])];
    }
}

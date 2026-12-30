namespace WebsiteTests.Suites.Regression;

/// <summary>What search engines, links and files need. These tests use no browser.</summary>
[Category("Http")]
public sealed class ContentTests : SiteTest
{
    [Test]
    public async Task Every_page_describes_itself()
    {
        var address = await Site.PublicUrlAsync();
        foreach (var path in await Site.PagesAsync())
        {
            var (html, type) = await RequestAsync(path);
            type.IsEqualTo("text/html", $"type of {path}");
            var url = address + path;
            Find(html, "<link rel=\"canonical\" href=\"([^\"]+)\"").IsEqualTo(url, $"canonical address of {path}");
            Find(html, "<meta property=\"og:url\" content=\"([^\"]+)\"").IsEqualTo(url, $"shared address of {path}");
            Find(html, "<title>([^<]+)</title>").Trim().IsNotEmpty($"title of {path}");
            if (!path.StartsWith("/api/", StringComparison.Ordinal))
            {
                Find(html, "<meta name=\"description\" content=\"([^\"]+)\"").IsNotEmpty($"description of {path}");
            }
        }
    }

    [Test]
    public async Task The_sitemap_has_no_made_up_dates()
    {
        var sitemap = (await RequestAsync("/sitemap.xml")).Body;
        (await Site.PagesAsync()).ContainsValue("/", "pages in the sitemap");
        sitemap.DoesNotContainText("changefreq", "sitemap");
        // The next build compares its pages with these, and dates only those that changed.
        var known = System.Text.Json.Nodes.JsonNode.Parse((await RequestAsync("/pages.json")).Body)?.AsObject();
        foreach (var (path, date) in Regex.Matches(sitemap, "<loc>([^<]+)</loc>(?:<lastmod>([^<]+)</lastmod>)?").Select(page => (page.Groups[1].Value, page.Groups[2].Value)))
        {
            var page = known?[path[(await Site.PublicUrlAsync()).Length..]];
            date.IsEqualTo((string?)page?["changed"] ?? "", $"date of {path}");
        }
    }

    [Test]
    public async Task The_home_page_tells_Google_the_name_of_the_site()
    {
        // Without it, Google shows the address twice.
        var data = Find((await RequestAsync("/index.html")).Body, "<script type=\"application/ld\\+json\">(.*?)</script>");
        data.IsEqualTo($"{{\"@context\":\"https://schema.org\",\"@type\":\"WebSite\",\"name\":\"Softly.Automation\",\"url\":\"{await Site.PublicUrlAsync()}/\"}}", "structured data");
    }

    [Test]
    public async Task Every_link_and_file_on_the_website_exists()
    {
        var targets = new HashSet<Uri>();
        foreach (var path in await Site.PagesAsync())
        {
            var page = new Uri(Site.BaseUrl + path);
            targets.UnionWith(Regex.Matches((await RequestAsync(path)).Body, "<(?:a|img|script|link)[^>]*? (?:href|src)=\"([^\"]+)\"")
                .Select(link => new Uri(page, WebUtility.HtmlDecode(link.Groups[1].Value)))
                .Where(link => link.AbsoluteUri.StartsWith($"{Site.BaseUrl}/", StringComparison.Ordinal)));
        }

        foreach (var target in targets.GroupBy(target => target.GetLeftPart(UriPartial.Path)))
        {
            using var response = await Site.Http.GetAsync(target.Key);
            response.StatusCode.IsEqualTo(HttpStatusCode.OK, $"status of {target.Key}");
            var html = await response.Content.ReadAsStringAsync();
            foreach (var part in target.Select(link => Uri.UnescapeDataString(link.Fragment.TrimStart('#'))).Where(part => part.Length > 0))
            {
                html.ContainsText($" id=\"{part}\"", $"the part of {target.Key} that a link points to");
            }
        }
    }

    [TestCase("/index.json", "application/json")]
    [TestCase("/social.png", "image/png")]
    [TestCase("/icon.png", "image/png")]
    public async Task Files_have_the_right_type(string path, string type) => (await RequestAsync(path)).Type.IsEqualTo(type, path);

    private static string Find(string html, string pattern) => Regex.Match(html, pattern).Groups[1].Value;
}

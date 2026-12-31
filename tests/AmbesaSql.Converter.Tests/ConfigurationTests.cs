using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AmbesaSql.Converter.Tests;

public sealed partial class ConfigurationTests(RunningSite site) : IClassFixture<RunningSite>
{
    private const string CONFIGURATION_FILE = "staticwebapp.config.json";
    private const int MAXIMUM_CONFIGURATION_BYTES = 20 * 1024;

    public static TheoryData<string> Pages() => new(SitePages.All);

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Only_the_home_pages_run_the_converter_and_only_an_English_page_can_go_to_its_Spanish_one(string page)
    {
        string[] language = page.StartsWith("/es/", StringComparison.Ordinal)
            ? []
            : [$"<script src=\"/js/language.js\" data-spanish=\"/es{page}\">"];
        string[] converter = page == SitePages.HomeOf(page) ? ["<script src=\"/_framework/blazor.webassembly.js\">"] : [];
        string[] expectedScripts = [.. language, "<script type=\"application/ld+json\">", .. converter];
        HttpResponseMessage response = await site.Client.GetAsync(page);
        string html = await response.Content.ReadAsStringAsync();
        IEnumerable<string> scripts = ScriptPattern().Matches(html).Select(match => match.Value);

        Assert.Equal(expectedScripts, scripts);
        Assert.DoesNotContain(" style=", html, StringComparison.OrdinalIgnoreCase);
        Assert.StartsWith("default-src 'none'; script-src 'self' 'wasm-unsafe-eval';", response.Headers.GetValues("Content-Security-Policy").Single());
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task The_structured_data_says_what_the_page_says(string page)
    {
        string html = await site.Client.GetStringAsync(page);
        using JsonDocument data = JsonDocument.Parse(StructuredDataPattern().Match(html).Groups[1].Value);

        Assert.Contains($"<title>{data.RootElement.GetProperty("name").GetString()}</title>", html);
        Assert.Contains($"<meta name=\"description\" content=\"{data.RootElement.GetProperty("description").GetString()}\">", html);
        Assert.Equal(SitePages.PUBLIC_ADDRESS + page, data.RootElement.GetProperty("url").GetString());
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public async Task Search_engines_can_index_every_page(string page)
    {
        HttpResponseMessage response = await site.Client.GetAsync(page);
        string html = await response.Content.ReadAsStringAsync();
        string robots = await site.Client.GetStringAsync("/robots.txt");

        Assert.False(response.Headers.Contains("X-Robots-Tag"));
        Assert.DoesNotContain("noindex", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Disallow", robots);
    }

    [Theory]
    [InlineData("/missing")]
    [InlineData("/es/missing")]
    [InlineData("/staticwebapp.config.json")]
    public async Task What_does_not_exist_answers_404_with_its_page(string path)
    {
        HttpResponseMessage response = await site.Client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Page not found", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task The_start_of_the_application_is_always_asked_for_again()
    {
        HttpResponseMessage response = await site.Client.GetAsync("/_framework/blazor.webassembly.js");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("no-cache", response.Headers.CacheControl?.ToString());
    }

    [Fact]
    public void The_configuration_is_within_the_limit_of_Azure()
    {
        Assert.InRange(site.Files.GetFileInfo(CONFIGURATION_FILE).Length, 1, MAXIMUM_CONFIGURATION_BYTES);
    }

    [GeneratedRegex("<script[^>]*>")]
    private static partial Regex ScriptPattern();

    [GeneratedRegex("<script type=\"application/ld\\+json\">(.*?)</script>", RegexOptions.Singleline)]
    private static partial Regex StructuredDataPattern();
}

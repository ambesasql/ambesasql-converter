using Microsoft.Playwright;

namespace AmbesaSql.Converter.Tests;

[Trait("Category", "Browser")]
public sealed class BrowserLanguageTests(RunningSite site) : IClassFixture<RunningSite>
{
    [Theory]
    [InlineData("es-ES", null, "/schema?from=mail#part", "/es/schema?from=mail#part")]
    [InlineData("es-MX", "https://www.example.com/", "/", "/es/")]
    [InlineData("es-ES", "https://ambesasql.com/", "/schema", "/schema")]
    [InlineData("es-ES", "https://docs.ambesasql.com/", "/schema", "/schema")]
    [InlineData("fr-FR", null, "/schema", "/schema")]
    [InlineData("fr-FR", null, "/es/schema", "/es/schema")]
    public async Task A_visit_from_outside_sees_the_language_of_its_browser(string browserLanguage, string? comesFrom, string path, string expected)
    {
        using IPlaywright playwright = await Playwright.CreateAsync();
        await using IBrowser edge = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        IPage page = await edge.NewPageAsync(new BrowserNewPageOptions { Locale = browserLanguage });

        await page.GotoAsync(site.Address + path, new PageGotoOptions { Referer = comesFrom, WaitUntil = WaitUntilState.Commit });
        await page.WaitForURLAsync(address => address == site.Address + expected);

        Assert.Equal(site.Address + expected, page.Url);
    }

    [Fact]
    public async Task Whoever_chooses_English_stays_in_English()
    {
        using IPlaywright playwright = await Playwright.CreateAsync();
        await using IBrowser edge = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        IPage page = await edge.NewPageAsync(new BrowserNewPageOptions { Locale = "es-ES" });

        await page.GotoAsync(site.Address + "/es/schema");
        await page.Locator("a[hreflang='en']").First.ClickAsync();
        await page.WaitForURLAsync(address => address == site.Address + "/schema");
        await page.ReloadAsync();

        Assert.Equal(site.Address + "/schema", page.Url);
    }
}

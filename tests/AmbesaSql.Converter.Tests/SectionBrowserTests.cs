namespace AmbesaSql.Converter.Tests;

[Trait("Category", "Browser")]
public sealed class SectionBrowserTests(RunningBrowser browser) : IClassFixture<RunningBrowser>
{
    private static readonly int[] Widths = [1280, 390];

    public static TheoryData<string> Sections() => new(SitePages.Sections);

    [Theory]
    [MemberData(nameof(Sections))]
    public async Task Every_section_fits_the_window_and_does_not_download_the_converter(string page)
    {
        foreach (int width in Widths)
        {
            OpenedPage opened = await browser.OpenAsync(page, width, 900);

            Assert.False(await opened.OverflowsAsync());
            Assert.Empty(opened.Problems);
            Assert.DoesNotContain(opened.Requests, request => request.Url.Contains("/_framework/", StringComparison.Ordinal));
        }
    }
}

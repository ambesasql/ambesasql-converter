using System.Text.RegularExpressions;

namespace AmbesaSql.Converter.Tests;

public sealed partial class SectionTests(RunningSite site) : IClassFixture<RunningSite>
{
    private const string CURRENT_PAGE = " aria-current=\"page\"";

    public static TheoryData<string> Sections() => new(SitePages.Sections);

    [Theory]
    [MemberData(nameof(Sections))]
    public async Task Every_section_lists_the_converter_and_all_the_sections_and_marks_itself(string page)
    {
        string html = await site.Client.GetStringAsync(page);
        string home = SitePages.HomeOf(page);
        IEnumerable<string> expectedLinks = SitePages.EnglishSections.Select(section => home + section[1..]).Prepend(home);
        string[] lists = [.. ListPattern().Matches(html).Select(match => match.Value)];

        Assert.Equal(2, lists.Length);
        Assert.All(lists, list =>
        {
            Assert.Equal(expectedLinks, SitePages.LinksOf(list));
            Assert.Contains($"href=\"{page}\"{CURRENT_PAGE}", list);
            Assert.Equal(2, list.Split(CURRENT_PAGE).Length);
        });
    }

    [Theory]
    [MemberData(nameof(Sections))]
    public async Task The_home_page_links_to_every_section(string page)
    {
        string html = await site.Client.GetStringAsync(SitePages.HomeOf(page));

        Assert.Contains(page, SitePages.LinksOf(html));
    }

    [GeneratedRegex("<ul class=\"documentation-outline-list\">.*?</ul>", RegexOptions.Singleline)]
    private static partial Regex ListPattern();
}

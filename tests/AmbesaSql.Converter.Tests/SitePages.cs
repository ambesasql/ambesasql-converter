using System.Net;
using System.Text.RegularExpressions;

namespace AmbesaSql.Converter.Tests;

internal static partial class SitePages
{
    public const string PUBLIC_ADDRESS = "https://converter.ambesasql.com";

    public static readonly string[] EnglishSections = ["/schema", "/queries-and-writes", "/document-databases", "/routines-and-triggers", "/warnings"];

    public static readonly string[] English = ["/", .. EnglishSections];

    public static IEnumerable<string> All => English.Concat(English.Select(SpanishOf));

    public static IEnumerable<string> Sections => EnglishSections.Concat(EnglishSections.Select(SpanishOf));

    public static string HomeOf(string path) => path.StartsWith("/es/", StringComparison.Ordinal) ? "/es/" : "/";

    public static string SpanishOf(string englishPath) => "/es" + englishPath;

    public static IEnumerable<string> LinksOf(string html) =>
        LinkPattern().Matches(html).Select(match => WebUtility.HtmlDecode(match.Groups[1].Value));

    public static IEnumerable<string> HeadingLevelsOf(string html) =>
        HeadingPattern().Matches(html).Select(match => match.Groups[1].Value);

    [GeneratedRegex("(?:href|src)=\"([^\"]*)\"")]
    private static partial Regex LinkPattern();

    [GeneratedRegex("<h([1-6])[ >]")]
    private static partial Regex HeadingPattern();
}

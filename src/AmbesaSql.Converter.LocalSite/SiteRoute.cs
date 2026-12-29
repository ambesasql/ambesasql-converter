namespace AmbesaSql.Converter.LocalSite;

public sealed class SiteRoute
{
    private const string EXTENSIONS_START = "*.{";

    public string Route { get; init; } = "";

    public string? Redirect { get; init; }

    public int? StatusCode { get; init; }

    public Dictionary<string, string> Headers { get; init; } = [];

    public bool Matches(string path)
    {
        int extensionsStart = Route.IndexOf(EXTENSIONS_START, StringComparison.Ordinal);
        bool matches;
        if (extensionsStart >= 0)
        {
            string[] extensions = Route[(extensionsStart + EXTENSIONS_START.Length)..].TrimEnd('}').Split(',');
            matches = path.StartsWith(Route[..extensionsStart], StringComparison.OrdinalIgnoreCase)
                && extensions.Contains(Path.GetExtension(path).TrimStart('.'), StringComparer.OrdinalIgnoreCase);
        }
        else if (Route.EndsWith("/*", StringComparison.Ordinal))
        {
            matches = path.StartsWith(Route[..^1], StringComparison.OrdinalIgnoreCase);
        }
        else
        {
            matches = string.Equals(path, Route, StringComparison.OrdinalIgnoreCase);
        }

        return matches;
    }
}

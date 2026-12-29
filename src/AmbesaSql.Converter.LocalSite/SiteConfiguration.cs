using System.Text.Json;
using Microsoft.Extensions.FileProviders;

namespace AmbesaSql.Converter.LocalSite;

public sealed class SiteConfiguration
{
    public const string FILE_NAME = "staticwebapp.config.json";

    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    public List<SiteRoute> Routes { get; init; } = [];

    public Dictionary<string, string> GlobalHeaders { get; init; } = [];

    public Dictionary<string, string> MimeTypes { get; init; } = [];

    public static SiteConfiguration Read(IFileProvider siteFiles)
    {
        using Stream json = siteFiles.GetFileInfo(FILE_NAME).CreateReadStream();
        return JsonSerializer.Deserialize<SiteConfiguration>(json, Options)
            ?? throw new InvalidDataException($"{FILE_NAME} is empty.");
    }
}

using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace AmbesaSql.Converter.LocalSite;

public sealed class SiteFiles
{
    private readonly IFileProvider Files;
    private readonly FileExtensionContentTypeProvider ContentTypes = new();

    public SiteFiles(IFileProvider files, SiteConfiguration configuration)
    {
        Files = files;
        foreach (KeyValuePair<string, string> mimeType in configuration.MimeTypes)
        {
            ContentTypes.Mappings[mimeType.Key] = mimeType.Value;
        }
    }

    public IFileInfo NotFoundPage => Files.GetFileInfo("404.html");

    public IFileInfo? Find(string path)
    {
        string trimmedPath = path.TrimEnd('/');
        string[] candidates = [path, trimmedPath + ".html", trimmedPath + "/index.html"];

        return candidates
            .Select(candidate => Files.GetFileInfo(candidate))
            .FirstOrDefault(file => file.Exists && !file.IsDirectory);
    }

    public string ContentTypeOf(string fileName)
    {
        bool isKnown = ContentTypes.TryGetContentType(fileName, out string? contentType);
        string result = isKnown ? contentType! : "application/octet-stream";
        return result.StartsWith("text/", StringComparison.Ordinal) ? result + "; charset=utf-8" : result;
    }
}

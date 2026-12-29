using AmbesaSql.Converter.LocalSite.MarkdownPages;
using Microsoft.Extensions.FileProviders;

namespace AmbesaSql.Converter.LocalSite;

public sealed class LocalSiteServer : IAsyncDisposable
{
    private readonly WebApplication Application;

    private LocalSiteServer(WebApplication application, IFileProvider files)
    {
        Application = application;
        Files = files;
    }

    public IFileProvider Files { get; }

    public string Address => Application.Urls.First();

    /// <summary>Serves the converter as it was built or, with a folder, what dotnet publish left there.</summary>
    public static async Task<LocalSiteServer> StartAsync(string address, string? publishedFolder)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(LocalSiteServer).Assembly.GetName().Name,
            ContentRootPath = AppContext.BaseDirectory,
            EnvironmentName = Environments.Development
        });
        builder.WebHost.UseUrls(address);
        builder.Logging.SetMinimumLevel(LogLevel.Warning);

        WebApplication application = builder.Build();
        IFileProvider siteFiles = publishedFolder is null
            ? application.Environment.WebRootFileProvider
            : new PhysicalFileProvider(Path.GetFullPath(publishedFolder));
        SiteConfiguration configuration = SiteConfiguration.Read(siteFiles);
        SiteResponder responder = new(configuration, new SiteFiles(siteFiles, configuration), new SiteMarkdown(siteFiles));

        application.Run(responder.RespondAsync);
        await application.StartAsync();
        return new LocalSiteServer(application, siteFiles);
    }

    public Task WaitUntilStoppedAsync() => Application.WaitForShutdownAsync();

    public ValueTask DisposeAsync() => Application.DisposeAsync();
}

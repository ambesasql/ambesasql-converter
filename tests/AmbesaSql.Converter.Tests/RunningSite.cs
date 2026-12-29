using AmbesaSql.Converter.LocalSite;
using Microsoft.Extensions.FileProviders;

namespace AmbesaSql.Converter.Tests;

/// <summary>The site as it was built, or what dotnet publish left in the folder of the variable CONVERTER_PUBLISHED_FOLDER.</summary>
public sealed class RunningSite : IAsyncLifetime
{
    private const string PUBLISHED_FOLDER_VARIABLE = "CONVERTER_PUBLISHED_FOLDER";

    private LocalSiteServer? Server;

    public string Address => Server!.Address;

    public IFileProvider Files => Server!.Files;

    public HttpClient Client { get; } = new(new HttpClientHandler { AllowAutoRedirect = false });

    public async Task InitializeAsync()
    {
        string? publishedFolder = Environment.GetEnvironmentVariable(PUBLISHED_FOLDER_VARIABLE);
        Server = await LocalSiteServer.StartAsync("http://127.0.0.1:0", string.IsNullOrEmpty(publishedFolder) ? null : publishedFolder);
        Client.BaseAddress = new Uri(Server.Address);
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await Server!.DisposeAsync();
    }
}

using AmbesaSql.Converter.LocalSite;
using AmbesaSql.Converter.LocalSite.MarkdownPages;

const string LOCAL_ADDRESS = "https://localhost:7173";
const string WRITE_MARKDOWN = "markdown";
const string COPY_FOOTER = "footer";

if (args is [COPY_FOOTER])
{
    new FooterCopy(FooterCopy.FindPagesFolder(AppContext.BaseDirectory)).WriteAll();
    Console.WriteLine("Every page has the footer of the home page of its language.");
}
else if (args is [WRITE_MARKDOWN, string publishedFolder])
{
    SiteMarkdown.WriteIn(publishedFolder);
    Console.WriteLine($"The pages of {publishedFolder} are written in Markdown too.");
}
else
{
    await using LocalSiteServer server = await LocalSiteServer.StartAsync(LOCAL_ADDRESS, args.FirstOrDefault());
    Console.WriteLine($"The site is at {server.Address}. Press Ctrl+C to stop it.");
    await server.WaitUntilStoppedAsync();
}

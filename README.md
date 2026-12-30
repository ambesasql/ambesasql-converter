# AmbesaSQL® SQL converter

The site <https://converter.ambesasql.com>: it converts the SQL of SQL Server, PostgreSQL, MySQL, MariaDB, Oracle, SQLite, Cassandra, Cosmos DB, Couchbase, MongoDB and DynamoDB to AmbesaSQL®. It is a Blazor WebAssembly application: the SQL is converted in the browser and is not sent anywhere.

This repository needs nothing from any other. The conversion itself is in the package `AmbesaSql.Migration`.

| What | Where |
|---|---|
| The home page of each language, short, with the converter | `src/AmbesaSql.Converter/wwwroot/index.html` and `wwwroot/es/index.html` |
| What it converts, one page per subject, without the converter: `schema`, `queries-and-writes`, `document-databases`, `routines-and-triggers` and `warnings` | `wwwroot/*.html` and `wwwroot/es/*.html`; all of them carry the same list of links, twice, and a new page goes in that list, in the home page, in `sitemap.xml` and in `SitePages.cs` of the tests |
| The converter that runs inside the home page, and its texts | `src/AmbesaSql.Converter/Components` and `Localization` |
| The addresses of the other sites, the headers and the 404 page | `wwwroot/staticwebapp.config.json`; the pages link to `/to/docs/...`, `/to/ambesasql/...`, `/to/specifications` and `/to/legal`. Azure limits this file to 20 KB |
| The only script of our own: an English page opens in Spanish when the browser is in Spanish, unless the visitor comes from one of our sites, where the language is already chosen. It stores nothing | `wwwroot/js/language.js`; each English page says its Spanish one in `data-spanish` |
| The footer, the same in every AmbesaSQL® site | In the home page of each language; `dotnet run --project src/AmbesaSql.Converter.LocalSite -- footer` copies it to the others. Its groups and links are in `footer-en.txt` and `footer-es.txt`, next to the tests |
| Every page in Markdown, one file per language, at `/ai/pages-en.md` and `/ai/pages-es.md`. The search of ambesasql.com and the MCP server read them | Not in the repository: the publication writes them from the pages of `sitemap.xml`, with the argument `markdown <folder of the site>` of the program below |
| The program that shows the site on your machine | `src/AmbesaSql.Converter.LocalSite` |
| The tests | `tests/AmbesaSql.Converter.Tests` |
| `AmbesaSql.Migration` and `AmbesaSql.Entities`, until they are on nuget.org | `packages/` |

## On your machine

It needs the .NET 11 SDK. To see the site at `https://localhost:7173`, with the same addresses, redirects and headers as when it is published:

```
dotnet run --project src/AmbesaSql.Converter.LocalSite
```

The tests. Those of the category `Browser` need Microsoft Edge:

```
dotnet test
```

To check what will be published, which is trimmed and is not the same as what is built, publish it and give its folder to the site or to the tests:

```
dotnet publish src/AmbesaSql.Converter -c Release -o published
dotnet run --project src/AmbesaSql.Converter.LocalSite -- "$PWD/published/wwwroot"
CONVERTER_PUBLISHED_FOLDER=<full path of published/wwwroot> dotnet test
```

## Updating the converter library

Until the launch, its package is in `packages/`, always with version 1.0.0. After changing the library, pack it again in Release into that folder, and delete `ambesasql.migration` from the global packages folder of NuGet: without that, the build keeps the copy it already had.

## Publishing

Each push to the main branch publishes the application, runs the tests over the result and uploads it to Azure Static Web Apps (`.github/workflows/publish.yml`). The repository needs the secret `AZURE_STATIC_WEB_APPS_API_TOKEN_GRAY_ROCK_0B9C4F610`, the deployment token of the Static Web App.

## License

The source is visible, not free: you may read it, not use, change or redistribute it. See [LICENSE.md](LICENSE.md). The converter is used under the EULA ([EULA.txt](EULA.txt)).

© 2026 Sergi Ortiz Gómez. AmbesaSQL® is a registered trademark.

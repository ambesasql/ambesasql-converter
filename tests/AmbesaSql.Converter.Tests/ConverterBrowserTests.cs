using Microsoft.Playwright;

namespace AmbesaSql.Converter.Tests;

[Trait("Category", "Browser")]
public sealed class ConverterBrowserTests(RunningBrowser browser) : IClassFixture<RunningBrowser>
{
    private const string OVERFLOWS = "document.documentElement.scrollWidth > document.documentElement.clientWidth";
    private const string MYSQL_TABLES = """
        CREATE TABLE `customers` (
          `Id` int NOT NULL AUTO_INCREMENT,
          `Email` varchar(200) NOT NULL,
          PRIMARY KEY (`Id`),
          UNIQUE KEY `Email` (`Email`)
        ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
        CREATE TABLE `orders` (
          `Id` int NOT NULL AUTO_INCREMENT,
          `CustomerId` int NOT NULL,
          PRIMARY KEY (`Id`),
          CONSTRAINT `orders_ibfk_1` FOREIGN KEY (`CustomerId`) REFERENCES `customers` (`Id`)
        ) ENGINE=InnoDB;
        CREATE VIEW `recent_orders` AS SELECT * FROM `orders`;
        SELECT c.Email, COUNT(*) AS Orders FROM customers c JOIN orders o ON o.CustomerId = c.Id GROUP BY c.Id LIMIT 0, 5;
        """;
    private const string ORACLE_TABLE = """
        CREATE TABLE "STORE"."INVOICES" ("ID" NUMBER(10) PRIMARY KEY, "ISSUED_ON" DATE DEFAULT SYSDATE NOT NULL) ;
        """;

    private async Task<(IPage Page, List<string> Problems, List<IRequest> Requests)> OpenAsync(string path, int width, int height)
    {
        OpenedPage opened = await browser.OpenAsync(path, width, height);
        await opened.Page.Locator("#sql-converter-source").WaitForAsync();
        return (opened.Page, opened.Problems, opened.Requests);
    }

    [Theory]
    [InlineData("/", 1280)]
    [InlineData("/", 390)]
    [InlineData("/es/", 1280)]
    [InlineData("/es/", 390)]
    public async Task The_page_fits_the_window_and_loads_without_errors(string path, int width)
    {
        OpenedPage opened = await browser.OpenAsync(path, width, 900);
        await opened.Page.Locator("#sql-converter-source").WaitForAsync();

        Assert.False(await opened.OverflowsAsync());
        Assert.Empty(opened.Problems);
    }

    [Fact]
    public async Task The_copy_button_leaves_the_script_in_the_clipboard()
    {
        (IPage page, List<string> problems, List<IRequest> _) = await OpenAsync("/", 1280, 900);

        await page.FillAsync("#sql-converter-input", "SELECT TOP 5 Name FROM dbo.Customers");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "Copy", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "Copied", Exact = true }).WaitForAsync();
        string copied = await page.EvaluateAsync<string>("navigator.clipboard.readText()");

        Assert.Equal(script.Trim(), copied.ReplaceLineEndings("\n").Trim());
        Assert.Empty(problems);
    }

    [Theory]
    [InlineData("de-CH", "1’234.50")]
    [InlineData("nl-NL", "1.234,50")]
    [InlineData("ca-ES", "1.234,50")]
    [InlineData("pt-BR", "1.234,50")]
    public async Task Every_language_of_the_list_reads_the_money_with_its_own_format(string locale, string amount)
    {
        (IPage page, List<string> _, List<IRequest> _) = await OpenAsync("/", 1280, 900);

        await page.SelectOptionAsync("#sql-converter-source", "PostgreSql");
        await page.FillAsync("#sql-converter-input", $"CREATE TABLE public.t (id integer PRIMARY KEY, price money);\nINSERT INTO public.t VALUES (1, '{amount}');");
        await page.FillAsync("#sql-converter-locale", locale);
        await page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();

        Assert.Contains("VALUES (1, 1234.50)", script);
    }

    [Fact]
    public async Task The_converter_turns_the_sql_of_the_chosen_engine_into_ambesasql_with_its_warnings_without_sending_it()
    {
        (IPage page, List<string> problems, List<IRequest> requests) = await OpenAsync("/", 1280, 900);

        await page.SelectOptionAsync("#sql-converter-source", "MySql");
        await page.FillAsync("#sql-converter-input", MYSQL_TABLES);
        int requestsBeforeConverting = requests.Count;
        await page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();
        IReadOnlyList<string> warnings = await page.Locator(".sql-converter-warning").AllInnerTextsAsync();
        string? download = await page.Locator(".sql-converter-result a[download]").GetAttributeAsync("href");

        Assert.Contains("CustomerId ITEM NOT NULL REFERENCES customers", script);
        Assert.Contains("Email TEXT NOT NULL UNIQUE CHECK (CHAR_LENGTH(Email) <= 200)", script);
        Assert.Contains("CREATE VIEW recent_orders AS SELECT * FROM orders", script);
        Assert.Contains("GROUP BY c.Id LIMIT 5 OFFSET 0", script);
        Assert.DoesNotContain(warnings, warning => warning.Contains("was added to the GROUP BY"));
        Assert.StartsWith("data:application/sql;charset=utf-8,", download);
        Assert.Equal(requestsBeforeConverting, requests.Count);
        Assert.DoesNotContain(requests, request => request.Method != "GET" || request.Url.Contains("customers", StringComparison.OrdinalIgnoreCase));
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task On_a_phone_the_spanish_converter_gives_its_warnings_in_spanish_and_nothing_goes_off_the_screen()
    {
        (IPage page, List<string> problems, List<IRequest> _) = await OpenAsync("/es/", 390, 844);

        await page.SelectOptionAsync("#sql-converter-source", "Oracle");
        await page.FillAsync("#sql-converter-input", ORACLE_TABLE);
        await page.GetByRole(AriaRole.Button, new() { Name = "Convertir", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();
        IReadOnlyList<string> warnings = await page.Locator(".sql-converter-warning").AllInnerTextsAsync();
        bool overflows = await page.EvaluateAsync<bool>(OVERFLOWS);

        Assert.Contains("ISSUED_ON TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP", script);
        Assert.Contains(warnings, warning => warning.Contains("Convertido con una diferencia") && warning.Contains("Línea 1") && warning.Contains("el DATE de Oracle lleva la hora"));
        Assert.False(overflows);
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task The_source_language_reads_the_money_of_postgresql_and_one_that_does_not_exist_says_so()
    {
        (IPage page, List<string> problems, List<IRequest> _) = await OpenAsync("/es/", 390, 844);

        await page.SelectOptionAsync("#sql-converter-source", "PostgreSql");
        await page.FillAsync("#sql-converter-input", "CREATE TABLE public.t (id integer PRIMARY KEY, price money);\nINSERT INTO public.t VALUES (1, '1.234,50 €');");
        await page.FillAsync("#sql-converter-locale", "es-ES");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convertir", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();
        int suggestions = await page.Locator("#sql-converter-locales option").CountAsync();
        await page.FillAsync("#sql-converter-locale", "xx-NOPE");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convertir", Exact = true }).ClickAsync();
        string error = await page.Locator(".sql-converter-locale-error").InnerTextAsync();
        bool overflows = await page.EvaluateAsync<bool>(OVERFLOWS);

        Assert.Contains("VALUES (1, 1234.50)", script);
        Assert.True(suggestions > 5);
        Assert.Contains("xx-NOPE", error);
        Assert.False(overflows);
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task Sqlite_is_in_the_list_of_engines_and_its_schema_converts_in_the_browser()
    {
        (IPage page, List<string> problems, List<IRequest> _) = await OpenAsync("/", 1280, 900);

        string label = await page.Locator("#sql-converter-source option[value=Sqlite]").InnerTextAsync();
        await page.SelectOptionAsync("#sql-converter-source", "Sqlite");
        await page.FillAsync("#sql-converter-input", "CREATE TABLE Products (\n    Id INTEGER PRIMARY KEY,\n    Sku TEXT NOT NULL UNIQUE,\n    Price REAL NOT NULL\n);");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();
        IReadOnlyList<string> warnings = await page.Locator(".sql-converter-warning").AllInnerTextsAsync();

        Assert.Equal("SQLite", label.Trim());
        Assert.Contains("Id NUMBER:0 GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY", script);
        Assert.Contains(warnings, warning => warning.Contains("REAL is written as NUMBER:15"));
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task Cassandra_is_in_the_list_of_engines_and_its_schema_converts_in_the_browser()
    {
        (IPage page, List<string> problems, List<IRequest> _) = await OpenAsync("/", 1280, 900);

        string label = await page.Locator("#sql-converter-source option[value=Cassandra]").InnerTextAsync();
        await page.SelectOptionAsync("#sql-converter-source", "Cassandra");
        await page.FillAsync("#sql-converter-input", "CREATE TABLE store.products (\n    id int PRIMARY KEY,\n    tags set<text>,\n    specs map<text, text>\n);");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();
        IReadOnlyList<string> warnings = await page.Locator(".sql-converter-warning").AllInnerTextsAsync();

        Assert.Equal("Cassandra", label.Trim());
        Assert.Contains("tags TEXT ARRAY", script);
        Assert.Contains("specs JSON", script);
        Assert.Contains(warnings, warning => warning.Contains("map<text, text> is JSON"));
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task Cosmos_db_takes_a_block_for_each_container_and_its_documents_convert_in_the_browser_with_their_queries()
    {
        (IPage page, List<string> problems, List<IRequest> requests) = await OpenAsync("/es/", 1280, 900);
        int requestsBefore = requests.Count;

        string label = await page.Locator("#sql-converter-source option[value=CosmosDb]").InnerTextAsync();
        await page.SelectOptionAsync("#sql-converter-source", "CosmosDb");
        bool waits = await page.GetByRole(AriaRole.Button, new() { Name = "Convertir", Exact = true }).IsDisabledAsync();
        await page.FillAsync("#sql-converter-name-1", "orders");
        await page.FillAsync("#sql-converter-definition-1", "{\"id\": \"orders\", \"partitionKey\": {\"paths\": [\"/customerId\"]}}");
        await page.FillAsync("#sql-converter-documents-1", "[{\"id\": \"o1\", \"customerId\": \"c1\", \"lines\": [{\"sku\": \"KB-01\", \"quantity\": 2}], \"_ts\": 1794780156},\n {\"id\": \"o2\", \"customerId\": \"c2\", \"lines\": []}]");
        await page.GetByRole(AriaRole.Button, new() { Name = "Añadir contenedor", Exact = true }).ClickAsync();
        await page.FillAsync("#sql-converter-name-2", "customers");
        await page.FillAsync("#sql-converter-documents-2", "{\"id\": \"c1\", \"name\": \"Ana\"}");
        await page.FillAsync("#sql-converter-input", "SELECT o.id, l.sku FROM orders o JOIN l IN o.lines WHERE ARRAY_LENGTH(o.lines) > 0");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convertir", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();
        IReadOnlyList<string> lines = await page.Locator(".sql-converter-warning-line").AllInnerTextsAsync();

        Assert.Equal("Cosmos DB", label.Trim());
        Assert.True(waits);
        Assert.Contains("lines ARRAY NOT NULL REFERENCES orders_lines ON DELETE CASCADE ON UPDATE CASCADE,\n    PRIMARY KEY (customerId, id)", script);
        Assert.Contains("CREATE TABLE customers (\n    id TEXT PRIMARY KEY,\n    name TEXT NOT NULL\n)", script);
        Assert.Contains("SELECT o.id, l.sku FROM orders o CROSS JOIN UNNEST(o.lines) AS l WHERE CARDINALITY(o.lines) > 0", script);
        Assert.Contains("orders, definición, línea 1", lines);
        Assert.Contains("customers, documentos, línea 1", lines);
        Assert.Equal(requestsBefore, requests.Count);
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task Couchbase_takes_a_block_for_each_collection_with_its_indexes_and_the_documents_of_cbexport_and_converts_its_sql_plus_plus()
    {
        (IPage page, List<string> problems, List<IRequest> requests) = await OpenAsync("/", 1280, 900);
        int requestsBefore = requests.Count;

        string label = await page.Locator("#sql-converter-source option[value=Couchbase]").InnerTextAsync();
        await page.SelectOptionAsync("#sql-converter-source", "Couchbase");
        string title = await page.Locator(".sql-converter-containers-title").InnerTextAsync();
        await page.FillAsync("#sql-converter-name-1", "store.shop.orders");
        await page.FillAsync("#sql-converter-definition-1", "CREATE INDEX idx_orders_status ON `store`.`shop`.`orders`(`status`)");
        await page.FillAsync("#sql-converter-documents-1", "{\"DocumentKey\":\"o1\",\"DocumentScope\":\"shop\",\"DocumentCollection\":\"orders\",\"status\":\"paid\",\"total\":49.9}\n{\"DocumentKey\":\"o2\",\"DocumentScope\":\"shop\",\"DocumentCollection\":\"orders\",\"status\":\"shipped\",\"total\":120}");
        await page.FillAsync("#sql-converter-input", "SELECT META(o).id, o.total FROM store.shop.orders o WHERE o.status = $status AND o.total IS NOT MISSING");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();

        Assert.Equal("Couchbase", label.Trim());
        Assert.Equal("Collections", title.Trim());
        Assert.StartsWith("CREATE DATABASE store\n\nUSE store", script);
        Assert.Contains("CREATE TABLE orders (\n    DocumentKey TEXT PRIMARY KEY,", script);
        Assert.DoesNotContain("DocumentScope", script);
        Assert.Contains("CREATE INDEX idx_orders_status ON orders (status)", script);
        Assert.Contains("SELECT o.DocumentKey AS id, o.total FROM orders o WHERE o.status = @status AND o.total IS NOT NULL", script);
        Assert.Equal(requestsBefore, requests.Count);
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task MongoDb_takes_a_block_for_each_collection_with_its_definition_and_the_documents_of_mongoexport_and_converts_its_queries()
    {
        (IPage page, List<string> problems, List<IRequest> requests) = await OpenAsync("/", 1280, 900);
        int requestsBefore = requests.Count;

        string label = await page.Locator("#sql-converter-source option[value=MongoDb]").InnerTextAsync();
        await page.SelectOptionAsync("#sql-converter-source", "MongoDb");
        string title = await page.Locator(".sql-converter-containers-title").InnerTextAsync();
        await page.FillAsync("#sql-converter-name-1", "orders");
        await page.FillAsync("#sql-converter-definition-1", "db.orders.createIndex({ status: 1 }, { unique: false })");
        await page.FillAsync("#sql-converter-documents-1", "{\"_id\":{\"$oid\":\"65a1f0c2e4b0a1b2c3d4e600\"},\"status\":\"paid\",\"total\":{\"$numberDecimal\":\"49.90\"},\"tags\":[\"gift\"]}\n{\"_id\":{\"$oid\":\"65a1f0c2e4b0a1b2c3d4e601\"},\"status\":\"shipped\",\"total\":{\"$numberDecimal\":\"120.00\"},\"tags\":[]}");
        await page.FillAsync("#sql-converter-input", "db.orders.find({ status: 'paid', tags: 'gift' }, { total: 1 }).sort({ total: -1 });");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();

        Assert.Equal("MongoDB", label.Trim());
        Assert.Equal("Collections", title.Trim());
        Assert.Contains("CREATE TABLE orders (\n    _id TEXT PRIMARY KEY,\n    status TEXT NOT NULL,\n    total NUMBER:2 NOT NULL,", script);
        Assert.Contains("CREATE INDEX orders_status ON orders (status)", script);
        Assert.Contains("SELECT _id, total\nFROM orders\nWHERE (status = 'paid') AND (tags @> ARRAY['gift'])\nORDER BY total DESC", script);
        Assert.Equal(requestsBefore, requests.Count);
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task DynamoDb_takes_a_block_for_each_table_with_its_describe_table_and_the_items_of_scan_and_converts_its_partiql()
    {
        (IPage page, List<string> problems, List<IRequest> requests) = await OpenAsync("/", 1280, 900);
        int requestsBefore = requests.Count;

        string label = await page.Locator("#sql-converter-source option[value=DynamoDb]").InnerTextAsync();
        await page.SelectOptionAsync("#sql-converter-source", "DynamoDb");
        string title = await page.Locator(".sql-converter-containers-title").InnerTextAsync();
        await page.FillAsync("#sql-converter-name-1", "Orders");
        await page.FillAsync("#sql-converter-definition-1", "{\"Table\": {\"TableName\": \"Orders\", \"KeySchema\": [{\"AttributeName\": \"CustomerId\", \"KeyType\": \"HASH\"}, {\"AttributeName\": \"OrderId\", \"KeyType\": \"RANGE\"}]}}");
        await page.FillAsync("#sql-converter-documents-1", "{\"Items\": [{\"CustomerId\": {\"S\": \"c1\"}, \"OrderId\": {\"N\": \"1\"}, \"Total\": {\"N\": \"49.90\"}, \"Tags\": {\"SS\": [\"gift\"]}}, {\"CustomerId\": {\"S\": \"c2\"}, \"OrderId\": {\"N\": \"2\"}, \"Total\": {\"N\": \"120.25\"}, \"Tags\": {\"SS\": [\"urgent\"]}}]}");
        await page.FillAsync("#sql-converter-input", "SELECT OrderId, Total FROM \"Orders\" WHERE contains(Tags, 'gift') AND Total > 10");
        await page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true }).ClickAsync();
        string script = await page.Locator(".sql-converter-result .code-block-body").InnerTextAsync();

        Assert.Equal("DynamoDB", label.Trim());
        Assert.Equal("Tables", title.Trim());
        Assert.Contains("CREATE TABLE Orders (\n    CustomerId TEXT,\n    OrderId NUMBER:0,\n    Tags TEXT ARRAY NOT NULL,\n    Total NUMBER:2 NOT NULL,\n    PRIMARY KEY (CustomerId, OrderId)\n)", script);
        Assert.Contains("SELECT OrderId, Total FROM Orders WHERE (Tags @> ARRAY['gift']) AND Total > 10", script);
        Assert.Equal(requestsBefore, requests.Count);
        Assert.True(problems.Count == 0, string.Join(" | ", problems));
    }

    [Fact]
    public async Task The_button_waits_for_the_sql_and_a_script_with_nothing_to_convert_says_so()
    {
        (IPage page, List<string> _, List<IRequest> _) = await OpenAsync("/", 1280, 900);
        ILocator convert = page.GetByRole(AriaRole.Button, new() { Name = "Convert", Exact = true });

        bool disabledWhenEmpty = await convert.IsDisabledAsync();
        await page.FillAsync("#sql-converter-input", "SET NOCOUNT ON\nGO");
        await convert.ClickAsync();
        string empty = await page.Locator(".sql-converter-empty").InnerTextAsync();

        Assert.True(disabledWhenEmpty);
        Assert.Equal("Nothing to convert: the script has no tables, queries, writes or views.", empty);
    }
}

namespace AmbesaSql.Converter.Localization;

public static class SqlConverterTexts
{
    public static readonly SqlConverterText English = new()
    {
        SourceLabel = "Source engine",
        LocaleLabel = "Source language",
        LocaleHint = "The language the source database writes its amounts in (the lc_monetary of PostgreSQL), with the names of the LOCALE of CREATE DATABASE: es-ES, en-US. Empty, the invariant culture. It should be the language of your AmbesaSQL® database.",
        LocaleNotFoundFormat = "The language {0} does not exist: write a name such as es-ES or en-US, or leave it empty.",
        InputLabel = "The SQL to convert",
        InputHint = "Paste the schema as the tool of your engine writes it (SSMS, pg_dump, mysqldump, DBMS_METADATA, sqlite3 .schema, cqlsh DESCRIBE KEYSPACE), queries, writes or a whole script. It stays in your browser: nothing is sent anywhere.",
        Convert = "Convert",
        ResultLabel = "AmbesaSQL® script",
        NothingToConvert = "Nothing to convert: the script has no tables, queries, writes or views.",
        Copy = "Copy",
        Copied = "Copied",
        CopyFailed = "Could not copy",
        Download = "Download",
        WarningsTitle = "Warnings",
        NoWarnings = "Nothing to warn about: everything was converted as it was.",
        NotConverted = "Not converted",
        ConvertedWithDifference = "Converted with a difference",
        Recommendation = "Recommendation",
        LineFormat = "Line {0}",
        DocumentsLabel = "Its documents",
        RemoveBlock = "Remove",
        QueriesLabel = "The queries of the application",
        CosmosDb = new()
        {
            BlocksTitle = "Containers",
            BlockName = "Name of the container",
            DefaultName = "container",
            DefinitionLabel = "Its definition (az cosmosdb sql container show)",
            DocumentsHint = "The array of documents that Data Explorer or dt exports, one document per line, or the pages of a query of the SDK. A sample of about 1000 is enough: the types of the columns are taken from them.",
            AddBlock = "Add a container",
            QueriesHint = "One after another, with the name of the container after FROM (FROM orders c). They stay in your browser: nothing is sent anywhere."
        },
        Couchbase = new()
        {
            BlocksTitle = "Collections",
            BlockName = "Name of the collection (bucket.scope.collection, or the bucket alone if it has no collections)",
            DefaultName = "collection",
            DefinitionLabel = "Its indexes (the CREATE INDEX of the Web Console, or the JSON of cbq: SELECT RAW i.metadata.definition FROM system:indexes AS i)",
            DocumentsHint = "What cbexport json writes with --include-key DocumentKey --scope-field DocumentScope --collection-field DocumentCollection, one document per line (-f lines) or in a list (-f list). A sample of about 1000 is enough (head -n 1000 of -f lines): the types of the columns are taken from them.",
            AddBlock = "Add a collection",
            QueriesHint = "The SQL++ of the application, one statement after another, with the collection after FROM (FROM store.shop.orders o). They stay in your browser: nothing is sent anywhere."
        },
        MongoDb = new()
        {
            BlocksTitle = "Collections",
            BlockName = "Name of the collection",
            DefaultName = "collection",
            DefinitionLabel = "Its definition (what mongosh prints of db.getCollectionInfos() and getIndexes(), or the createCollection and createIndex of the application)",
            DocumentsHint = "What mongoexport writes (Extended JSON, one document per line or --jsonArray), or what mongosh prints of find(). A sample of about 1000 is enough (--limit 1000): the types of the columns are taken from them and from the $jsonSchema.",
            AddBlock = "Add a collection",
            QueriesHint = "The queries of the application as mongosh writes them, one after another: db.orders.find({...}), db.orders.aggregate([...]), insertOne, updateMany, deleteOne... They stay in your browser: nothing is sent anywhere."
        },
        DynamoDb = new()
        {
            BlocksTitle = "Tables",
            BlockName = "Name of the table",
            DefaultName = "table",
            DefinitionLabel = "Its definition (what aws dynamodb describe-table writes, and after it what describe-time-to-live writes)",
            DocumentsHint = "Its items in DynamoDB JSON: what aws dynamodb scan writes (also several pages), what execute-statement writes, or the lines of an export to S3. A sample of about 1000 is enough (--max-items 1000): the types of the columns are taken from them.",
            AddBlock = "Add a table",
            QueriesHint = "The statements of PartiQL of the application, one after another: SELECT ... FROM \"Orders\" WHERE ..., INSERT INTO \"Orders\" VALUE {...}, UPDATE ... REMOVE, DELETE... They stay in your browser: nothing is sent anywhere."
        },
        DefinitionLineFormat = "{0}, definition, line {1}",
        DocumentsLineFormat = "{0}, documents, line {1}"
    };

    public static readonly SqlConverterText Spanish = new()
    {
        SourceLabel = "Motor de origen",
        LocaleLabel = "Idioma del origen",
        LocaleHint = "El idioma en que la base de origen escribe sus importes (el lc_monetary de PostgreSQL), con los nombres del LOCALE de CREATE DATABASE: es-ES, en-US. Vacío, la cultura invariante. Debería ser el de tu base de AmbesaSQL®.",
        LocaleNotFoundFormat = "El idioma {0} no existe: escribe un nombre como es-ES o en-US, o déjalo vacío.",
        InputLabel = "El SQL que quieres convertir",
        InputHint = "Pega el esquema tal como lo saca la herramienta de tu motor (SSMS, pg_dump, mysqldump, DBMS_METADATA, sqlite3 .schema, cqlsh DESCRIBE KEYSPACE), consultas, escrituras o un guion entero. Se queda en tu navegador: no se envía a ninguna parte.",
        Convert = "Convertir",
        ResultLabel = "Guion de AmbesaSQL®",
        NothingToConvert = "Nada que convertir: el guion no tiene tablas, consultas, escrituras ni vistas.",
        Copy = "Copiar",
        Copied = "Copiado",
        CopyFailed = "No se pudo copiar",
        Download = "Descargar",
        WarningsTitle = "Avisos",
        NoWarnings = "Nada que avisar: todo se ha convertido tal cual.",
        NotConverted = "No convertido",
        ConvertedWithDifference = "Convertido con una diferencia",
        Recommendation = "Recomendación",
        LineFormat = "Línea {0}",
        DocumentsLabel = "Sus documentos",
        RemoveBlock = "Quitar",
        QueriesLabel = "Las consultas de la aplicación",
        CosmosDb = new()
        {
            BlocksTitle = "Contenedores",
            BlockName = "Nombre del contenedor",
            DefaultName = "container",
            DefinitionLabel = "Su definición (az cosmosdb sql container show)",
            DocumentsHint = "El array de documentos que exporta el explorador de datos o dt, un documento por línea, o las páginas de una consulta del SDK. Basta una muestra de unos 1000: los tipos de las columnas salen de ellos.",
            AddBlock = "Añadir contenedor",
            QueriesHint = "Una detrás de otra, con el nombre del contenedor detrás de FROM (FROM orders c). Se quedan en tu navegador: no se envían a ninguna parte."
        },
        Couchbase = new()
        {
            BlocksTitle = "Colecciones",
            BlockName = "Nombre de la colección (bucket.scope.collection, o el bucket solo si no tiene colecciones)",
            DefaultName = "collection",
            DefinitionLabel = "Sus índices (los CREATE INDEX de la consola web, o el JSON de cbq: SELECT RAW i.metadata.definition FROM system:indexes AS i)",
            DocumentsHint = "Lo que escribe cbexport json con --include-key DocumentKey --scope-field DocumentScope --collection-field DocumentCollection, un documento por línea (-f lines) o en una lista (-f list). Basta una muestra de unos 1000 (head -n 1000 de -f lines): los tipos de las columnas salen de ellos.",
            AddBlock = "Añadir colección",
            QueriesHint = "El SQL++ de la aplicación, una sentencia detrás de otra, con la colección detrás de FROM (FROM store.shop.orders o). Se quedan en tu navegador: no se envían a ninguna parte."
        },
        MongoDb = new()
        {
            BlocksTitle = "Colecciones",
            BlockName = "Nombre de la colección",
            DefaultName = "collection",
            DefinitionLabel = "Su definición (lo que imprime mongosh de db.getCollectionInfos() y getIndexes(), o los createCollection y createIndex de la aplicación)",
            DocumentsHint = "Lo que escribe mongoexport (JSON extendido, un documento por línea o --jsonArray), o lo que imprime mongosh de find(). Basta una muestra de unos 1000 (--limit 1000): los tipos de las columnas salen de ellos y del $jsonSchema.",
            AddBlock = "Añadir colección",
            QueriesHint = "Las consultas de la aplicación como las escribe mongosh, una detrás de otra: db.orders.find({...}), db.orders.aggregate([...]), insertOne, updateMany, deleteOne... Se quedan en tu navegador: no se envían a ninguna parte."
        },
        DynamoDb = new()
        {
            BlocksTitle = "Tablas",
            BlockName = "Nombre de la tabla",
            DefaultName = "table",
            DefinitionLabel = "Su definición (lo que escribe aws dynamodb describe-table, y detrás lo que escribe describe-time-to-live)",
            DocumentsHint = "Sus elementos en DynamoDB JSON: lo que escribe aws dynamodb scan (también varias páginas), lo que escribe execute-statement, o las líneas de una exportación a S3. Basta una muestra de unos 1000 (--max-items 1000): los tipos de las columnas salen de ellos.",
            AddBlock = "Añadir tabla",
            QueriesHint = "Las sentencias de PartiQL de la aplicación, una detrás de otra: SELECT ... FROM \"Orders\" WHERE ..., INSERT INTO \"Orders\" VALUE {...}, UPDATE ... REMOVE, DELETE... Se quedan en tu navegador: no se envían a ninguna parte."
        },
        DefinitionLineFormat = "{0}, definición, línea {1}",
        DocumentsLineFormat = "{0}, documentos, línea {1}"
    };
}

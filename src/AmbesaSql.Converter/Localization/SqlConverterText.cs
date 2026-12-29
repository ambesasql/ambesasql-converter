namespace AmbesaSql.Converter.Localization;

/// <summary>
/// The texts of the SQL converter in one language.
/// </summary>
public sealed class SqlConverterText
{
    public required string SourceLabel { get; init; }

    public required string LocaleLabel { get; init; }

    public required string LocaleHint { get; init; }

    public required string LocaleNotFoundFormat { get; init; }

    public required string InputLabel { get; init; }

    public required string InputHint { get; init; }

    public required string Convert { get; init; }

    public required string ResultLabel { get; init; }

    public required string NothingToConvert { get; init; }

    public required string Copy { get; init; }

    public required string Copied { get; init; }

    public required string CopyFailed { get; init; }

    public required string Download { get; init; }

    public required string WarningsTitle { get; init; }

    public required string NoWarnings { get; init; }

    public required string NotConverted { get; init; }

    public required string ConvertedWithDifference { get; init; }

    public required string Recommendation { get; init; }

    public required string LineFormat { get; init; }

    public required string DocumentsLabel { get; init; }

    public required string RemoveBlock { get; init; }

    public required string QueriesLabel { get; init; }

    public required DocumentSourceText CosmosDb { get; init; }

    public required DocumentSourceText Couchbase { get; init; }

    public required DocumentSourceText MongoDb { get; init; }

    public required DocumentSourceText DynamoDb { get; init; }

    public required string DefinitionLineFormat { get; init; }

    public required string DocumentsLineFormat { get; init; }
}

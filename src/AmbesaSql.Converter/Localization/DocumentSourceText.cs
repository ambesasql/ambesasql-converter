namespace AmbesaSql.Converter.Localization;

/// <summary>
/// The texts of the blocks of a document database in the SQL converter: what each engine calls its collections, its definition
/// and the tool that exports its documents.
/// </summary>
public sealed class DocumentSourceText
{
    public required string BlocksTitle { get; init; }

    public required string BlockName { get; init; }

    public required string DefaultName { get; init; }

    public required string DefinitionLabel { get; init; }

    public required string DocumentsHint { get; init; }

    public required string AddBlock { get; init; }

    public required string QueriesHint { get; init; }
}

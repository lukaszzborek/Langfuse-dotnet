namespace zborek.Langfuse.Models.Prompt;

/// <summary>
///     Request parameters for the cursor-paginated v3 prompt list.
/// </summary>
public class PromptListV3Request
{
    /// <summary>
    ///     Filter by prompt name.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    ///     Filter by label.
    /// </summary>
    public string? Label { get; set; }

    /// <summary>
    ///     Filter by tag.
    /// </summary>
    public string? Tag { get; set; }

    /// <summary>
    ///     Only include prompts that have this version number.
    /// </summary>
    public int? Version { get; set; }

    /// <summary>
    ///     Cursor from the previous response's <see cref="PromptMetaListV3Meta.Cursor" />. Omit for the first page.
    /// </summary>
    public string? Cursor { get; set; }

    /// <summary>
    ///     Items per page, between 1 and 100. The API defaults to 10.
    /// </summary>
    public int? Limit { get; set; }

    /// <summary>
    ///     Only include prompt versions created or updated on or after this time.
    /// </summary>
    public DateTime? FromUpdatedAt { get; set; }

    /// <summary>
    ///     Only include prompt versions created or updated before this time.
    /// </summary>
    public DateTime? ToUpdatedAt { get; set; }

    /// <summary>
    ///     JSON string containing an array of filter conditions, combined with AND. When provided, this takes
    ///     precedence over name, version, label, tag, fromUpdatedAt and toUpdatedAt. Filters select prompts with at
    ///     least one matching version.
    ///     Example: [{"type":"string","column":"name","operator":"starts with","value":"tools/"}]
    /// </summary>
    public string? Filter { get; set; }
}

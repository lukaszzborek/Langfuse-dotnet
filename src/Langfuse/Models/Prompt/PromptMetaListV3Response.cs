using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Prompt;

/// <summary>
///     Cursor-paginated page of prompts returned by the v3 prompt list.
/// </summary>
public class PromptMetaListV3Response
{
    /// <summary>
    ///     Prompts on this page.
    /// </summary>
    [JsonPropertyName("data")]
    public List<PromptMetaV3> Data { get; set; } = [];

    /// <summary>
    ///     Pagination metadata.
    /// </summary>
    [JsonPropertyName("meta")]
    public PromptMetaListV3Meta Meta { get; set; } = new();
}

/// <summary>
///     Pagination metadata of the v3 prompt list.
/// </summary>
public class PromptMetaListV3Meta
{
    /// <summary>
    ///     Items per page used for this response.
    /// </summary>
    [JsonPropertyName("limit")]
    public int Limit { get; set; }

    /// <summary>
    ///     Opaque cursor for the next page. Null when there is no next page.
    /// </summary>
    [JsonPropertyName("cursor")]
    public string? Cursor { get; set; }
}

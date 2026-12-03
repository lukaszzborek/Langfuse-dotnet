using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     Paginated response containing SCIM groups.
/// </summary>
public class PaginatedScimGroups
{
    /// <summary>
    ///     SCIM schema URIs for this response.
    /// </summary>
    [JsonPropertyName("schemas")]
    public List<string> Schemas { get; set; } = new();

    /// <summary>
    ///     Total number of results available.
    /// </summary>
    [JsonPropertyName("totalResults")]
    public int TotalResults { get; set; }

    /// <summary>
    ///     1-based index of the first result returned.
    /// </summary>
    [JsonPropertyName("startIndex")]
    public int StartIndex { get; set; }

    /// <summary>
    ///     Number of items per page.
    /// </summary>
    [JsonPropertyName("itemsPerPage")]
    public int ItemsPerPage { get; set; }

    /// <summary>
    ///     List of SCIM group resources.
    /// </summary>
    [JsonPropertyName("Resources")]
    public List<ScimGroup> Resources { get; set; } = new();
}

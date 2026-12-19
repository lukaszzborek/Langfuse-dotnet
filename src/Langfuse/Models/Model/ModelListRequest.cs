using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Model;

/// <summary>
///     Request parameters for listing models.
/// </summary>
public class ModelListRequest
{
    /// <summary>
    ///     Page number, starts at 1.
    /// </summary>
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    /// <summary>
    ///     Limit of items per page.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    /// <summary>
    ///     Only return models with this scope. Returns all visible scopes when null.
    /// </summary>
    [JsonPropertyName("scope")]
    public ModelScope? Scope { get; set; }
}
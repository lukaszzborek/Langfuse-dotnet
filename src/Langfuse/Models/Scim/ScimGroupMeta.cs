using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     Metadata about a SCIM group resource.
/// </summary>
public class ScimGroupMeta
{
    /// <summary>
    ///     Type of the resource.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public string ResourceType { get; set; } = string.Empty;

    /// <summary>
    ///     Timestamp when the group was created.
    /// </summary>
    [JsonPropertyName("created")]
    public string Created { get; set; } = string.Empty;

    /// <summary>
    ///     Timestamp when the group was last modified.
    /// </summary>
    [JsonPropertyName("lastModified")]
    public string LastModified { get; set; } = string.Empty;

    /// <summary>
    ///     URI of the group resource.
    /// </summary>
    [JsonPropertyName("location")]
    public string Location { get; set; } = string.Empty;
}

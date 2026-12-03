using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     Represents a SCIM group resource.
/// </summary>
public class ScimGroup
{
    /// <summary>
    ///     SCIM schema URIs for this group resource.
    /// </summary>
    [JsonPropertyName("schemas")]
    public List<string> Schemas { get; set; } = new();

    /// <summary>
    ///     Unique identifier of the group.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     Display name of the group.
    /// </summary>
    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    ///     Identifier of the group in the identity provider.
    /// </summary>
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; set; }

    /// <summary>
    ///     Members of the group. <c>null</c> when <c>excludedAttributes=members</c> is set.
    /// </summary>
    [JsonPropertyName("members")]
    public List<ScimGroupMember>? Members { get; set; }

    /// <summary>
    ///     Metadata about the group resource.
    /// </summary>
    [JsonPropertyName("meta")]
    public ScimGroupMeta Meta { get; set; } = new();
}

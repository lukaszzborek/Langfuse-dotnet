using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     Request to create or replace a SCIM group.
/// </summary>
public class ScimGroupRequest
{
    /// <summary>
    ///     SCIM schema URIs for the group resource.
    /// </summary>
    [JsonPropertyName("schemas")]
    public List<string>? Schemas { get; set; }

    /// <summary>
    ///     Display name of the group.
    /// </summary>
    [JsonPropertyName("displayName")]
    public required string DisplayName { get; set; }

    /// <summary>
    ///     Identifier of the group in the identity provider. Unique within the organization.
    /// </summary>
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; set; }

    /// <summary>
    ///     Users to add to the group. Each user must be a member of the organization.
    /// </summary>
    [JsonPropertyName("members")]
    public List<ScimGroupMemberReference>? Members { get; set; }
}

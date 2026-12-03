using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     Request to replace a user's organization membership via SCIM.
/// </summary>
public class ReplaceScimUserRequest
{
    /// <summary>
    ///     SCIM schema URIs. Must include <c>urn:ietf:params:scim:schemas:core:2.0:User</c>.
    /// </summary>
    [JsonPropertyName("schemas")]
    public List<string> Schemas { get; set; } = new() { "urn:ietf:params:scim:schemas:core:2.0:User" };

    /// <summary>
    ///     <c>true</c> adds the user to the organization, <c>false</c> removes them.
    /// </summary>
    [JsonPropertyName("active")]
    public bool? Active { get; set; }

    /// <summary>
    ///     Organization role to apply. Only the first entry is used.
    ///     One of OWNER, ADMIN, MEMBER, VIEWER, NONE, AI_GATEWAY.
    /// </summary>
    [JsonPropertyName("roles")]
    public List<string>? Roles { get; set; }
}

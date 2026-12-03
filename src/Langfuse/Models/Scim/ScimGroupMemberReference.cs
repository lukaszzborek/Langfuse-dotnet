using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     Reference to a user in a SCIM group request.
/// </summary>
public class ScimGroupMemberReference
{
    /// <summary>
    ///     SCIM user ID.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value { get; set; }
}

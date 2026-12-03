using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     Member of a SCIM group.
/// </summary>
public class ScimGroupMember
{
    /// <summary>
    ///     SCIM user ID.
    /// </summary>
    [JsonPropertyName("value")]
    public string Value { get; set; } = string.Empty;

    /// <summary>
    ///     User's email address.
    /// </summary>
    [JsonPropertyName("display")]
    public string? Display { get; set; }

    /// <summary>
    ///     URI of the user resource.
    /// </summary>
    [JsonPropertyName("$ref")]
    public string Ref { get; set; } = string.Empty;

    /// <summary>
    ///     Member type, for example <c>User</c>.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
}

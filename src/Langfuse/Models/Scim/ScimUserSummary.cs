using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     SCIM user returned by a replace (PUT) request. It has no name and no email addresses.
/// </summary>
public class ScimUserSummary
{
    /// <summary>
    ///     SCIM schema URIs for this user resource.
    /// </summary>
    [JsonPropertyName("schemas")]
    public List<string> Schemas { get; set; } = new();

    /// <summary>
    ///     Unique identifier of the user.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     Username (typically the email address).
    /// </summary>
    [JsonPropertyName("userName")]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    ///     Metadata about the user resource.
    /// </summary>
    [JsonPropertyName("meta")]
    public ScimMeta Meta { get; set; } = new();
}

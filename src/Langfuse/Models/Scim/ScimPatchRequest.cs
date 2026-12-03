using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     SCIM PatchOp request used to update users and groups.
/// </summary>
public class ScimPatchRequest
{
    /// <summary>
    ///     SCIM schema URIs. Must include <c>urn:ietf:params:scim:api:messages:2.0:PatchOp</c>.
    /// </summary>
    [JsonPropertyName("schemas")]
    public List<string> Schemas { get; set; } = new() { "urn:ietf:params:scim:api:messages:2.0:PatchOp" };

    /// <summary>
    ///     Patch operations to apply in order.
    /// </summary>
    [JsonPropertyName("Operations")]
    public required List<ScimPatchOperation> Operations { get; set; }
}

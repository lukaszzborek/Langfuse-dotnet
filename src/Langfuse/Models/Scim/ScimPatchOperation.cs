using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Scim;

/// <summary>
///     Single operation of a SCIM PatchOp request.
/// </summary>
public class ScimPatchOperation
{
    /// <summary>
    ///     Operation type: <c>add</c>, <c>remove</c> or <c>replace</c>.
    /// </summary>
    [JsonPropertyName("op")]
    public required string Op { get; set; }

    /// <summary>
    ///     Attribute path the operation targets, for example <c>members</c> or <c>members[value eq "userId"]</c>.
    /// </summary>
    [JsonPropertyName("path")]
    public string? Path { get; set; }

    /// <summary>
    ///     Value of the operation. Its shape depends on the operation and path.
    /// </summary>
    [JsonPropertyName("value")]
    public object? Value { get; set; }
}

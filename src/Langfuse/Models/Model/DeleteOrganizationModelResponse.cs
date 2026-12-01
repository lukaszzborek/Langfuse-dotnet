using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Model;

/// <summary>
///     Response returned after deleting an organization model.
/// </summary>
public class DeleteOrganizationModelResponse
{
    /// <summary>
    ///     Confirmation message.
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

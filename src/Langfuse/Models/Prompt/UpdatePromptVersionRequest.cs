using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Prompt;

/// <summary>
///     Request to change the labels of a prompt version. Labels are unique across versions, and the "latest" label is
///     reserved and managed by Langfuse.
/// </summary>
public class UpdatePromptVersionRequest
{
    /// <summary>
    ///     Labels to add to the prompt version.
    /// </summary>
    [JsonPropertyName("newLabels")]
    public List<string>? NewLabels { get; set; }

    /// <summary>
    ///     Labels to remove from the prompt version.
    /// </summary>
    [JsonPropertyName("removeLabels")]
    public List<string>? RemoveLabels { get; set; }
}

using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Prompt;

/// <summary>
///     A prompt with its latest and production version. The fields always describe the latest and the production
///     version, even when filters matched other versions. Use <c>GetPromptAsync</c> for a version's content and
///     config.
/// </summary>
public class PromptMetaV3
{
    /// <summary>
    ///     Name of the prompt.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    ///     Whether the latest version is a text or chat prompt.
    /// </summary>
    [JsonPropertyName("type")]
    public PromptType Type { get; set; }

    /// <summary>
    ///     Tags of the prompt. Tags are shared across all versions.
    /// </summary>
    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = [];

    /// <summary>
    ///     Latest version number.
    /// </summary>
    [JsonPropertyName("latestVersion")]
    public int LatestVersion { get; set; }

    /// <summary>
    ///     Creation time of the latest version.
    /// </summary>
    [JsonPropertyName("latestVersionCreatedAt")]
    public DateTime LatestVersionCreatedAt { get; set; }

    /// <summary>
    ///     Version assigned the production label, or null when no version has it.
    /// </summary>
    [JsonPropertyName("productionVersion")]
    public int? ProductionVersion { get; set; }

    /// <summary>
    ///     Creation time of the production version, or null when no version has the production label.
    /// </summary>
    [JsonPropertyName("productionVersionCreatedAt")]
    public DateTime? ProductionVersionCreatedAt { get; set; }
}

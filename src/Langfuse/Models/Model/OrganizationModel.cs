using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Model;

/// <summary>
///     Model definition used to calculate the USD cost of observations in the organization's projects.
/// </summary>
public class OrganizationModel
{
    /// <summary>
    ///     Unique identifier of the model definition.
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    /// <summary>
    ///     <see cref="ModelScope.Organization" /> for the organization's own models, <see cref="ModelScope.Langfuse" />
    ///     for the read-only models Langfuse maintains. Never <see cref="ModelScope.Project" />.
    /// </summary>
    [JsonPropertyName("scope")]
    public ModelScope Scope { get; set; }

    /// <summary>
    ///     Name of the model. Unique within the organization.
    /// </summary>
    [JsonPropertyName("modelName")]
    public string ModelName { get; set; } = string.Empty;

    /// <summary>
    ///     Postgres regex matched against the model of an observation.
    /// </summary>
    [JsonPropertyName("matchPattern")]
    public string MatchPattern { get; set; } = string.Empty;

    /// <summary>
    ///     Pricing tiers, ordered by priority.
    /// </summary>
    [JsonPropertyName("pricingTiers")]
    public List<PricingTier> PricingTiers { get; set; } = [];

    /// <summary>
    ///     Timestamp when the model was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    ///     Timestamp when the model was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

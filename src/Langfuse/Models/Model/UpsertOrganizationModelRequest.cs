using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Model;

/// <summary>
///     The complete definition of an organization model. The API rejects the legacy flat price, unit, start date
///     and tokenizer fields.
/// </summary>
public class UpsertOrganizationModelRequest
{
    /// <summary>
    ///     Name of the model, at most 255 characters and not blank. Identifies the model to create or replace,
    ///     matched exactly, including case and surrounding whitespace.
    /// </summary>
    [JsonPropertyName("modelName")]
    public required string ModelName { get; set; }

    /// <summary>
    ///     Postgres regex matched against the model of an observation, at most 1,000 characters. Anchor it, for
    ///     example <c>(?i)^(openai/)?gpt-4o$</c>.
    /// </summary>
    [JsonPropertyName("matchPattern")]
    public required string MatchPattern { get; set; }

    /// <summary>
    ///     At most 50 tiers. Exactly one tier is the default, with priority 0 and no conditions; every other tier
    ///     has at least one condition. Every tier prices the same usage keys as the default tier. Prices are in USD
    ///     per single unit of the usage key.
    /// </summary>
    [JsonPropertyName("pricingTiers")]
    public required List<PricingTierInput> PricingTiers { get; set; }
}

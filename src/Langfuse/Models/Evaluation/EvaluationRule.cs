using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     Live evaluation rule for incoming observations, or traces for trace rules. A rule determines which evaluators
///     should be used, which observations (or traces) should trigger scoring, how often scoring should run, and which observation fields
///     should populate prompt variables.
/// </summary>
public class EvaluationRule
{
    /// <summary>
    ///     Stable evaluation-rule identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    ///     Human-readable rule name. Independent from evaluator names and not required to be unique.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    ///     What the rule evaluates: <c>observation</c>, <c>trace</c>, <c>legacy_trace</c> or <c>legacy_dataset</c>.
    ///     Legacy rules are read-only apart from deactivation and deletion.
    /// </summary>
    /// <remarks>A string, not <see cref="EvaluationRuleTarget" />, because responses also carry the legacy values.</remarks>
    [JsonPropertyName("target")]
    public string? Target { get; init; }

    /// <summary>
    ///     User who created this rule, or null when no user can be resolved.
    /// </summary>
    [JsonPropertyName("createdBy")]
    public Creator? CreatedBy { get; init; }

    /// <summary>
    ///     Whether live execution is enabled for this rule.
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    ///     Fraction of matching observations, or traces for trace rules, that should be evaluated,
    ///     between 0 and 1. 1 evaluates every match.
    /// </summary>
    [JsonPropertyName("sampling")]
    public required double Sampling { get; init; }

    /// <summary>
    ///     Stored filter conditions returned verbatim. An empty list matches every incoming object.
    /// </summary>
    [JsonPropertyName("filter")]
    public required EvaluationRuleReadFilter[] Filter { get; init; }

    /// <summary>
    ///     Evaluators attached to this rule in deterministic assignment order.
    /// </summary>
    [JsonPropertyName("evaluatorAssignments")]
    public required EvaluatorAssignment[] EvaluatorAssignments { get; init; }

    /// <summary>
    ///     Timestamp when the evaluation rule was created.
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; init; }

    /// <summary>
    ///     Timestamp when the evaluation rule was last updated.
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTime UpdatedAt { get; init; }
}
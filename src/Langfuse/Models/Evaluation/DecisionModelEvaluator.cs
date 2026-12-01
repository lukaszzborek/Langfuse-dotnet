using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     Decision-model evaluator: scores data by asking a decision model typed questions. Each question produces
///     one score.
/// </summary>
public class DecisionModelEvaluator : Evaluator
{
    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override EvaluatorType Type => EvaluatorType.Decision_Model;

    /// <summary>
    ///     Typed questions answered by the latest evaluator version.
    /// </summary>
    [JsonPropertyName("questions")]
    public required DecisionModelQuestion[] Questions { get; init; }

    /// <summary>
    ///     State keys available to the questions and evaluation-rule mappings.
    /// </summary>
    [JsonPropertyName("variables")]
    public required string[] Variables { get; init; }

    /// <summary>
    ///     Default mapping from observation data to state keys for the latest version.
    /// </summary>
    [JsonPropertyName("variableMapping")]
    public required PromptVariableMapping[] VariableMapping { get; init; }

    /// <summary>
    ///     Decision-model connection and model used by the latest version.
    /// </summary>
    [JsonPropertyName("modelConfig")]
    public required EvaluatorModelConfig ModelConfig { get; init; }
}

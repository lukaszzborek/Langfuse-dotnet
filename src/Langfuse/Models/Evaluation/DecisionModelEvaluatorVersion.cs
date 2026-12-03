using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     Stored version of a decision-model evaluator.
/// </summary>
public class DecisionModelEvaluatorVersion : EvaluatorVersion
{
    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override EvaluatorType Type => EvaluatorType.Decision_Model;

    /// <summary>
    ///     Typed questions answered during evaluation.
    /// </summary>
    [JsonPropertyName("questions")]
    public required DecisionModelQuestion[] Questions { get; init; }

    /// <summary>
    ///     State keys available to the questions and evaluation-rule mappings.
    /// </summary>
    [JsonPropertyName("variables")]
    public required string[] Variables { get; init; }

    /// <summary>
    ///     Default mapping from observation data to state keys.
    /// </summary>
    [JsonPropertyName("variableMapping")]
    public required PromptVariableMapping[] VariableMapping { get; init; }

    /// <summary>
    ///     Decision-model connection and model used for evaluation.
    /// </summary>
    [JsonPropertyName("modelConfig")]
    public required EvaluatorModelConfig ModelConfig { get; init; }
}

using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     Complete definition replacement for a decision-model evaluator.
/// </summary>
public class UpdateDecisionModelEvaluatorRequest : UpdateEvaluatorRequest
{
    /// <summary>
    ///     Evaluator type. The type of an existing evaluator cannot change.
    /// </summary>
    [JsonPropertyName("type")]
    public EvaluatorType Type => EvaluatorType.Decision_Model;

    /// <summary>
    ///     Complete replacement list of typed questions.
    /// </summary>
    [JsonPropertyName("questions")]
    public required DecisionModelQuestion[] Questions { get; init; }

    /// <summary>
    ///     Decision-model connection and model.
    /// </summary>
    [JsonPropertyName("modelConfig")]
    public required EvaluatorModelConfig ModelConfig { get; init; }

    /// <summary>
    ///     Complete replacement mapping from observation data to state keys.
    /// </summary>
    [JsonPropertyName("variableMapping")]
    public required PromptVariableMappingInput[] VariableMapping { get; init; }
}

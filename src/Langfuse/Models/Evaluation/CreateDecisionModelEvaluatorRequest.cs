using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     Request body for creating a decision-model evaluator.
/// </summary>
public class CreateDecisionModelEvaluatorRequest : CreateEvaluatorRequest
{
    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override EvaluatorType Type => EvaluatorType.Decision_Model;

    /// <summary>
    ///     Between 1 and 50 typed questions. Question ids and score names must be unique.
    /// </summary>
    [JsonPropertyName("questions")]
    public required DecisionModelQuestion[] Questions { get; init; }

    /// <summary>
    ///     Decision-model connection and model. The provider must be a decision-model connection of the project.
    /// </summary>
    [JsonPropertyName("modelConfig")]
    public required EvaluatorModelConfig ModelConfig { get; init; }

    /// <summary>
    ///     At least one mapping from observation data to a state key. Each variable is a state key that starts
    ///     with a letter or underscore and contains only letters, digits, and underscores.
    /// </summary>
    [JsonPropertyName("variableMapping")]
    public required PromptVariableMappingInput[] VariableMapping { get; init; }
}

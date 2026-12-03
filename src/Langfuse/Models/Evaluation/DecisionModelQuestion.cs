using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     One typed question answered by a decision-model evaluator, discriminated by <see cref="Type" />. Each
///     question produces one score. Concrete types: <see cref="DecisionModelChoiceQuestion" />,
///     <see cref="DecisionModelScoreQuestion" /> and <see cref="DecisionModelBooleanQuestion" />.
/// </summary>
/// <remarks>
///     Instruction and criterion descriptions are text (1 to 20,000 characters) or any non-null JSON value that
///     the decision model receives as structured instructions. Values read from the API are
///     <see cref="System.Text.Json.JsonElement" />.
/// </remarks>
[JsonConverter(typeof(DecisionModelQuestionConverter))]
public abstract class DecisionModelQuestion
{
    /// <summary>
    ///     Question type. Determined by the concrete class.
    /// </summary>
    [JsonPropertyName("type")]
    public abstract DecisionModelQuestionType Type { get; }

    /// <summary>
    ///     Question identifier. Must be unique within the evaluator.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    ///     Name of the score this question produces. Must be unique within the evaluator.
    /// </summary>
    [JsonPropertyName("scoreName")]
    public required string ScoreName { get; init; }

    /// <summary>
    ///     Question instructions. Refer to state keys from the variable mapping by name, wrapped in backticks,
    ///     for example <c>`user_message`</c>.
    /// </summary>
    [JsonPropertyName("instructions")]
    public required object Instructions { get; init; }
}

/// <summary>
///     Pick one of a fixed list of options. Produces a categorical score.
/// </summary>
public class DecisionModelChoiceQuestion : DecisionModelQuestion
{
    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override DecisionModelQuestionType Type => DecisionModelQuestionType.Choice;

    /// <summary>
    ///     The allowed answers. Between 2 and 255, with unique values.
    /// </summary>
    [JsonPropertyName("criteria")]
    public required DecisionModelChoiceCriterion[] Criteria { get; init; }
}

/// <summary>
///     Rate on an ordered scale. Produces a numeric score.
/// </summary>
public class DecisionModelScoreQuestion : DecisionModelQuestion
{
    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override DecisionModelQuestionType Type => DecisionModelQuestionType.Score;

    /// <summary>
    ///     The levels of the scale. Between 2 and 10, ordered from lowest to highest.
    /// </summary>
    [JsonPropertyName("criteria")]
    public required DecisionModelScoreCriterion[] Criteria { get; init; }
}

/// <summary>
///     Decide whether a statement is true. Produces a numeric score: the probability (0-1) that the statement is
///     true.
/// </summary>
public class DecisionModelBooleanQuestion : DecisionModelQuestion
{
    /// <inheritdoc />
    [JsonPropertyName("type")]
    public override DecisionModelQuestionType Type => DecisionModelQuestionType.Boolean;

    /// <summary>
    ///     Optional descriptions of when the statement is true and when it is false.
    /// </summary>
    [JsonPropertyName("criteria")]
    public DecisionModelBooleanCriteria? Criteria { get; init; }
}

/// <summary>
///     One allowed answer of a choice question.
/// </summary>
public class DecisionModelChoiceCriterion
{
    /// <summary>
    ///     Answer value stored as the categorical score value. Must be unique within the question.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }

    /// <summary>
    ///     Optional description of when this answer applies: text or a JSON value.
    /// </summary>
    [JsonPropertyName("description")]
    public object? Description { get; init; }
}

/// <summary>
///     One level of a score question, ordered from lowest to highest.
/// </summary>
public class DecisionModelScoreCriterion
{
    /// <summary>
    ///     Description of this level: text or a JSON value.
    /// </summary>
    [JsonPropertyName("description")]
    public required object Description { get; init; }
}

/// <summary>
///     Optional descriptions of the two answers of a boolean question. The answer is always true or false; these
///     descriptions only tell the model when each one applies.
/// </summary>
public class DecisionModelBooleanCriteria
{
    /// <summary>
    ///     When the statement is true.
    /// </summary>
    [JsonPropertyName("true")]
    public DecisionModelBooleanCriterion? True { get; init; }

    /// <summary>
    ///     When the statement is false.
    /// </summary>
    [JsonPropertyName("false")]
    public DecisionModelBooleanCriterion? False { get; init; }
}

/// <summary>
///     One answer of a boolean question.
/// </summary>
public class DecisionModelBooleanCriterion
{
    /// <summary>
    ///     Description of when this answer applies: text or a JSON value.
    /// </summary>
    [JsonPropertyName("description")]
    public required object Description { get; init; }
}

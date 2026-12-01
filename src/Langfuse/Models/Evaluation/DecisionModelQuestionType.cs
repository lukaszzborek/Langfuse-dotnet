using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     Type of a decision-model question.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<DecisionModelQuestionType>))]
public enum DecisionModelQuestionType
{
    /// <summary>
    ///     Pick one of a fixed list of options. Produces a categorical score.
    /// </summary>
    Choice,

    /// <summary>
    ///     Rate on an ordered scale. Produces a numeric score.
    /// </summary>
    Score,

    /// <summary>
    ///     Decide whether a statement is true. Produces a numeric score: the probability (0-1) that it is true.
    /// </summary>
    Boolean
}

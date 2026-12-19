using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     What a new evaluation rule evaluates. Legacy rules cannot be created, so this list is narrower than
///     <see cref="EvaluationRule.Target" />.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<EvaluationRuleTarget>))]
public enum EvaluationRuleTarget
{
    /// <summary>
    ///     Each matching observation, including experiment observations.
    /// </summary>
    Observation,

    /// <summary>
    ///     The messages of each matching trace, read through the <see cref="PromptVariableMappingSource.Threads" />
    ///     mapping source.
    /// </summary>
    Trace
}

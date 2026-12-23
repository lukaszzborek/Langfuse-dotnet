using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.Evaluation;

/// <summary>
///     Comparison operators for <see cref="StringEvaluationRuleFilter" />.
/// </summary>
[JsonConverter(typeof(EnumWireValueConverter<EvaluationRuleStringFilterOperator>))]
public enum EvaluationRuleStringFilterOperator
{
    /// <summary>Exact match.</summary>
    [EnumMember(Value = "=")] Equals,

    /// <summary>Substring match.</summary>
    [EnumMember(Value = "contains")] Contains,

    /// <summary>Negated substring match.</summary>
    [EnumMember(Value = "does not contain")]
    DoesNotContain,

    /// <summary>Prefix match.</summary>
    [EnumMember(Value = "starts with")] StartsWith,

    /// <summary>Suffix match.</summary>
    [EnumMember(Value = "ends with")] EndsWith,

    /// <summary>The value is present and not empty.</summary>
    [EnumMember(Value = "is not empty")] IsNotEmpty
}
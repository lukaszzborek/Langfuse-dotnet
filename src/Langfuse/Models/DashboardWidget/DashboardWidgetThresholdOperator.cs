using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.DashboardWidget;

/// <summary>
///     Comparison operator for a dashboard widget chart threshold.
/// </summary>
[JsonConverter(typeof(UppercaseEnumConverter<DashboardWidgetThresholdOperator>))]
public enum DashboardWidgetThresholdOperator
{
    /// <summary>
    ///     Greater than.
    /// </summary>
    Gt,

    /// <summary>
    ///     Greater than or equal to.
    /// </summary>
    Gte,

    /// <summary>
    ///     Less than.
    /// </summary>
    Lt,

    /// <summary>
    ///     Less than or equal to.
    /// </summary>
    Lte,

    /// <summary>
    ///     Equal to.
    /// </summary>
    Eq,

    /// <summary>
    ///     Not equal to.
    /// </summary>
    Neq
}

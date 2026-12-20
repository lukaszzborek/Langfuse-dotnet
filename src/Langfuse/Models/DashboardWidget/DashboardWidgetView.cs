using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.DashboardWidget;

/// <summary>
///     Data view a dashboard widget is built on.
/// </summary>
[JsonConverter(typeof(KebabCaseLowerEnumConverter<DashboardWidgetView>))]
public enum DashboardWidgetView
{
    /// <summary>
    ///     Observation-level data (spans, generations, events).
    /// </summary>
    Observations,

    /// <summary>
    ///     Numeric score data.
    /// </summary>
    ScoresNumeric,

    /// <summary>
    ///     Boolean score data.
    /// </summary>
    ScoresBoolean,

    /// <summary>
    ///     Categorical score data.
    /// </summary>
    ScoresCategorical,

    /// <summary>
    ///     Billable units recorded for the project.
    /// </summary>
    BillableUnits,

    /// <summary>
    ///     Legacy trace-level data. Appears only in responses for widgets created before this API existed.
    /// </summary>
    Traces
}
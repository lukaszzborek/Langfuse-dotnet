using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.DashboardWidget;

/// <summary>
///     Y axis scale of a dashboard widget chart.
/// </summary>
[JsonConverter(typeof(LowercaseEnumConverter<DashboardWidgetYScale>))]
public enum DashboardWidgetYScale
{
    /// <summary>
    ///     Linear axis.
    /// </summary>
    Linear,

    /// <summary>
    ///     Symmetric log axis, so wide ranges stay readable.
    /// </summary>
    Log
}

using System.Text.Json.Serialization;

namespace zborek.Langfuse.Models.DashboardWidget;

/// <summary>
///     Threshold line drawn on line charts. Number tiles use it to colour the value.
/// </summary>
public class DashboardWidgetChartThreshold
{
    /// <summary>
    ///     Threshold value.
    /// </summary>
    [JsonPropertyName("value")]
    public required double Value { get; init; }

    /// <summary>
    ///     Comparison operator applied to the value.
    /// </summary>
    [JsonPropertyName("operator")]
    public required DashboardWidgetThresholdOperator Operator { get; init; }

    /// <summary>
    ///     Tailwind palette family, such as amber or red.
    /// </summary>
    [JsonPropertyName("color")]
    public required string Color { get; init; }

    /// <summary>
    ///     Optional label for the threshold.
    /// </summary>
    [JsonPropertyName("label")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Label { get; init; }
}

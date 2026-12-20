using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.BlobStorageIntegration;

/// <summary>
///     Defines how frequently blob storage exports should occur.
/// </summary>
[JsonConverter(typeof(EnumWireValueConverter<BlobStorageExportFrequency>))]
public enum BlobStorageExportFrequency
{
    /// <summary>
    ///     Export data every 20 minutes
    /// </summary>
    [EnumMember(Value = "every_20_minutes")]
    Every20Minutes,

    /// <summary>
    ///     Export data every hour
    /// </summary>
    [EnumMember(Value = "hourly")] Hourly,

    /// <summary>
    ///     Export data once per day
    /// </summary>
    [EnumMember(Value = "daily")] Daily,

    /// <summary>
    ///     Export data once per week
    /// </summary>
    [EnumMember(Value = "weekly")] Weekly
}

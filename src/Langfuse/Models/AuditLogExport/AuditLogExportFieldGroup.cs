using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.AuditLogExport;

/// <summary>
///     Optional column group of the audit log export. The core columns are always exported.
/// </summary>
[JsonConverter(typeof(SnakeCaseLowerEnumConverter<AuditLogExportFieldGroup>))]
public enum AuditLogExportFieldGroup
{
    /// <summary>
    ///     Adds the before and after snapshots of changed resources.
    /// </summary>
    AuditSnapshots,

    /// <summary>
    ///     Adds the query parameters and result count of read and access events, and the resource references of access
    ///     events and bulk changes.
    /// </summary>
    AuditQueryDetails
}

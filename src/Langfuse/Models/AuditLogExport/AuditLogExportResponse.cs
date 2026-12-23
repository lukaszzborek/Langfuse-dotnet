using System.Text.Json.Serialization;
using zborek.Langfuse.Models.BlobStorageIntegration;

namespace zborek.Langfuse.Models.AuditLogExport;

/// <summary>
///     Audit log export configuration and sync state of the organization.
/// </summary>
public class AuditLogExportResponse
{
    /// <summary>
    ///     Unique identifier for the audit log export
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>
    ///     ID of the organization this export belongs to
    /// </summary>
    [JsonPropertyName("orgId")]
    public required string OrgId { get; init; }

    /// <summary>
    ///     Type of blob storage service
    /// </summary>
    [JsonPropertyName("type")]
    public required BlobStorageIntegrationType Type { get; init; }

    /// <summary>
    ///     Name of the storage bucket
    /// </summary>
    [JsonPropertyName("bucketName")]
    public required string BucketName { get; init; }

    /// <summary>
    ///     Custom endpoint URL
    /// </summary>
    [JsonPropertyName("endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    ///     Storage region
    /// </summary>
    [JsonPropertyName("region")]
    public required string Region { get; init; }

    /// <summary>
    ///     Authentication method
    /// </summary>
    [JsonPropertyName("authType")]
    public required BlobStorageIntegrationAuthType AuthType { get; init; }

    /// <summary>
    ///     Access key ID for authentication
    /// </summary>
    [JsonPropertyName("accessKeyId")]
    public string? AccessKeyId { get; init; }

    /// <summary>
    ///     ARN of the IAM role Langfuse assumes. May stay set while AuthType is AccessKeys.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    ///     External ID to require in the role trust policy via sts:ExternalId. Null until the export first uses RoleArn.
    /// </summary>
    [JsonPropertyName("externalId")]
    public string? ExternalId { get; init; }

    /// <summary>
    ///     Langfuse role that your role must trust. Null when IAM role authentication is not available.
    /// </summary>
    [JsonPropertyName("crossAccountRoleArn")]
    public string? CrossAccountRoleArn { get; init; }

    /// <summary>
    ///     Path prefix for exported files
    /// </summary>
    [JsonPropertyName("prefix")]
    public required string Prefix { get; init; }

    /// <summary>
    ///     How frequently exports occur
    /// </summary>
    [JsonPropertyName("exportFrequency")]
    public required BlobStorageExportFrequency ExportFrequency { get; init; }

    /// <summary>
    ///     Whether the export is active
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    ///     Whether path-style URLs are used for S3 requests
    /// </summary>
    [JsonPropertyName("forcePathStyle")]
    public required bool ForcePathStyle { get; init; }

    /// <summary>
    ///     File format for exported data
    /// </summary>
    [JsonPropertyName("fileType")]
    public required BlobStorageIntegrationFileType FileType { get; init; }

    /// <summary>
    ///     Determines which historical data is exported
    /// </summary>
    [JsonPropertyName("exportMode")]
    public required BlobStorageExportMode ExportMode { get; init; }

    /// <summary>
    ///     Start date for exports when ExportMode is FROM_CUSTOM_DATE
    /// </summary>
    [JsonPropertyName("exportStartDate")]
    public DateTime? ExportStartDate { get; init; }

    /// <summary>
    ///     Whether gzip compression is enabled for exported files
    /// </summary>
    [JsonPropertyName("compressed")]
    public required bool Compressed { get; init; }

    /// <summary>
    ///     Optional column groups included in each exported event
    /// </summary>
    [JsonPropertyName("exportFieldGroups")]
    public required IReadOnlyList<AuditLogExportFieldGroup> ExportFieldGroups { get; init; }

    /// <summary>
    ///     Sync status of the export
    /// </summary>
    [JsonPropertyName("syncStatus")]
    public required BlobStorageSyncStatus SyncStatus { get; init; }

    /// <summary>
    ///     Timestamp of the next scheduled export
    /// </summary>
    [JsonPropertyName("nextSyncAt")]
    public DateTime? NextSyncAt { get; init; }

    /// <summary>
    ///     End of the last exported time window. Null if the export has never run.
    /// </summary>
    [JsonPropertyName("lastSyncAt")]
    public DateTime? LastSyncAt { get; init; }

    /// <summary>
    ///     Raw error message from the storage provider if the last export failed. Cleared on successful export.
    /// </summary>
    [JsonPropertyName("lastError")]
    public string? LastError { get; init; }

    /// <summary>
    ///     Timestamp of the last error. Cleared on successful export.
    /// </summary>
    [JsonPropertyName("lastErrorAt")]
    public DateTime? LastErrorAt { get; init; }

    /// <summary>
    ///     Timestamp when the export was created
    /// </summary>
    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; init; }

    /// <summary>
    ///     Timestamp when the export was last updated
    /// </summary>
    [JsonPropertyName("updatedAt")]
    public required DateTime UpdatedAt { get; init; }
}

using System.Text.Json.Serialization;
using zborek.Langfuse.Models.BlobStorageIntegration;

namespace zborek.Langfuse.Models.AuditLogExport;

/// <summary>
///     Request to create or update the audit log export of the organization.
/// </summary>
public class UpsertAuditLogExportRequest
{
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
    ///     Custom endpoint URL (required for S3_COMPATIBLE type). Ignored for GOOGLE_CLOUD_STORAGE.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public string? Endpoint { get; init; }

    /// <summary>
    ///     Storage region (e.g., us-east-1, eastus, auto). Not used by GOOGLE_CLOUD_STORAGE; pass auto.
    /// </summary>
    [JsonPropertyName("region")]
    public required string Region { get; init; }

    /// <summary>
    ///     Authentication method. RoleArn needs type S3, a concrete region (not "auto") and RoleArn; access key and secret
    ///     must be omitted, and endpoint and ForcePathStyle are ignored. When omitted, the server picks the method. The
    ///     first save with RoleArn stores the export disabled: add the trust policy with the returned ExternalId, then
    ///     update with Enabled = true.
    /// </summary>
    [JsonPropertyName("authType")]
    public BlobStorageIntegrationAuthType? AuthType { get; init; }

    /// <summary>
    ///     ARN of the IAM role Langfuse assumes when AuthType is RoleArn. Kept on update when omitted.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    ///     Access key ID for authentication. Not used for GOOGLE_CLOUD_STORAGE or when AuthType is RoleArn.
    /// </summary>
    [JsonPropertyName("accessKeyId")]
    public string? AccessKeyId { get; init; }

    /// <summary>
    ///     Secret access key, or the service account JSON key for GOOGLE_CLOUD_STORAGE. Encrypted when stored. Kept on
    ///     update when omitted, unless the type changes between GOOGLE_CLOUD_STORAGE and another type. Self-hosted
    ///     GOOGLE_CLOUD_STORAGE can pass __GCS_DEFAULT_CREDENTIALS__ to use Application Default Credentials if the bucket
    ///     is listed in LANGFUSE_BLOB_STORAGE_GCS_ALLOWED_BUCKETS; not available on Langfuse Cloud.
    /// </summary>
    [JsonPropertyName("secretAccessKey")]
    public string? SecretAccessKey { get; init; }

    /// <summary>
    ///     Path prefix for exported files (must end with "/" if provided)
    /// </summary>
    [JsonPropertyName("prefix")]
    public string? Prefix { get; init; }

    /// <summary>
    ///     How frequently exports should occur
    /// </summary>
    [JsonPropertyName("exportFrequency")]
    public required BlobStorageExportFrequency ExportFrequency { get; init; }

    /// <summary>
    ///     Whether the export is active
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    ///     Whether to use path-style URLs for S3 requests
    /// </summary>
    [JsonPropertyName("forcePathStyle")]
    public required bool ForcePathStyle { get; init; }

    /// <summary>
    ///     File format for exported data
    /// </summary>
    [JsonPropertyName("fileType")]
    public required BlobStorageIntegrationFileType FileType { get; init; }

    /// <summary>
    ///     Determines which historical data to export
    /// </summary>
    [JsonPropertyName("exportMode")]
    public required BlobStorageExportMode ExportMode { get; init; }

    /// <summary>
    ///     Start date for exports. Required when ExportMode is FROM_CUSTOM_DATE; must not be in the future. Must be UTC
    ///     (DateTimeKind.Utc).
    /// </summary>
    [JsonPropertyName("exportStartDate")]
    public DateTime? ExportStartDate { get; init; }

    /// <summary>
    ///     Enable gzip compression for exported files (.csv.gz, .json.gz, .jsonl.gz). Defaults to true.
    /// </summary>
    [JsonPropertyName("compressed")]
    public bool? Compressed { get; init; }

    /// <summary>
    ///     Optional column groups to include. When omitted on create, all groups are selected. When omitted on update, the
    ///     existing value is preserved.
    /// </summary>
    [JsonPropertyName("exportFieldGroups")]
    public IReadOnlyList<AuditLogExportFieldGroup>? ExportFieldGroups { get; init; }
}

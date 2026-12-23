using zborek.Langfuse.Models.AuditLogExport;
using zborek.Langfuse.Models.BlobStorageIntegration;
using zborek.Langfuse.Models.Core;

namespace zborek.Langfuse.Client;

public partial interface ILangfuseClient
{
    /// <summary>
    ///     Retrieves the audit log export of the organization
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Audit log export configuration and sync state</returns>
    /// <exception cref="LangfuseApiException">Thrown when the organization has no export (404) or an API error occurs</exception>
    /// <remarks>Requires organization-scoped API key</remarks>
    Task<AuditLogExportResponse> GetAuditLogExportAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates or updates the audit log export of the organization
    /// </summary>
    /// <param name="request">Bucket, credentials and export settings</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created or updated audit log export</returns>
    /// <exception cref="LangfuseApiException">Thrown when validation fails or an API error occurs</exception>
    /// <remarks>
    ///     Exports the audit log events of the organization and all of its projects to the configured bucket.
    ///     Requires organization-scoped API key and the audit-logs and scheduled-blob-exports entitlements.
    /// </remarks>
    Task<AuditLogExportResponse> UpsertAuditLogExportAsync(
        UpsertAuditLogExportRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Deletes the audit log export of the organization
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deletion confirmation response</returns>
    /// <exception cref="LangfuseApiException">Thrown when the organization has no export (404) or deletion fails</exception>
    /// <remarks>Requires organization-scoped API key</remarks>
    Task<BlobStorageIntegrationDeletionResponse> DeleteAuditLogExportAsync(
        CancellationToken cancellationToken = default);
}

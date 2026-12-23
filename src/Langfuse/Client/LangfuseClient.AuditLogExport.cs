using zborek.Langfuse.Models.AuditLogExport;
using zborek.Langfuse.Models.BlobStorageIntegration;

namespace zborek.Langfuse.Client;

internal partial class LangfuseClient
{
    /// <inheritdoc />
    public async Task<AuditLogExportResponse> GetAuditLogExportAsync(CancellationToken cancellationToken = default)
    {
        return await GetAsync<AuditLogExportResponse>("/api/public/organizations/audit-log-export",
            "Get Audit Log Export", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<AuditLogExportResponse> UpsertAuditLogExportAsync(
        UpsertAuditLogExportRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        return await PutAsync<AuditLogExportResponse>("/api/public/organizations/audit-log-export", request,
            "Create/Update Audit Log Export", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<BlobStorageIntegrationDeletionResponse> DeleteAuditLogExportAsync(
        CancellationToken cancellationToken = default)
    {
        return await DeleteAsync<BlobStorageIntegrationDeletionResponse>(
            "/api/public/organizations/audit-log-export", "Delete Audit Log Export", cancellationToken);
    }
}

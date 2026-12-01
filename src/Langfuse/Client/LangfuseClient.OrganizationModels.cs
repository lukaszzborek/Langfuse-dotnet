using zborek.Langfuse.Models.Model;
using zborek.Langfuse.Services;

namespace zborek.Langfuse.Client;

internal partial class LangfuseClient
{
    /// <inheritdoc />
    public async Task<PaginatedOrganizationModels> GetOrganizationModelListAsync(
        OrganizationModelListRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        var query = QueryStringHelper.BuildQueryString(request);
        return await GetAsync<PaginatedOrganizationModels>($"/api/public/organizations/models{query}",
            "Get Organization Model List", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<OrganizationModel> GetOrganizationModelAsync(string modelId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(modelId))
        {
            throw new ArgumentException("Model ID cannot be null or empty", nameof(modelId));
        }

        return await GetAsync<OrganizationModel>(
            $"/api/public/organizations/models/{Uri.EscapeDataString(modelId)}", "Get Organization Model",
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<OrganizationModel> UpsertOrganizationModelAsync(UpsertOrganizationModelRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        return await PutAsync<OrganizationModel>("/api/public/organizations/models", request,
            "Upsert Organization Model", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DeleteOrganizationModelResponse> DeleteOrganizationModelAsync(string modelId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(modelId))
        {
            throw new ArgumentException("Model ID cannot be null or empty", nameof(modelId));
        }

        return await DeleteAsync<DeleteOrganizationModelResponse>(
            $"/api/public/organizations/models/{Uri.EscapeDataString(modelId)}", "Delete Organization Model",
            cancellationToken);
    }
}

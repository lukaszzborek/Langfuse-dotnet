using zborek.Langfuse.Models.Core;
using zborek.Langfuse.Models.Model;

namespace zborek.Langfuse.Client;

public partial interface ILangfuseClient
{
    /// <summary>
    ///     Lists the model definitions of the organization. Requires an organization-scoped API key.
    /// </summary>
    /// <param name="request">Optional pagination, scope and search parameters</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated organization models, ordered by scope (organization first), then model name</returns>
    /// <exception cref="LangfuseApiException">Thrown when an API error occurs</exception>
    /// <remarks>
    ///     Returns the organization's own models by default. Use <see cref="OrganizationModelScopeFilter.Langfuse" />
    ///     for the read-only definitions Langfuse maintains, or <see cref="OrganizationModelScopeFilter.All" /> for
    ///     both.
    /// </remarks>
    Task<PaginatedOrganizationModels> GetOrganizationModelListAsync(OrganizationModelListRequest? request = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Gets one model definition of the organization, or one maintained by Langfuse. Requires an
    ///     organization-scoped API key.
    /// </summary>
    /// <param name="modelId">The unique identifier of the model</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The organization model</returns>
    /// <exception cref="LangfuseApiException">Thrown when the model is not found or an API error occurs</exception>
    Task<OrganizationModel> GetOrganizationModelAsync(string modelId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates the organization model with the request's model name, or fully replaces it. Requires an
    ///     organization-scoped API key.
    /// </summary>
    /// <param name="request">Complete model definition</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created or replaced model. The id stays the same across replaces.</returns>
    /// <exception cref="LangfuseApiException">Thrown when the upsert fails</exception>
    /// <remarks>
    ///     Organization models apply to every project that has no project model matching the same observation.
    ///     Using the name of a Langfuse model overrides it. Changes apply to observations ingested after the write;
    ///     costs of earlier observations are not recalculated. Pricing tier ids change on every write.
    /// </remarks>
    Task<OrganizationModel> UpsertOrganizationModelAsync(UpsertOrganizationModelRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Deletes a model definition of the organization. Requires an organization-scoped API key.
    /// </summary>
    /// <param name="modelId">The unique identifier of the model to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deletion confirmation</returns>
    /// <exception cref="LangfuseApiException">Thrown when the model is not found or an API error occurs</exception>
    /// <remarks>
    ///     Models maintained by Langfuse cannot be deleted; override one by creating an organization model with the
    ///     same name. A deleted model's id does not come back if the name is created again.
    /// </remarks>
    Task<DeleteOrganizationModelResponse> DeleteOrganizationModelAsync(string modelId,
        CancellationToken cancellationToken = default);
}

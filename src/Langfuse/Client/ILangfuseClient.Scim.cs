using zborek.Langfuse.Models.Core;
using zborek.Langfuse.Models.Scim;

namespace zborek.Langfuse.Client;

public partial interface ILangfuseClient
{
    /// <summary>
    ///     Retrieves SCIM service provider configuration and capabilities
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>SCIM service provider configuration including supported operations and features</returns>
    /// <exception cref="LangfuseApiException">Thrown when an API error occurs</exception>
    /// <remarks>Enterprise feature: Provides SCIM 2.0 protocol compliance information for identity providers</remarks>
    Task<ScimServiceProviderConfig> GetServiceProviderConfigAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves available SCIM resource types
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of supported SCIM resource types (Users, Groups, etc.)</returns>
    /// <exception cref="LangfuseApiException">Thrown when an API error occurs</exception>
    /// <remarks>Enterprise feature: Defines the types of resources that can be managed via SCIM</remarks>
    Task<List<ScimResourceType>> GetResourceTypesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves SCIM schema definitions for user and group resources
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of SCIM schemas defining resource structure and attributes</returns>
    /// <exception cref="LangfuseApiException">Thrown when an API error occurs</exception>
    /// <remarks>Enterprise feature: Provides schema definitions for SCIM resource attributes and validation rules</remarks>
    Task<List<ScimSchema>> GetSchemasAsync(CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a paginated list of users via SCIM protocol
    /// </summary>
    /// <param name="filter">Optional SCIM filter expression for user selection (e.g., 'userName eq "john@example.com"')</param>
    /// <param name="startIndex">Optional pagination start index (1-based)</param>
    /// <param name="count">Optional number of users to return per page</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of SCIM users with profile information</returns>
    /// <exception cref="LangfuseApiException">Thrown when an API error occurs</exception>
    /// <remarks>Enterprise feature: SCIM 2.0 compliant user retrieval for identity provider integration</remarks>
    Task<PaginatedScimUsers> GetUsersAsync(string? filter = null, int? startIndex = null, int? count = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a new user via SCIM protocol
    /// </summary>
    /// <param name="request">SCIM user creation request with profile attributes</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created SCIM user with assigned ID and metadata</returns>
    /// <exception cref="LangfuseApiException">Thrown when user creation fails</exception>
    /// <remarks>Enterprise feature: Allows identity providers to provision new users automatically</remarks>
    Task<ScimUser> CreateUserAsync(CreateScimUserRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a specific user by ID via SCIM protocol
    /// </summary>
    /// <param name="userId">The unique identifier of the user</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The SCIM user with profile information and metadata</returns>
    /// <exception cref="LangfuseApiException">Thrown when the user is not found or an API error occurs</exception>
    /// <remarks>Enterprise feature: SCIM 2.0 compliant user retrieval for identity provider synchronization</remarks>
    Task<ScimUser> GetUserAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Deletes a user via SCIM protocol
    /// </summary>
    /// <param name="userId">The unique identifier of the user to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the async operation</returns>
    /// <exception cref="LangfuseApiException">Thrown when the user is not found or deletion fails</exception>
    /// <remarks>Enterprise feature: Allows identity providers to deprovision users automatically</remarks>
    Task DeleteUserAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces a user's organization membership via SCIM. <c>active: true</c> adds the user to the organization,
    ///     <c>active: false</c> removes them. When roles are omitted, an existing membership keeps its role and a new
    ///     one gets the <c>NONE</c> role. Roles sent without <c>active</c> update the role of an existing member.
    /// </summary>
    /// <param name="userId">The unique identifier of the user</param>
    /// <param name="request">Membership state and optional role</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The SCIM user</returns>
    /// <exception cref="LangfuseApiException">Thrown when the user is not found or an API error occurs</exception>
    /// <remarks>Enterprise feature: requires an organization-scoped API key</remarks>
    Task<ScimUser> ReplaceUserAsync(string userId, ReplaceScimUserRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Updates a user's organization membership with a SCIM PatchOp. Acts on <c>active</c> and <c>roles</c> in
    ///     <c>add</c> or <c>replace</c> operations; other attributes and <c>remove</c> operations are ignored.
    ///     <c>active: true</c> adds the user with the <c>NONE</c> role if they are not a member yet, <c>roles</c> sets
    ///     the organization role, and <c>active: false</c> removes the user.
    /// </summary>
    /// <param name="userId">The unique identifier of the user</param>
    /// <param name="request">SCIM PatchOp request</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated SCIM user, or null when the request removed the user (204 No Content)</returns>
    /// <exception cref="LangfuseApiException">Thrown when the user is not found or an API error occurs</exception>
    /// <remarks>Enterprise feature: requires an organization-scoped API key</remarks>
    Task<ScimUser?> PatchUserAsync(string userId, ScimPatchRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a paginated list of groups in the organization via SCIM protocol
    /// </summary>
    /// <param name="filter">Optional filter. Supported are <c>displayName eq "value"</c> and <c>externalId eq "value"</c></param>
    /// <param name="startIndex">Optional pagination start index (1-based)</param>
    /// <param name="count">Optional number of groups to return (default and maximum 100)</param>
    /// <param name="excludedAttributes">Optional comma-separated attributes to omit. Pass <c>members</c> to omit group members</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of SCIM groups</returns>
    /// <exception cref="LangfuseApiException">Thrown when an API error occurs</exception>
    /// <remarks>Enterprise feature: requires an organization-scoped API key</remarks>
    Task<PaginatedScimGroups> GetGroupsAsync(string? filter = null, int? startIndex = null, int? count = null,
        string? excludedAttributes = null, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Creates a group in the organization via SCIM protocol
    /// </summary>
    /// <param name="request">Group display name, external ID and members</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created SCIM group</returns>
    /// <exception cref="LangfuseApiException">Thrown when group creation fails</exception>
    /// <remarks>Enterprise feature: requires an organization-scoped API key</remarks>
    Task<ScimGroup> CreateGroupAsync(ScimGroupRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    ///     Retrieves a specific group by ID via SCIM protocol
    /// </summary>
    /// <param name="groupId">The unique identifier of the group</param>
    /// <param name="excludedAttributes">Optional comma-separated attributes to omit. Pass <c>members</c> to omit group members</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The SCIM group</returns>
    /// <exception cref="LangfuseApiException">Thrown when the group is not found or an API error occurs</exception>
    /// <remarks>Enterprise feature: requires an organization-scoped API key</remarks>
    Task<ScimGroup> GetGroupAsync(string groupId, string? excludedAttributes = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces a group's display name, external ID and members via SCIM protocol. Members not listed are
    ///     removed from the group.
    /// </summary>
    /// <param name="groupId">The unique identifier of the group</param>
    /// <param name="request">New group display name, external ID and members</param>
    /// <param name="excludedAttributes">Optional comma-separated attributes to omit. Pass <c>members</c> to omit group members</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated SCIM group</returns>
    /// <exception cref="LangfuseApiException">Thrown when the group is not found or an API error occurs</exception>
    /// <remarks>Enterprise feature: requires an organization-scoped API key</remarks>
    Task<ScimGroup> ReplaceGroupAsync(string groupId, ScimGroupRequest request, string? excludedAttributes = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Updates a group with a SCIM PatchOp. Supports <c>add</c>, <c>remove</c> and <c>replace</c> on
    ///     <c>members</c>, <c>displayName</c> and <c>externalId</c>.
    /// </summary>
    /// <param name="groupId">The unique identifier of the group</param>
    /// <param name="request">SCIM PatchOp request</param>
    /// <param name="excludedAttributes">Optional comma-separated attributes to omit. Pass <c>members</c> to omit group members</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated SCIM group</returns>
    /// <exception cref="LangfuseApiException">Thrown when the group is not found or an API error occurs</exception>
    /// <remarks>Enterprise feature: requires an organization-scoped API key</remarks>
    Task<ScimGroup> PatchGroupAsync(string groupId, ScimPatchRequest request, string? excludedAttributes = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Deletes a group from the organization via SCIM protocol
    /// </summary>
    /// <param name="groupId">The unique identifier of the group to delete</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Task representing the async operation</returns>
    /// <exception cref="LangfuseApiException">Thrown when the group is not found or deletion fails</exception>
    /// <remarks>Enterprise feature: requires an organization-scoped API key</remarks>
    Task DeleteGroupAsync(string groupId, CancellationToken cancellationToken = default);
}
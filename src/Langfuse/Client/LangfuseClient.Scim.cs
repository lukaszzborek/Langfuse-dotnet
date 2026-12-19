using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using zborek.Langfuse.Models.Core;
using zborek.Langfuse.Models.Scim;

namespace zborek.Langfuse.Client;

internal partial class LangfuseClient
{
    public async Task<ScimServiceProviderConfig> GetServiceProviderConfigAsync(
        CancellationToken cancellationToken = default)
    {
        return await GetAsync<ScimServiceProviderConfig>("/api/public/scim/ServiceProviderConfig",
            "Get SCIM Service Provider Config", cancellationToken);
    }

    public async Task<List<ScimResourceType>> GetResourceTypesAsync(CancellationToken cancellationToken = default)
    {
        // This method needs transformation of the response, so using manual pattern
        var response = await _httpClient.GetAsync("/api/public/scim/ResourceTypes", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new LangfuseApiException((int)response.StatusCode,
                $"Failed to get SCIM resource types: {errorContent}");
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var resourceTypesResponse = JsonSerializer.Deserialize<ScimResourceTypesResponse>(content, JsonOptions)
                                    ?? throw new LangfuseApiException(500, "Failed to deserialize response");

        return resourceTypesResponse.Resources;
    }

    public async Task<List<ScimSchema>> GetSchemasAsync(CancellationToken cancellationToken = default)
    {
        // This method needs transformation of the response, so using manual pattern
        var response = await _httpClient.GetAsync("/api/public/scim/Schemas", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new LangfuseApiException((int)response.StatusCode, $"Failed to get SCIM schemas: {errorContent}");
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var schemasResponse = JsonSerializer.Deserialize<ScimSchemasResponse>(content, JsonOptions)
                              ?? throw new LangfuseApiException(500, "Failed to deserialize response");

        return schemasResponse.Resources.Select(resource => new ScimSchema
        {
            Id = resource.Id,
            Name = resource.Name,
            Description = resource.Description,
            Attributes = new List<ScimAttribute>()
        }).ToList();
    }

    public async Task<PaginatedScimUsers> GetUsersAsync(
        string? filter = null,
        int? startIndex = null,
        int? count = null,
        CancellationToken cancellationToken = default)
    {
        // This method needs custom query string building, so using manual pattern
        var query = new List<string>();
        if (!string.IsNullOrEmpty(filter))
        {
            query.Add($"filter={Uri.EscapeDataString(filter)}");
        }

        if (startIndex.HasValue)
        {
            query.Add($"startIndex={startIndex.Value}");
        }

        if (count.HasValue)
        {
            query.Add($"count={count.Value}");
        }

        var queryString = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return await GetAsync<PaginatedScimUsers>($"/api/public/scim/Users{queryString}", "Get SCIM Users",
            cancellationToken);
    }

    public async Task<ScimUser> CreateUserAsync(CreateScimUserRequest request,
        CancellationToken cancellationToken = default)
    {
        // This method uses different content type (application/scim+json), so using manual pattern
        var json = JsonSerializer.Serialize(request, JsonOptions);
        var content = new StringContent(json, Encoding.UTF8, "application/scim+json");

        var response = await _httpClient.PostAsync("/api/public/scim/Users", content, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new LangfuseApiException((int)response.StatusCode, $"Failed to create SCIM user: {errorContent}");
        }

        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);
        return JsonSerializer.Deserialize<ScimUser>(responseContent, JsonOptions)
               ?? throw new LangfuseApiException(500, "Failed to deserialize response");
    }

    public async Task<ScimUser> GetUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        return await GetAsync<ScimUser>($"/api/public/scim/Users/{Uri.EscapeDataString(userId)}", "Get SCIM User",
            cancellationToken);
    }

    public async Task DeleteUserAsync(string userId, CancellationToken cancellationToken = default)
    {
        await DeleteAsync($"/api/public/scim/Users/{Uri.EscapeDataString(userId)}", "Delete SCIM User",
            cancellationToken);
    }

    public async Task<ScimUser> ReplaceUserAsync(string userId, ReplaceScimUserRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return await PutAsync<ScimUser>($"/api/public/scim/Users/{EscapeId(userId, nameof(userId))}",
            request, "Replace SCIM User", cancellationToken);
    }

    public async Task<ScimUser?> PatchUserAsync(string userId, ScimPatchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var endpoint = $"/api/public/scim/Users/{EscapeId(userId, nameof(userId))}";
        var content = new StringContent(JsonSerializer.Serialize(request, JsonOptions), Encoding.UTF8,
            "application/json");

        const string operationName = "Patch SCIM User";
        if (_logger.IsEnabled(LogLevel.Debug))
        {
            _logger.LogDebug("Starting {Operation} request to {Endpoint}", operationName, endpoint);
        }

        try
        {
            var response = await _httpClient.PatchAsync(endpoint, content, cancellationToken);
            await EnsureSuccessStatusCodeAsync(response);

            // Deactivating a user removes them, and the server then answers 204 with no body.
            if (response.StatusCode == HttpStatusCode.NoContent)
            {
                return null;
            }

            var user = await response.Content.ReadFromJsonAsync<ScimUser>(JsonOptions, cancellationToken)
                       ?? throw new LangfuseApiException((int)HttpStatusCode.InternalServerError,
                           $"Failed to deserialize {operationName} response");

            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("Successfully completed {Operation} request to {Endpoint}", operationName, endpoint);
            }

            return user;
        }
        catch (TaskCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Request for {Operation} to {Endpoint} was cancelled", operationName, endpoint);
            throw;
        }
        catch (TaskCanceledException ex)
        {
            // HttpClient.Timeout shows up as a cancellation the caller did not request.
            _logger.LogWarning("Request for {Operation} to {Endpoint} timed out", operationName, endpoint);
            throw new LangfuseApiException((int)HttpStatusCode.RequestTimeout,
                $"{operationName} request timed out", ex);
        }
        catch (LangfuseApiException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during {Operation} request to {Endpoint}", operationName, endpoint);
            throw new LangfuseApiException((int)HttpStatusCode.InternalServerError,
                $"An unexpected error occurred during {operationName}", ex);
        }
    }

    public async Task<PaginatedScimGroups> GetGroupsAsync(
        string? filter = null,
        int? startIndex = null,
        int? count = null,
        string? excludedAttributes = null,
        CancellationToken cancellationToken = default)
    {
        var query = new List<string>();
        if (!string.IsNullOrEmpty(filter))
        {
            query.Add($"filter={Uri.EscapeDataString(filter)}");
        }

        if (startIndex.HasValue)
        {
            query.Add($"startIndex={startIndex.Value}");
        }

        if (count.HasValue)
        {
            query.Add($"count={count.Value}");
        }

        if (!string.IsNullOrEmpty(excludedAttributes))
        {
            query.Add($"excludedAttributes={Uri.EscapeDataString(excludedAttributes)}");
        }

        var queryString = query.Count > 0 ? "?" + string.Join("&", query) : "";
        return await GetAsync<PaginatedScimGroups>($"/api/public/scim/Groups{queryString}", "Get SCIM Groups",
            cancellationToken);
    }

    public async Task<ScimGroup> CreateGroupAsync(ScimGroupRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return await PostAsync<ScimGroup>("/api/public/scim/Groups", request, "Create SCIM Group",
            cancellationToken);
    }

    public async Task<ScimGroup> GetGroupAsync(string groupId, string? excludedAttributes = null,
        CancellationToken cancellationToken = default)
    {
        return await GetAsync<ScimGroup>(GroupEndpoint(groupId, excludedAttributes), "Get SCIM Group",
            cancellationToken);
    }

    public async Task<ScimGroup> ReplaceGroupAsync(string groupId, ScimGroupRequest request,
        string? excludedAttributes = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return await PutAsync<ScimGroup>(GroupEndpoint(groupId, excludedAttributes), request,
            "Replace SCIM Group", cancellationToken);
    }

    public async Task<ScimGroup> PatchGroupAsync(string groupId, ScimPatchRequest request,
        string? excludedAttributes = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return await PatchAsync<ScimGroup>(GroupEndpoint(groupId, excludedAttributes), request,
            "Patch SCIM Group", cancellationToken);
    }

    public async Task DeleteGroupAsync(string groupId, CancellationToken cancellationToken = default)
    {
        await DeleteAsync(GroupEndpoint(groupId, null), "Delete SCIM Group", cancellationToken);
    }

    private static string GroupEndpoint(string groupId, string? excludedAttributes)
    {
        var endpoint = $"/api/public/scim/Groups/{EscapeId(groupId, nameof(groupId))}";
        return string.IsNullOrEmpty(excludedAttributes)
            ? endpoint
            : $"{endpoint}?excludedAttributes={Uri.EscapeDataString(excludedAttributes)}";
    }

    private static string EscapeId(string id, string paramName)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("ID cannot be null or empty", paramName);
        }

        return Uri.EscapeDataString(id);
    }
}
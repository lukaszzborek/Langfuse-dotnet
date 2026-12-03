namespace zborek.Langfuse.Models.Model;

/// <summary>
///     Request parameters for listing organization models.
/// </summary>
public class OrganizationModelListRequest
{
    /// <summary>
    ///     Page number, starts at 1.
    /// </summary>
    public int? Page { get; set; }

    /// <summary>
    ///     Number of items per page. Maximum 100, default 50.
    /// </summary>
    public int? Limit { get; set; }

    /// <summary>
    ///     Which definitions to return. The API defaults to <see cref="OrganizationModelScopeFilter.Organization" />.
    /// </summary>
    public OrganizationModelScopeFilter? Scope { get; set; }

    /// <summary>
    ///     Case-insensitive substring match on the model name.
    /// </summary>
    public string? Search { get; set; }
}

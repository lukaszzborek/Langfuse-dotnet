using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.Model;

/// <summary>
///     Which model definitions an organization model list returns.
/// </summary>
[JsonConverter(typeof(UppercaseEnumConverter<OrganizationModelScopeFilter>))]
public enum OrganizationModelScopeFilter
{
    /// <summary>
    ///     The organization's own models.
    /// </summary>
    Organization,

    /// <summary>
    ///     The read-only models Langfuse maintains.
    /// </summary>
    Langfuse,

    /// <summary>
    ///     Both organization and Langfuse models.
    /// </summary>
    All
}

using System.Text.Json.Serialization;
using zborek.Langfuse.Converters;

namespace zborek.Langfuse.Models.Model;

/// <summary>
///     Owner of a model definition. Project definitions take precedence over organization definitions, which take
///     precedence over Langfuse definitions.
/// </summary>
[JsonConverter(typeof(UppercaseEnumConverter<ModelScope>))]
public enum ModelScope
{
    /// <summary>
    ///     Defined by the project. Only these models can be changed through the project models API.
    /// </summary>
    Project,

    /// <summary>
    ///     Defined by the organization.
    /// </summary>
    Organization,

    /// <summary>
    ///     Maintained by Langfuse. Read-only.
    /// </summary>
    Langfuse
}

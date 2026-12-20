using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Shouldly;
using YamlDotNet.Serialization;
using zborek.Langfuse.Client;

namespace zborek.Langfuse.Tests.Models;

/// <summary>
///     Fails when a public model lacks a property or enum value that langfuse-openapi.yml declares.
///     Only spec to model is checked; extra model members are allowed.
/// </summary>
public class OpenApiSpecTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private static readonly string[] StrippablePrefixes = ["unstable", "scim"];

    // Known accepted differences, keyed by schema name ("Schema") or "Schema.member" / "Schema=enumValue".
    private static readonly Dictionary<string, string> Allowed = new()
    {
        // The spec schema is the OTLP wire span; the type of the same name is the tracing class.
        ["OtelSpan"] = "name collision with the tracing class"
    };

    [Fact]
    public void Models_CoverEverySpecPropertyAndEnumValue()
    {
        var schemas = LoadSchemas();
        var types = typeof(ILangfuseClient).Assembly.GetExportedTypes()
            .ToLookup(t => t.Name.Split('`')[0].ToLowerInvariant());

        var failures = new List<string>();
        var checkedSchemas = 0;

        foreach (var (name, schema) in schemas)
        {
            if (Allowed.ContainsKey(name))
            {
                continue;
            }

            var isEnum = schema.TryGetValue("enum", out var enumValues) && enumValues is List<object> list &&
                         list.All(v => v is string);
            var properties = isEnum ? [] : CollectProperties(name, schemas);
            if (!isEnum && properties.Count == 0)
            {
                continue; // oneOf unions, aliases and free-form schemas have no fixed shape to check
            }

            var candidates = Candidates(name).SelectMany(c => types[c.ToLowerInvariant()]).Distinct().ToList();
            if (candidates.Count == 0)
            {
                // Many models are named differently from their schema (Comment, Score, ...) or belong to
                // endpoints that are not implemented yet (unstable topic maps, dashboards), so a missing
                // type is not an error. The guard below catches a name matching that stops working.
                continue;
            }

            checkedSchemas++;

            var problems = candidates
                .Select(t => isEnum
                    ? CheckEnum(name, t, ((List<object>)enumValues!).Cast<string>())
                    : CheckObject(name, t, properties))
                .ToList();

            // Several types can share a name; the schema is covered when one of them has everything.
            if (problems.All(p => p.Count > 0))
            {
                failures.AddRange(problems[0]);
            }
        }

        checkedSchemas.ShouldBeGreaterThan(150, "schema to model name matching found too few models");

        var message = string.Join(Environment.NewLine, failures.OrderBy(f => f, StringComparer.Ordinal));
        failures.ShouldBeEmpty($"{failures.Count} spec differences:{Environment.NewLine}{message}");
    }

    private static List<string> CheckObject(string schema, Type type, HashSet<string> specProperties)
    {
        var modelProperties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name)
            .Where(n => n is not null)
            .ToHashSet();

        return specProperties
            .Where(p => !modelProperties.Contains(p) && !Allowed.ContainsKey($"{schema}.{p}"))
            .Select(p => $"{schema}.{p}: missing on {type.FullName}")
            .ToList();
    }

    private static List<string> CheckEnum(string schema, Type type, IEnumerable<string> specValues)
    {
        if (!type.IsEnum)
        {
            return [$"{schema}: spec enum but {type.FullName} is not an enum"];
        }

        var wireValues = Enum.GetValues(type).Cast<object>()
            .Select(v => JsonSerializer.SerializeToElement(v, type, JsonOptions))
            .Where(e => e.ValueKind == JsonValueKind.String)
            .Select(e => e.GetString())
            .ToHashSet();

        return specValues
            .Where(v => !wireValues.Contains(v) && !Allowed.ContainsKey($"{schema}={v}"))
            .Select(v => $"{schema}={v}: missing on {type.FullName}")
            .ToList();
    }

    private static IEnumerable<string> Candidates(string schemaName)
    {
        yield return schemaName;
        foreach (var prefix in StrippablePrefixes)
        {
            if (schemaName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) && schemaName.Length > prefix.Length)
            {
                yield return schemaName[prefix.Length..];
            }
        }
    }

    private static HashSet<string> CollectProperties(string name, Dictionary<string, Dictionary<object, object>> schemas,
        HashSet<string>? visited = null)
    {
        visited ??= [];
        var result = new HashSet<string>();
        if (!visited.Add(name) || !schemas.TryGetValue(name, out var schema))
        {
            return result;
        }

        if (schema.TryGetValue("properties", out var props) && props is Dictionary<object, object> propMap)
        {
            result.UnionWith(propMap.Keys.Cast<string>());
        }

        if (schema.TryGetValue("allOf", out var allOf) && allOf is List<object> parts)
        {
            foreach (var part in parts.OfType<Dictionary<object, object>>())
            {
                if (part.TryGetValue("$ref", out var reference))
                {
                    result.UnionWith(CollectProperties(((string)reference).Split('/')[^1], schemas, visited));
                }
                else if (part.TryGetValue("properties", out var inline) && inline is Dictionary<object, object> inlineMap)
                {
                    result.UnionWith(inlineMap.Keys.Cast<string>());
                }
            }
        }

        return result;
    }

    private static Dictionary<string, Dictionary<object, object>> LoadSchemas()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "langfuse-openapi.yml")))
        {
            directory = directory.Parent;
        }

        directory.ShouldNotBeNull("langfuse-openapi.yml not found above the test output directory");

        var spec = new DeserializerBuilder().Build().Deserialize<Dictionary<string, object>>(
            File.ReadAllText(Path.Combine(directory.FullName, "langfuse-openapi.yml")));
        var components = (Dictionary<object, object>)spec["components"];
        var schemas = (Dictionary<object, object>)components["schemas"];

        return schemas.ToDictionary(kv => (string)kv.Key, kv => (Dictionary<object, object>)kv.Value);
    }
}

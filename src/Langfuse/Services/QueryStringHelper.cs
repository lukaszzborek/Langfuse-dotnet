using System.Globalization;
using System.Web;
using zborek.Langfuse.Models.AnnotationQueue;
using zborek.Langfuse.Models.Comment;
using zborek.Langfuse.Models.Dataset;
using zborek.Langfuse.Models.Experiment;
using zborek.Langfuse.Models.Model;
using zborek.Langfuse.Models.ObservationV2;
using zborek.Langfuse.Models.Prompt;
using zborek.Langfuse.Models.Score;
using zborek.Langfuse.Models.Skill;

namespace zborek.Langfuse.Services;

/// <summary>
///     Helper class for building query strings from request objects
/// </summary>
internal static class QueryStringHelper
{
    /// <summary>
    ///     Builds a query string from optional page and limit parameters
    /// </summary>
    /// <param name="page">Optional 1-based page number</param>
    /// <param name="limit">Optional maximum number of items per page</param>
    /// <returns>Query string starting with '?', or an empty string when both are null</returns>
    public static string BuildPageLimitQuery(int? page, int? limit)
    {
        var parameters = new List<string>();

        if (page.HasValue)
        {
            parameters.Add($"page={page.Value}");
        }

        if (limit.HasValue)
        {
            parameters.Add($"limit={limit.Value}");
        }

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from optional limit and cursor parameters
    /// </summary>
    /// <param name="limit">Optional maximum number of items per page</param>
    /// <param name="cursor">Optional opaque cursor returned by the previous page</param>
    /// <param name="target">Optional target filter</param>
    /// <returns>Query string starting with '?', or an empty string when all are null</returns>
    public static string BuildCursorLimitQuery(int? limit, string? cursor, string? target = null)
    {
        var parameters = new List<string>();
        AddParameter(parameters, "limit", limit);
        AddParameter(parameters, "cursor", cursor);
        AddParameter(parameters, "target", target);
        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from optional version, label and includeContent parameters
    /// </summary>
    /// <param name="version">Optional version number</param>
    /// <param name="label">Optional label</param>
    /// <param name="includeContent">Optional flag to include file content</param>
    /// <param name="resolve">Optional flag to resolve prompt dependencies</param>
    /// <returns>Query string starting with '?', or an empty string when all are null</returns>
    public static string BuildVersionLabelQuery(int? version, string? label, bool? includeContent = null,
        bool? resolve = null)
    {
        var parameters = new List<string>();
        AddParameter(parameters, "version", version);
        AddParameter(parameters, "label", label);
        AddParameter(parameters, "includeContent", includeContent);
        AddParameter(parameters, "resolve", resolve);
        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a prompt list request
    /// </summary>
    /// <param name="request">The prompt list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(PromptListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "name", request.Name);
        AddParameter(parameters, "label", request.Label);
        AddParameter(parameters, "tag", request.Tag);
        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "fromUpdatedAt", request.FromUpdatedAt?.ToString("O"));
        AddParameter(parameters, "toUpdatedAt", request.ToUpdatedAt?.ToString("O"));
        AddParameter(parameters, "filter", request.Filter);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a v3 prompt list request
    /// </summary>
    /// <param name="request">The v3 prompt list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(PromptListV3Request? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "name", request.Name);
        AddParameter(parameters, "label", request.Label);
        AddParameter(parameters, "tag", request.Tag);
        AddParameter(parameters, "version", request.Version);
        AddParameter(parameters, "cursor", request.Cursor);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "fromUpdatedAt", request.FromUpdatedAt?.ToString("O"));
        AddParameter(parameters, "toUpdatedAt", request.ToUpdatedAt?.ToString("O"));
        AddParameter(parameters, "filter", request.Filter);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a skill list request
    /// </summary>
    /// <param name="request">The skill list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(SkillListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "name", request.Name);
        AddParameter(parameters, "search", request.Search);
        AddParameter(parameters, "tag", request.Tag);
        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "fromUpdatedAt", request.FromUpdatedAt?.ToString("O"));
        AddParameter(parameters, "toUpdatedAt", request.ToUpdatedAt?.ToString("O"));

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string with a comma-separated list of skill file hashes
    /// </summary>
    /// <param name="sha256Hashes">Base64 SHA-256 hashes of the files</param>
    /// <returns>Query string starting with '?'</returns>
    public static string BuildSkillFileContentsQuery(IEnumerable<string> sha256Hashes)
    {
        var parameters = new List<string>();
        AddParameter(parameters, "sha256Hashes", string.Join(",", sha256Hashes));
        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a dataset list request
    /// </summary>
    /// <param name="request">The dataset list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(DatasetListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a model list request
    /// </summary>
    /// <param name="request">The model list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(ModelListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "scope", request.Scope?.ToString().ToUpperInvariant());

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from an organization model list request
    /// </summary>
    /// <param name="request">The organization model list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(OrganizationModelListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "scope", request.Scope?.ToString().ToUpperInvariant());
        AddParameter(parameters, "search", request.Search);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a comment list request
    /// </summary>
    /// <param name="request">The comment list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(CommentListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "objectType", request.ObjectType);
        AddParameter(parameters, "objectId", request.ObjectId);
        AddParameter(parameters, "authorUserId", request.AuthorUserId);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a dataset item list request
    /// </summary>
    /// <param name="request">The dataset item list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(DatasetItemListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "datasetName", request.DatasetName);
        AddParameter(parameters, "sourceTraceId", request.SourceTraceId);
        AddParameter(parameters, "sourceObservationId", request.SourceObservationId);
        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "version", request.Version?.ToString("O"));

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a score configuration list request
    /// </summary>
    /// <param name="request">The score configuration list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(ScoreConfigListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "page", request.Page);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from an annotation queue list request
    /// </summary>
    /// <param name="request">The annotation queue list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(AnnotationQueueListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from an annotation queue item list request
    /// </summary>
    /// <param name="request">The annotation queue item list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(AnnotationQueueItemListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "status", request.Status?.ToString().ToUpperInvariant());
        AddParameter(parameters, "page", request.Page);
        AddParameter(parameters, "limit", request.Limit);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from an observations V2 request
    /// </summary>
    /// <param name="request">The observations V2 request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(ObservationsV2Request? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "fields", request.Fields);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "cursor", request.Cursor);
#pragma warning disable CS0618 // Type or member is obsolete
        AddParameter(parameters, "parseIoAsJson", request.ParseIoAsJson);
#pragma warning restore CS0618
        AddParameter(parameters, "name", request.Name);
        AddParameter(parameters, "userId", request.UserId);
        AddParameter(parameters, "type", request.Type);
        AddParameter(parameters, "traceId", request.TraceId);
        AddParameter(parameters, "sessionId", request.SessionId);
        AddParameter(parameters, "level", request.Level?.ToString().ToUpperInvariant());
        AddParameter(parameters, "parentObservationId", request.ParentObservationId);
        AddParameter(parameters, "isRootObservation", request.IsRootObservation);
        AddParameter(parameters, "fromStartTime", request.FromStartTime?.ToString("O"));
        AddParameter(parameters, "toStartTime", request.ToStartTime?.ToString("O"));
        AddParameter(parameters, "version", request.Version);
        AddParameter(parameters, "filter", request.Filter);
        AddParameter(parameters, "expandMetadata", request.ExpandMetadata);

        // Handle environment array parameter
        if (request.Environment is { Count: > 0 })
        {
            foreach (var env in request.Environment)
            {
                AddParameter(parameters, "environment", env);
            }
        }

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from an experiment list request
    /// </summary>
    /// <param name="request">The experiment list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(ExperimentListRequest request)
    {
        var parameters = new List<string>();

        AddParameter(parameters, "fields", request.Fields);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "scoreLimit", request.ScoreLimit);
        AddParameter(parameters, "cursor", request.Cursor);
        AddParameter(parameters, "fromStartTime", request.FromStartTime.ToString("O"));
        AddParameter(parameters, "toStartTime", request.ToStartTime?.ToString("O"));
        AddParameter(parameters, "id", request.Id);
        AddParameter(parameters, "name", request.Name);
        AddParameter(parameters, "datasetId", request.DatasetId);
        AddParameter(parameters, "filter", request.Filter);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from an experiment item list request
    /// </summary>
    /// <param name="request">The experiment item list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(ExperimentItemListRequest request)
    {
        var parameters = new List<string>();

        AddParameter(parameters, "fields", request.Fields);
        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "scoreLimit", request.ScoreLimit);
        AddParameter(parameters, "cursor", request.Cursor);
        AddParameter(parameters, "fromStartTime", request.FromStartTime.ToString("O"));
        AddParameter(parameters, "toStartTime", request.ToStartTime?.ToString("O"));
        AddParameter(parameters, "experimentId", request.ExperimentId);
        AddParameter(parameters, "experimentName", request.ExperimentName);
        AddParameter(parameters, "experimentItemId", request.ExperimentItemId);
        AddParameter(parameters, "datasetId", request.DatasetId);
        AddParameter(parameters, "filter", request.Filter);

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    /// <summary>
    ///     Builds a query string from a v3 score list request
    /// </summary>
    /// <param name="request">The v3 score list request</param>
    /// <returns>Query string</returns>
    public static string BuildQueryString(ScoreV3ListRequest? request)
    {
        if (request == null)
        {
            return string.Empty;
        }

        var parameters = new List<string>();

        AddParameter(parameters, "limit", request.Limit);
        AddParameter(parameters, "cursor", request.Cursor);
        AddParameter(parameters, "fields", request.Fields);
        AddParameter(parameters, "id", request.Id);
        AddParameter(parameters, "name", request.Name);
        AddParameter(parameters, "source", request.Source);
        AddParameter(parameters, "dataType", request.DataType);
        AddParameter(parameters, "environment", request.Environment);
        AddParameter(parameters, "configId", request.ConfigId);
        AddParameter(parameters, "queueId", request.QueueId);
        AddParameter(parameters, "authorUserId", request.AuthorUserId);
        AddParameter(parameters, "value", request.Value);
        AddParameter(parameters, "valueMin", request.ValueMin?.ToString(CultureInfo.InvariantCulture));
        AddParameter(parameters, "valueMax", request.ValueMax?.ToString(CultureInfo.InvariantCulture));
        AddParameter(parameters, "traceId", request.TraceId);
        AddParameter(parameters, "sessionId", request.SessionId);
        AddParameter(parameters, "observationId", request.ObservationId);
        AddParameter(parameters, "experimentId", request.ExperimentId);
        AddParameter(parameters, "fromTimestamp", request.FromTimestamp?.ToString("O"));
        AddParameter(parameters, "toTimestamp", request.ToTimestamp?.ToString("O"));

        return parameters.Count > 0 ? "?" + string.Join("&", parameters) : string.Empty;
    }

    private static void AddParameter(List<string> parameters, string name, object? value)
    {
        if (value != null)
        {
            var valueString = value switch
            {
                int intValue => intValue.ToString(CultureInfo.InvariantCulture),
                bool boolValue => boolValue ? "true" : "false",
                DateTime dateTime => dateTime.ToString("O"),
                _ => value.ToString()
            };

            if (!string.IsNullOrEmpty(valueString))
            {
                parameters.Add($"{HttpUtility.UrlEncode(name)}={HttpUtility.UrlEncode(valueString)}");
            }
        }
    }
}
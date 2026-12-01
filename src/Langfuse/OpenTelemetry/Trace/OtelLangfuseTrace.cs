using System.Diagnostics;
using OpenTelemetry;
using zborek.Langfuse.OpenTelemetry.Models;

namespace zborek.Langfuse.OpenTelemetry.Trace;

/// <summary>
///     OpenTelemetry-based Langfuse trace that manages activities using Activity.Current for parent-child relationships.
///     Context propagation is handled via Baggage and ActivityListener.
///     Can be registered as scoped service and used with StartTrace() for lazy initialization.
/// </summary>
public class OtelLangfuseTrace : IOtelLangfuseTrace
{
    /// <summary>
    ///     The ActivitySource name used by Langfuse traces.
    /// </summary>
    public const string ActivitySourceName = "Langfuse";

    private static readonly ActivitySource DefaultActivitySource = new(ActivitySourceName);

    private readonly ActivitySource _activitySource;
    private bool _disposed;
    private bool _started;

    /// <summary>
    ///     The root trace activity.
    /// </summary>
    public Activity? TraceActivity { get; private set; }

    /// <summary>
    ///     Gets whether a trace is currently active.
    /// </summary>
    public bool HasActiveTrace => _started && TraceActivity != null;

    /// <summary>
    ///     Creates a new OtelLangfuseTrace without starting a trace.
    ///     Use StartTrace() to begin tracing.
    /// </summary>
    public OtelLangfuseTrace()
        : this(DefaultActivitySource)
    {
    }

    /// <summary>
    ///     Creates a new OtelLangfuseTrace with a custom ActivitySource without starting a trace.
    ///     Use StartTrace() to begin tracing.
    /// </summary>
    public OtelLangfuseTrace(ActivitySource activitySource)
    {
        _activitySource = activitySource;
    }

    /// <summary>
    ///     Creates a new OtelLangfuseTrace and immediately starts the trace.
    ///     Convenience constructor for immediate trace creation.
    /// </summary>
    /// <param name="traceName">The name of the trace.</param>
    /// <param name="userId">Optional user ID for the trace.</param>
    /// <param name="sessionId">Optional session ID for the trace.</param>
    /// <param name="version">Optional version string.</param>
    /// <param name="release">Optional release string.</param>
    /// <param name="environment">Optional deployment environment (e.g., "production", "staging").</param>
    /// <param name="tags">Optional tags for the trace.</param>
    /// <param name="input">Optional input for the trace.</param>
    /// <param name="isRoot">If true, creates a new root trace (new TraceId) ignoring any current activity context.</param>
    public OtelLangfuseTrace(
        string traceName,
        string? userId = null,
        string? sessionId = null,
        string? version = null,
        string? release = null,
        string? environment = null,
        IEnumerable<string>? tags = null,
        object? input = null,
        bool isRoot = false)
        : this(DefaultActivitySource)
    {
        StartTrace(traceName, userId, sessionId, version, release, environment, tags, input, isRoot);
    }

    /// <summary>
    ///     Creates a new OtelLangfuseTrace with a custom ActivitySource and immediately starts the trace.
    /// </summary>
    public OtelLangfuseTrace(
        ActivitySource activitySource,
        string traceName,
        string? userId = null,
        string? sessionId = null,
        string? version = null,
        string? release = null,
        string? environment = null,
        IEnumerable<string>? tags = null,
        object? input = null,
        bool isRoot = false)
        : this(activitySource)
    {
        StartTrace(traceName, userId, sessionId, version, release, environment, tags, input, isRoot);
    }

    /// <summary>
    ///     Starts the trace with the specified parameters.
    /// </summary>
    /// <param name="traceName">The name of the trace.</param>
    /// <param name="userId">Optional user ID for the trace.</param>
    /// <param name="sessionId">Optional session ID for the trace.</param>
    /// <param name="version">Optional version string.</param>
    /// <param name="release">Optional release string.</param>
    /// <param name="environment">Optional deployment environment (e.g., "production", "staging").</param>
    /// <param name="tags">Optional tags for the trace.</param>
    /// <param name="input">Optional input for the trace.</param>
    /// <param name="isRoot">If true, creates a new root trace (new TraceId) ignoring any current activity context.</param>
    /// <returns>This trace instance for fluent API.</returns>
    public IOtelLangfuseTrace StartTrace(
        string traceName,
        string? userId = null,
        string? sessionId = null,
        string? version = null,
        string? release = null,
        string? environment = null,
        IEnumerable<string>? tags = null,
        object? input = null,
        bool isRoot = false)
    {
        if (_started)
        {
            throw new InvalidOperationException(
                "A trace is already active. Only one trace per instance is allowed.");
        }

        // Set context in Baggage for auto-enrichment by ActivityListener
        SetBaggageContext(userId, sessionId, version, release, environment, tags);

        var config = new TraceConfig
        {
            UserId = userId,
            SessionId = sessionId,
            Version = version,
            Environment = environment,
            Tags = tags?.ToList()
        };

        TraceActivity = GenAiActivityHelper.CreateTraceActivity(_activitySource, traceName, config, isRoot);

        if (input != null && TraceActivity != null)
        {
            GenAiActivityHelper.SetTraceInput(TraceActivity, input);
        }

        _started = true;
        return this;
    }

    /// <summary>
    ///     Disposes the trace activity and clears Baggage context.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _started = false;
        ClearBaggageContext();
        TraceActivity?.Dispose();
        TraceActivity = null;
        GC.SuppressFinalize(this);
    }

    /// <summary>
    ///     Sets the trace name.
    /// </summary>
    public void SetTraceName(string name)
    {
        if (TraceActivity is null)
        {
            return;
        }

        TraceActivity.SetTag(LangfuseAttributes.TraceName, name);
        TraceActivity.DisplayName = name;
    }

    /// <summary>
    ///     Sets trace-level input.
    /// </summary>
    public void SetInput(object input)
    {
        if (TraceActivity is null)
        {
            return;
        }

        GenAiActivityHelper.SetTraceInput(TraceActivity, input);
    }

    /// <summary>
    ///     Sets trace-level output.
    /// </summary>
    public void SetOutput(object output)
    {
        if (TraceActivity is null)
        {
            return;
        }

        GenAiActivityHelper.SetTraceOutput(TraceActivity, output);
    }

    /// <summary>
    ///     Marks the entire trace as skipped. Skipped traces and all their observations
    ///     will not be exported to Langfuse.
    /// </summary>
    public void Skip()
    {
        if (TraceActivity is null)
        {
            return;
        }

        TraceActivity.IsAllDataRequested = false;
        TraceActivity.ActivityTraceFlags &= ~ActivityTraceFlags.Recorded;
    }

    /// <summary>
    ///     Sets the trace ID.
    /// </summary>
    public void SetTraceId(string traceId)
    {
        GenAiActivityHelper.SetTraceId(TraceActivity, traceId);
    }

    /// <summary>
    ///     Sets the user ID on the trace.
    /// </summary>
    public void SetUserId(string userId)
    {
        GenAiActivityHelper.SetUserId(TraceActivity, userId);
    }

    /// <summary>
    ///     Sets the session ID on the trace.
    /// </summary>
    public void SetSessionId(string sessionId)
    {
        GenAiActivityHelper.SetSessionId(TraceActivity, sessionId);
    }

    /// <summary>
    ///     Sets the environment on the trace.
    /// </summary>
    public void SetEnvironment(string environment)
    {
        GenAiActivityHelper.SetEnvironment(TraceActivity, environment);
    }

    /// <summary>
    ///     Sets the release on the trace.
    /// </summary>
    public void SetRelease(string release)
    {
        GenAiActivityHelper.SetRelease(TraceActivity, release);
    }

    /// <summary>
    ///     Sets the version on the trace.
    /// </summary>
    public void SetVersion(string version)
    {
        GenAiActivityHelper.SetVersion(TraceActivity, version);
    }

    /// <summary>
    ///     Sets whether the trace is public.
    /// </summary>
    public void SetPublic(bool isPublic)
    {
        GenAiActivityHelper.SetTracePublic(TraceActivity, isPublic);
    }

    /// <summary>
    ///     Sets trace metadata.
    /// </summary>
    public void SetMetadata(string key, object value)
    {
        GenAiActivityHelper.SetTraceMetadata(TraceActivity, key, value);
    }

    /// <summary>
    ///     Sets trace tags.
    /// </summary>
    public void SetTags(IEnumerable<string> tags)
    {
        GenAiActivityHelper.SetTraceTags(TraceActivity, tags);
    }

    /// <summary>
    ///     Creates a span observation.
    /// </summary>
    /// <param name="name">The span name.</param>
    /// <param name="type">Optional span type (e.g., "workflow", "retrieval").</param>
    /// <param name="description">Optional description.</param>
    /// <param name="input">Optional input data.</param>
    /// <param name="configure">Optional action to configure the span.</param>
    public OtelSpan CreateSpan(
        string name,
        string? type = null,
        string? description = null,
        object? input = null,
        Action<OtelSpan>? configure = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelSpan(null);
        }

        var config = new SpanConfig
        {
            SpanType = type,
            Description = description
        };

        var activity = GenAiActivityHelper.CreateSpanActivity(_activitySource, name, config);
        var span = new OtelSpan(activity);

        if (input != null)
        {
            span.SetInput(input);
        }

        configure?.Invoke(span);
        return span;
    }

    /// <summary>
    ///     Creates a generation (LLM call) observation.
    /// </summary>
    /// <param name="name">The generation name.</param>
    /// <param name="model">The model name (e.g., "gpt-4").</param>
    /// <param name="provider">Provider name (e.g., "openai").</param>
    /// <param name="input">Optional input (messages or prompt).</param>
    /// <param name="configure">Optional action to configure the generation.</param>
    public OtelGeneration CreateGeneration(
        string name,
        string model,
        string provider,
        object? input = null,
        Action<OtelGeneration>? configure = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelGeneration(null);
        }

        var config = new GenAiChatCompletionConfig
        {
            Model = model,
            Provider = provider
        };

        var activity = GenAiActivityHelper.CreateChatCompletionActivity(_activitySource, name, config);
        var generation = new OtelGeneration(activity);

        if (input != null)
        {
            generation.SetInput(input);
        }

        configure?.Invoke(generation);
        return generation;
    }

    /// <summary>
    ///     Creates a tool call observation.
    /// </summary>
    /// <param name="name">The observation name.</param>
    /// <param name="toolName">The tool name.</param>
    /// <param name="toolDescription">Optional tool description.</param>
    /// <param name="toolType">Tool type (default: "function").</param>
    /// <param name="input">Optional input arguments.</param>
    /// <param name="configure">Optional action to configure the tool call.</param>
    public OtelToolCall CreateToolCall(
        string name,
        string toolName,
        string? toolDescription = null,
        string toolType = "function",
        object? input = null,
        Action<OtelToolCall>? configure = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelToolCall(null);
        }

        var activity = GenAiActivityHelper.CreateToolCallActivity(
            _activitySource, name, toolName, toolDescription, toolType);
        var toolCall = new OtelToolCall(activity);

        if (input != null)
        {
            toolCall.SetArguments(input);
        }

        configure?.Invoke(toolCall);
        return toolCall;
    }

    /// <summary>
    ///     Creates an event observation.
    /// </summary>
    /// <param name="name">The event name.</param>
    /// <param name="input">Optional input data.</param>
    /// <param name="output">Optional output data.</param>
    public OtelEvent CreateEvent(string name, object? input = null, object? output = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelEvent(null);
        }

        var activity = _activitySource.StartActivity(name);
        activity?.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeEvent);

        var otelEvent = new OtelEvent(activity);

        if (input != null)
        {
            otelEvent.SetInput(input);
        }

        if (output != null)
        {
            otelEvent.SetOutput(output);
        }

        return otelEvent;
    }

    /// <summary>
    ///     Creates an embedding observation.
    /// </summary>
    /// <param name="name">The embedding name.</param>
    /// <param name="model">The model name.</param>
    /// <param name="provider">Provider name.</param>
    /// <param name="input">Optional input text.</param>
    /// <param name="configure">Optional action to configure the embedding.</param>
    public OtelEmbedding CreateEmbedding(
        string name,
        string model,
        string provider,
        object? input = null,
        Action<OtelEmbedding>? configure = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelEmbedding(null);
        }

        var config = new GenAiEmbeddingsConfig
        {
            Model = model,
            Provider = provider
        };

        var activity = GenAiActivityHelper.CreateEmbeddingsActivity(_activitySource, name, config);
        var embedding = new OtelEmbedding(activity);

        if (input != null)
        {
            embedding.SetInput(input);
        }

        configure?.Invoke(embedding);
        return embedding;
    }

    /// <summary>
    ///     Creates an agent observation.
    /// </summary>
    /// <param name="name">The agent name.</param>
    /// <param name="agentId">The agent ID.</param>
    /// <param name="description">Optional agent description.</param>
    /// <param name="input">Optional input data.</param>
    /// <param name="configure">Optional action to configure the agent.</param>
    public OtelAgent CreateAgent(
        string name,
        string agentId,
        string? description = null,
        object? input = null,
        Action<OtelAgent>? configure = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelAgent(null);
        }

        // The agent runs in this process, so the spec records it as an internal invoke_agent span.
        var activity = _activitySource.StartActivity(name);
        activity?.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeAgent);
        activity?.SetTag(GenAiAttributes.OperationName, GenAiOperationNames.InvokeAgent);
        activity?.SetTag(GenAiAttributes.AgentId, agentId);
        activity?.SetTag(GenAiAttributes.AgentName, name);
        if (!string.IsNullOrEmpty(description))
        {
            activity?.SetTag(GenAiAttributes.AgentDescription, description);
        }

        var agent = new OtelAgent(activity);

        if (input != null)
        {
            agent.SetInput(input);
        }

        configure?.Invoke(agent);
        return agent;
    }

    /// <inheritdoc />
    public OtelRetriever CreateRetriever(
        string name,
        string? query = null,
        string? dataSourceId = null,
        Action<OtelRetriever>? configure = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelRetriever(null);
        }

        var activity = GenAiActivityHelper.CreateRetrievalActivity(_activitySource, name, query, dataSourceId);
        var retriever = new OtelRetriever(activity);

        if (!string.IsNullOrEmpty(query))
        {
            retriever.SetInput(query);
        }

        configure?.Invoke(retriever);
        return retriever;
    }

    /// <inheritdoc />
    public OtelMemory CreateMemoryOperation(
        string name,
        string memoryOperation,
        string? memoryStoreId = null,
        object? input = null,
        Action<OtelMemory>? configure = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelMemory(null);
        }

        var activity = GenAiActivityHelper.CreateMemoryActivity(_activitySource, name, memoryOperation, memoryStoreId);
        var memory = new OtelMemory(activity);

        if (input != null)
        {
            memory.SetInput(input);
        }

        configure?.Invoke(memory);
        return memory;
    }

    /// <inheritdoc />
    public OtelEvaluator CreateEvaluator(string name, object? input = null, Action<OtelEvaluator>? configure = null)
    {
        if (!HasActiveTrace)
        {
            return new OtelEvaluator(null);
        }

        var evaluator = new OtelEvaluator(GenAiActivityHelper.CreateObservationActivity(
            _activitySource, name, LangfuseAttributes.ObservationTypeEvaluator));

        if (input != null)
        {
            evaluator.SetInput(input);
        }

        configure?.Invoke(evaluator);
        return evaluator;
    }

    /// <inheritdoc />
    public OtelSpan CreateChain(string name, object? input = null, Action<OtelSpan>? configure = null)
    {
        return CreateTypedSpan(name, LangfuseAttributes.ObservationTypeChain, input, configure);
    }

    /// <inheritdoc />
    public OtelSpan CreateGuardrail(string name, object? input = null, Action<OtelSpan>? configure = null)
    {
        return CreateTypedSpan(name, LangfuseAttributes.ObservationTypeGuardrail, input, configure);
    }

    private OtelSpan CreateTypedSpan(string name, string observationType, object? input, Action<OtelSpan>? configure)
    {
        if (!HasActiveTrace)
        {
            return new OtelSpan(null);
        }

        var span = new OtelSpan(GenAiActivityHelper.CreateObservationActivity(_activitySource, name, observationType));

        if (input != null)
        {
            span.SetInput(input);
        }

        configure?.Invoke(span);
        return span;
    }

    /// <summary>
    ///     Creates a detached trace that is NOT managed by this instance.
    ///     Useful for parallel operations or background tasks.
    /// </summary>
    public static OtelLangfuseTrace CreateDetachedTrace(
        string traceName,
        string? userId = null,
        string? sessionId = null,
        string? version = null,
        string? release = null,
        string? environment = null,
        IEnumerable<string>? tags = null,
        object? input = null)
    {
        var trace = new OtelLangfuseTrace();
        trace.StartTrace(traceName, userId, sessionId, version, release, environment, tags, input, true);
        return trace;
    }

    private static void SetBaggageContext(
        string? userId,
        string? sessionId,
        string? version,
        string? release,
        string? environment,
        IEnumerable<string>? tags)
    {
        if (!string.IsNullOrEmpty(userId))
        {
            Baggage.SetBaggage(LangfuseAttributes.UserId, userId);
        }

        if (!string.IsNullOrEmpty(sessionId))
        {
            Baggage.SetBaggage(LangfuseAttributes.SessionId, sessionId);
        }

        if (!string.IsNullOrEmpty(version))
        {
            Baggage.SetBaggage(LangfuseAttributes.Version, version);
        }

        if (!string.IsNullOrEmpty(release))
        {
            Baggage.SetBaggage(LangfuseAttributes.Release, release);
        }

        if (!string.IsNullOrEmpty(environment))
        {
            Baggage.SetBaggage(LangfuseAttributes.Environment, environment);
        }

        if (tags != null)
        {
            Baggage.SetBaggage(LangfuseAttributes.TraceTags, string.Join(",", tags));
        }
    }

    private static void ClearBaggageContext()
    {
        Baggage.RemoveBaggage(LangfuseAttributes.UserId);
        Baggage.RemoveBaggage(LangfuseAttributes.SessionId);
        Baggage.RemoveBaggage(LangfuseAttributes.Version);
        Baggage.RemoveBaggage(LangfuseAttributes.Release);
        Baggage.RemoveBaggage(LangfuseAttributes.Environment);
        Baggage.RemoveBaggage(LangfuseAttributes.TraceTags);
    }
}
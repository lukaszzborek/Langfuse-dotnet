using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using zborek.Langfuse.OpenTelemetry.Models;

namespace zborek.Langfuse.OpenTelemetry;

/// <summary>
///     Helper class for creating OpenTelemetry activities with Gen AI semantic conventions.
///     Based on: https://opentelemetry.io/docs/specs/semconv/registry/attributes/gen-ai/
/// </summary>
public static class GenAiActivityHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    /// <summary>
    ///     Creates and configures an activity for a Gen AI chat completion operation.
    /// </summary>
    public static Activity? CreateChatCompletionActivity(
        ActivitySource activitySource,
        string operationName,
        GenAiChatCompletionConfig config)
    {
        var activity = activitySource.StartActivity(operationName, ActivityKind.Client);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeGeneration);

        activity.SetTag(GenAiAttributes.OperationName, GenAiOperationNames.Chat);
        activity.SetTag(GenAiAttributes.ProviderName, config.Provider);
        activity.SetTag(GenAiAttributes.RequestModel, config.Model);

        if (config.Temperature.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestTemperature, config.Temperature.Value);
        }

        if (config.TopP.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestTopP, config.TopP.Value);
        }

        if (config.TopK.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestTopK, config.TopK.Value);
        }

        if (config.MaxTokens.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestMaxTokens, config.MaxTokens.Value);
        }

        if (config.FrequencyPenalty.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestFrequencyPenalty, config.FrequencyPenalty.Value);
        }

        if (config.PresencePenalty.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestPresencePenalty, config.PresencePenalty.Value);
        }

        if (config.ChoiceCount.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestChoiceCount, config.ChoiceCount.Value);
        }

        if (config.Seed.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestSeed, config.Seed.Value);
        }

        if (config.StopSequences != null && config.StopSequences.Length > 0)
        {
            activity.SetTag(GenAiAttributes.RequestStopSequences, config.StopSequences);
        }

        if (config.Stream.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestStream, config.Stream.Value);
        }

        if (!string.IsNullOrEmpty(config.ReasoningLevel))
        {
            activity.SetTag(GenAiAttributes.RequestReasoningLevel, config.ReasoningLevel);
        }

        if (!string.IsNullOrEmpty(config.ServiceTier))
        {
            activity.SetTag(GenAiAttributes.RequestServiceTier, config.ServiceTier);
        }

        if (!string.IsNullOrEmpty(config.PreviousResponseId))
        {
            activity.SetTag(GenAiAttributes.RequestPreviousResponseId, config.PreviousResponseId);
        }

        if (!string.IsNullOrEmpty(config.OutputType))
        {
            activity.SetTag(GenAiAttributes.OutputType, config.OutputType);
        }

        if (!string.IsNullOrEmpty(config.ConversationId))
        {
            activity.SetTag(GenAiAttributes.ConversationId, config.ConversationId);
        }

        if (!string.IsNullOrEmpty(config.SystemInstructions))
        {
            activity.SetTag(GenAiAttributes.SystemInstructions, config.SystemInstructions);
        }

        // Tool definitions
        if (config.Tools != null && config.Tools.Count > 0)
        {
            activity.SetTag(GenAiAttributes.ToolDefinitions, JsonSerializer.Serialize(config.Tools, JsonOptions));
        }

        // Server info
        if (!string.IsNullOrEmpty(config.ServerAddress))
        {
            activity.SetTag(GenAiAttributes.ServerAddress, config.ServerAddress);
        }

        if (config.ServerPort.HasValue)
        {
            activity.SetTag(GenAiAttributes.ServerPort, config.ServerPort.Value);
        }

        if (!string.IsNullOrEmpty(config.PromptName))
        {
            SetPromptReference(activity, config.PromptName, config.PromptVersion);
        }

        if (config.Level.HasValue)
        {
            activity.SetTag(LangfuseAttributes.ObservationLevel, config.Level.Value.ToString().ToUpperInvariant());
        }

        if (config.Metadata != null && config.Metadata.Count > 0)
        {
            foreach (KeyValuePair<string, object> kvp in config.Metadata)
            {
                activity.SetTag($"{LangfuseAttributes.ObservationMetadataPrefix}{kvp.Key}", kvp.Value);
            }
        }

        return activity;
    }

    /// <summary>
    ///     Creates and configures an activity for a Gen AI text completion operation.
    /// </summary>
    public static Activity? CreateTextCompletionActivity(
        ActivitySource activitySource,
        string operationName,
        GenAiTextCompletionConfig config)
    {
        var activity = activitySource.StartActivity(operationName, ActivityKind.Client);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeGeneration);

        activity.SetTag(GenAiAttributes.OperationName, GenAiOperationNames.TextCompletion);
        activity.SetTag(GenAiAttributes.ProviderName, config.Provider);
        activity.SetTag(GenAiAttributes.RequestModel, config.Model);

        if (config.Temperature.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestTemperature, config.Temperature.Value);
        }

        if (config.MaxTokens.HasValue)
        {
            activity.SetTag(GenAiAttributes.RequestMaxTokens, config.MaxTokens.Value);
        }

        return activity;
    }

    /// <summary>
    ///     Creates and configures an activity for a Gen AI embeddings operation.
    /// </summary>
    public static Activity? CreateEmbeddingsActivity(
        ActivitySource activitySource,
        string operationName,
        string provider,
        string model)
    {
        return CreateEmbeddingsActivity(activitySource, operationName, new GenAiEmbeddingsConfig
        {
            Provider = provider,
            Model = model
        });
    }

    /// <summary>
    ///     Creates and configures an activity for a Gen AI embeddings operation with full configuration.
    /// </summary>
    public static Activity? CreateEmbeddingsActivity(
        ActivitySource activitySource,
        string operationName,
        GenAiEmbeddingsConfig config)
    {
        var activity = activitySource.StartActivity(operationName, ActivityKind.Client);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeEmbedding);

        activity.SetTag(GenAiAttributes.OperationName, GenAiOperationNames.Embeddings);
        activity.SetTag(GenAiAttributes.ProviderName, config.Provider);
        activity.SetTag(GenAiAttributes.RequestModel, config.Model);

        if (config.Dimensions.HasValue)
        {
            activity.SetTag(GenAiAttributes.EmbeddingsDimensionCount, config.Dimensions.Value);
        }

        if (config.EncodingFormats != null && config.EncodingFormats.Length > 0)
        {
            activity.SetTag(GenAiAttributes.RequestEncodingFormats, config.EncodingFormats);
        }

        if (!string.IsNullOrEmpty(config.ServerAddress))
        {
            activity.SetTag(GenAiAttributes.ServerAddress, config.ServerAddress);
        }

        if (config.ServerPort.HasValue)
        {
            activity.SetTag(GenAiAttributes.ServerPort, config.ServerPort.Value);
        }

        return activity;
    }

    /// <summary>
    ///     Creates and configures an activity for a Gen AI tool/function call operation.
    /// </summary>
    public static Activity? CreateToolCallActivity(
        ActivitySource activitySource,
        string operationName,
        string toolName,
        string? toolDescription = null,
        string toolType = "function",
        string? toolCallId = null)
    {
        var activity = activitySource.StartActivity(operationName);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeTool);

        activity.SetTag(GenAiAttributes.OperationName, GenAiOperationNames.ExecuteTool);
        activity.SetTag(GenAiAttributes.ToolName, toolName);
        activity.SetTag(GenAiAttributes.ToolType, toolType);

        if (!string.IsNullOrEmpty(toolDescription))
        {
            activity.SetTag(GenAiAttributes.ToolDescription, toolDescription);
        }

        if (!string.IsNullOrEmpty(toolCallId))
        {
            activity.SetTag(GenAiAttributes.ToolCallId, toolCallId);
        }

        return activity;
    }

    /// <summary>
    ///     Records tool call arguments on an activity.
    /// </summary>
    public static void RecordToolCallArguments(Activity? activity, string arguments)
    {
        activity?.SetTag(GenAiAttributes.ToolCallArguments, arguments);
    }

    /// <summary>
    ///     Records tool call arguments on an activity (serializes object to JSON).
    /// </summary>
    public static void RecordToolCallArguments(Activity? activity, object arguments)
    {
        if (activity == null)
        {
            return;
        }

        var json = JsonSerializer.Serialize(arguments, JsonOptions);
        activity.SetTag(GenAiAttributes.ToolCallArguments, json);
    }

    /// <summary>
    ///     Records tool call result on an activity.
    /// </summary>
    public static void RecordToolCallResult(Activity? activity, string result)
    {
        activity?.SetTag(GenAiAttributes.ToolCallResult, result);
    }

    /// <summary>
    ///     Records tool call result on an activity (serializes object to JSON).
    /// </summary>
    public static void RecordToolCallResult(Activity? activity, object result)
    {
        if (activity == null)
        {
            return;
        }

        var json = JsonSerializer.Serialize(result, JsonOptions);
        activity.SetTag(GenAiAttributes.ToolCallResult, json);
    }

    /// <summary>
    ///     Creates and configures an activity for creating a Gen AI agent (<c>create_agent</c>).
    /// </summary>
    public static Activity? CreateAgentActivity(
        ActivitySource activitySource,
        string operationName,
        GenAiAgentConfig config)
    {
        var activity = activitySource.StartActivity(operationName, ActivityKind.Client);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeAgent);

        activity.SetTag(GenAiAttributes.OperationName, GenAiOperationNames.CreateAgent);
        activity.SetTag(GenAiAttributes.AgentId, config.Id);
        activity.SetTag(GenAiAttributes.AgentName, config.Name);

        if (!string.IsNullOrEmpty(config.Description))
        {
            activity.SetTag(GenAiAttributes.AgentDescription, config.Description);
        }

        return activity;
    }

    /// <summary>
    ///     Creates and configures an activity for invoking a Gen AI agent.
    /// </summary>
    public static Activity? CreateInvokeAgentActivity(
        ActivitySource activitySource,
        string operationName,
        string agentId,
        string? agentName = null)
    {
        var activity = activitySource.StartActivity(operationName, ActivityKind.Client);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeAgent);

        activity.SetTag(GenAiAttributes.OperationName, GenAiOperationNames.InvokeAgent);
        activity.SetTag(GenAiAttributes.AgentId, agentId);

        if (!string.IsNullOrEmpty(agentName))
        {
            activity.SetTag(GenAiAttributes.AgentName, agentName);
        }

        return activity;
    }

    /// <summary>
    ///     Creates and configures an activity for a retrieval operation (RAG, vector search).
    ///     Langfuse shows it as a retriever observation.
    /// </summary>
    public static Activity? CreateRetrievalActivity(
        ActivitySource activitySource,
        string operationName,
        string? queryText = null,
        string? dataSourceId = null)
    {
        var activity = activitySource.StartActivity(operationName);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeRetriever);
        activity.SetTag(GenAiAttributes.OperationName, GenAiOperationNames.Retrieval);

        if (!string.IsNullOrEmpty(queryText))
        {
            activity.SetTag(GenAiAttributes.RetrievalQueryText, queryText);
        }

        if (!string.IsNullOrEmpty(dataSourceId))
        {
            activity.SetTag(GenAiAttributes.DataSourceId, dataSourceId);
        }

        return activity;
    }

    /// <summary>
    ///     Creates and configures an activity for a memory operation.
    ///     Langfuse shows <c>search_memory</c> as a retriever observation and other operations as spans.
    /// </summary>
    /// <param name="activitySource">The activity source.</param>
    /// <param name="operationName">The span name.</param>
    /// <param name="memoryOperation">A memory operation from <see cref="GenAiOperationNames" /> (e.g., "search_memory").</param>
    /// <param name="memoryStoreId">Optional memory store identifier.</param>
    public static Activity? CreateMemoryActivity(
        ActivitySource activitySource,
        string operationName,
        string memoryOperation,
        string? memoryStoreId = null)
    {
        var activity = activitySource.StartActivity(operationName, ActivityKind.Client);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType,
            memoryOperation == GenAiOperationNames.SearchMemory
                ? LangfuseAttributes.ObservationTypeRetriever
                : LangfuseAttributes.ObservationTypeSpan);
        activity.SetTag(GenAiAttributes.OperationName, memoryOperation);

        if (!string.IsNullOrEmpty(memoryStoreId))
        {
            activity.SetTag(GenAiAttributes.MemoryStoreId, memoryStoreId);
        }

        return activity;
    }

    /// <summary>
    ///     Creates an activity with the given Langfuse observation type
    ///     (e.g., <see cref="LangfuseAttributes.ObservationTypeChain" />).
    /// </summary>
    public static Activity? CreateObservationActivity(
        ActivitySource activitySource,
        string operationName,
        string observationType)
    {
        var activity = activitySource.StartActivity(operationName);
        activity?.SetTag(LangfuseAttributes.ObservationType, observationType);
        return activity;
    }

    /// <summary>
    ///     Sets the data source ID on an activity (for RAG/knowledge base operations).
    /// </summary>
    public static void SetDataSource(Activity? activity, string dataSourceId)
    {
        activity?.SetTag(GenAiAttributes.DataSourceId, dataSourceId);
    }

    /// <summary>
    ///     Records an evaluation/score on a Gen AI activity.
    /// </summary>
    public static void RecordEvaluation(Activity? activity, GenAiEvaluation evaluation)
    {
        if (activity == null)
        {
            return;
        }

        activity.SetTag(GenAiAttributes.EvaluationName, evaluation.Name);

        if (evaluation.ScoreValue.HasValue)
        {
            activity.SetTag(GenAiAttributes.EvaluationScoreValue, evaluation.ScoreValue.Value);
        }

        if (!string.IsNullOrEmpty(evaluation.ScoreLabel))
        {
            activity.SetTag(GenAiAttributes.EvaluationScoreLabel, evaluation.ScoreLabel);
        }

        if (!string.IsNullOrEmpty(evaluation.Explanation))
        {
            activity.SetTag(GenAiAttributes.EvaluationExplanation, evaluation.Explanation);
        }
    }

    /// <summary>
    ///     Records an evaluation/score on a Gen AI activity (convenience overload).
    /// </summary>
    public static void RecordEvaluation(
        Activity? activity,
        string name,
        double score,
        string? label = null,
        string? explanation = null)
    {
        RecordEvaluation(activity, new GenAiEvaluation
        {
            Name = name,
            ScoreValue = score,
            ScoreLabel = label,
            Explanation = explanation
        });
    }

    /// <summary>
    ///     Sets observation-level input on an activity (Langfuse).
    /// </summary>
    public static void SetObservationInput(Activity? activity, object input)
    {
        if (activity == null)
        {
            return;
        }

        var json = input is string ? input : JsonSerializer.Serialize(input, JsonOptions);
        activity.SetTag(LangfuseAttributes.ObservationInput, json);
    }

    /// <summary>
    ///     Sets observation-level output on an activity (Langfuse).
    /// </summary>
    public static void SetObservationOutput(Activity? activity, object output)
    {
        if (activity == null)
        {
            return;
        }

        var json = output is string ? output : JsonSerializer.Serialize(output, JsonOptions);
        activity.SetTag(LangfuseAttributes.ObservationOutput, json);
    }

    /// <summary>
    ///     Sets the observation level/severity on an activity (Langfuse).
    /// </summary>
    public static void SetObservationLevel(Activity? activity, LangfuseObservationLevel level)
    {
        activity?.SetTag(LangfuseAttributes.ObservationLevel, level.ToString().ToUpperInvariant());
    }

    /// <summary>
    ///     Sets observation metadata on an activity (Langfuse).
    /// </summary>
    public static void SetObservationMetadata(Activity? activity, string key, object value)
    {
        activity?.SetTag($"{LangfuseAttributes.ObservationMetadataPrefix}{key}", value);
    }

    /// <summary>
    ///     Sets a prompt reference on an activity (Langfuse).
    /// </summary>
    public static void SetPromptReference(Activity? activity, string promptName, int? version = null)
    {
        if (activity == null)
        {
            return;
        }

        activity.SetTag(LangfuseAttributes.ObservationPromptName, promptName);
        activity.SetTag(GenAiAttributes.PromptName, promptName);

        if (version.HasValue)
        {
            activity.SetTag(LangfuseAttributes.ObservationPromptVersion, version.Value);
            // The OTel spec types the version as a string; Langfuse links prompts by the integer above.
            activity.SetTag(GenAiAttributes.PromptVersion, version.Value.ToString(CultureInfo.InvariantCulture));
        }
    }

    /// <summary>
    ///     Sets prompt template variables on an activity as a JSON object in <c>gen_ai.prompt.variables</c>.
    /// </summary>
    public static void SetPromptVariables(Activity? activity, IEnumerable<KeyValuePair<string, string>> variables)
    {
        if (activity == null)
        {
            return;
        }

        var map = new Dictionary<string, string>();
        foreach (KeyValuePair<string, string> kvp in variables)
        {
            map[kvp.Key] = kvp.Value;
        }

        if (map.Count > 0)
        {
            activity.SetTag(GenAiAttributes.PromptVariables, JsonSerializer.Serialize(map, JsonOptions));
        }
    }

    /// <summary>
    ///     Sets the top-level (main) agent of the process on an activity.
    /// </summary>
    public static void SetMainAgent(Activity? activity, string? id = null, string? name = null,
        string? description = null)
    {
        if (activity == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(id))
        {
            activity.SetTag(GenAiAttributes.MainAgentId, id);
        }

        if (!string.IsNullOrEmpty(name))
        {
            activity.SetTag(GenAiAttributes.MainAgentName, name);
        }

        if (!string.IsNullOrEmpty(description))
        {
            activity.SetTag(GenAiAttributes.MainAgentDescription, description);
        }
    }

    /// <summary>
    ///     Records the completion start time (Time to First Token) on an activity.
    /// </summary>
    public static void RecordCompletionStartTime(Activity? activity, DateTimeOffset? startTime = null)
    {
        if (activity == null)
        {
            return;
        }

        var time = startTime ?? DateTimeOffset.UtcNow;
        activity.SetTag(LangfuseAttributes.ObservationCompletionStartTime, time.ToString("O"));
    }

    /// <summary>
    ///     Sets trace-level input on an activity (Langfuse).
    ///     Also sets observation-level input so the root span has the data.
    /// </summary>
    public static void SetTraceInput(Activity? activity, object input)
    {
        if (activity == null)
        {
            return;
        }

        var json = input is string s ? s : JsonSerializer.Serialize(input, JsonOptions);
        activity.SetTag(LangfuseAttributes.TraceInput, json);
        activity.SetTag(LangfuseAttributes.ObservationInput, json);
    }

    /// <summary>
    ///     Sets trace-level output on an activity (Langfuse).
    ///     Also sets observation-level output so the root span has the data.
    /// </summary>
    public static void SetTraceOutput(Activity? activity, object output)
    {
        if (activity == null)
        {
            return;
        }

        var json = output is string s ? s : JsonSerializer.Serialize(output, JsonOptions);
        activity.SetTag(LangfuseAttributes.TraceOutput, json);
        activity.SetTag(LangfuseAttributes.ObservationOutput, json);
    }

    /// <summary>
    ///     Sets trace tags on an activity (Langfuse).
    /// </summary>
    public static void SetTraceTags(Activity? activity, IEnumerable<string> tags)
    {
        if (activity == null)
        {
            return;
        }

        List<string> tagList = tags.ToList();
        if (tagList.Count > 0)
        {
            activity.SetTag(LangfuseAttributes.TraceTags, JsonSerializer.Serialize(tagList, JsonOptions));
        }
    }

    /// <summary>
    ///     Records response information on an existing Gen AI activity.
    /// </summary>
    public static void RecordResponse(
        Activity? activity,
        GenAiResponse response)
    {
        if (activity == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(response.ResponseId))
        {
            activity.SetTag(GenAiAttributes.ResponseId, response.ResponseId);
        }

        if (!string.IsNullOrEmpty(response.Model))
        {
            activity.SetTag(GenAiAttributes.ResponseModel, response.Model);
        }

        if (response.FinishReasons != null && response.FinishReasons.Length > 0)
        {
            activity.SetTag(GenAiAttributes.ResponseFinishReasons, response.FinishReasons);
        }

        SetTagIfValue(activity, GenAiAttributes.UsageInputTokens, response.InputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageOutputTokens, response.OutputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageCacheReadInputTokens, response.CacheReadInputTokens);

        if (response.InputTokens.HasValue || response.OutputTokens.HasValue)
        {
            // Without an explicit total Langfuse sums every gen_ai.usage.* key and double-counts the modality breakdown.
            activity.SetTag(GenAiAttributes.UsageTotalTokens,
                (response.InputTokens ?? 0) + (response.OutputTokens ?? 0));
        }

        SetTagIfValue(activity, GenAiAttributes.UsageCacheWriteInputTokens, response.CacheWriteInputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageReasoningOutputTokens, response.ReasoningOutputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageTextInputTokens, response.TextInputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageTextOutputTokens, response.TextOutputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageTextCacheReadInputTokens, response.TextCacheReadInputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageAudioInputTokens, response.AudioInputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageAudioOutputTokens, response.AudioOutputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageAudioCacheReadInputTokens, response.AudioCacheReadInputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageImageInputTokens, response.ImageInputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageImageOutputTokens, response.ImageOutputTokens);
        SetTagIfValue(activity, GenAiAttributes.UsageImageCacheReadInputTokens, response.ImageCacheReadInputTokens);

        if (!string.IsNullOrEmpty(response.Status))
        {
            activity.SetTag(GenAiAttributes.ResponseStatus, response.Status);
        }

        if (!string.IsNullOrEmpty(response.ServiceTier))
        {
            activity.SetTag(GenAiAttributes.ResponseServiceTier, response.ServiceTier);
        }

        if (response.TimeToFirstChunk.HasValue)
        {
            activity.SetTag(GenAiAttributes.ResponseTimeToFirstChunk, response.TimeToFirstChunk.Value.TotalSeconds);
        }

        if (response.UsageDetails != null && response.UsageDetails.Count > 0)
        {
            activity.SetTag(LangfuseAttributes.ObservationUsageDetails,
                JsonSerializer.Serialize(response.UsageDetails, JsonOptions));
        }

        if (response.TotalCost.HasValue || response.InputCost.HasValue || response.OutputCost.HasValue ||
            (response.CostDetails != null && response.CostDetails.Count > 0))
        {
            Dictionary<string, decimal> costDetails = response.CostDetails ?? new Dictionary<string, decimal>();
            if (response.InputCost.HasValue && !costDetails.ContainsKey("input"))
            {
                costDetails["input"] = response.InputCost.Value;
            }

            if (response.OutputCost.HasValue && !costDetails.ContainsKey("output"))
            {
                costDetails["output"] = response.OutputCost.Value;
            }

            if (response.TotalCost.HasValue && !costDetails.ContainsKey("total"))
            {
                costDetails["total"] = response.TotalCost.Value;
            }

            activity.SetTag(LangfuseAttributes.ObservationCostDetails,
                JsonSerializer.Serialize(costDetails, JsonOptions));
        }

        if (response.TotalCost.HasValue)
        {
            activity.SetTag(GenAiAttributes.UsageCost, (double)response.TotalCost.Value);
        }

        if (response.CompletionStartTime.HasValue)
        {
            activity.SetTag(LangfuseAttributes.ObservationCompletionStartTime,
                response.CompletionStartTime.Value.ToString("O"));
        }

        if (response.OutputMessages != null && response.OutputMessages.Count > 0)
        {
            RecordOutputMessages(activity, response.OutputMessages);
        }
        else if (!string.IsNullOrEmpty(response.Completion))
        {
            RecordCompletion(activity, response.Completion);
        }
    }

    /// <summary>
    ///     Records an error on a Gen AI activity with proper status and error details.
    /// </summary>
    public static void RecordError(Activity activity, Exception exception)
    {
        activity.SetStatus(ActivityStatusCode.Error, exception.Message);
        activity.SetTag(GenAiAttributes.ErrorType, exception.GetType().FullName);
        activity.SetTag(GenAiAttributes.ErrorMessage, exception.Message);

        if (!string.IsNullOrEmpty(exception.StackTrace))
        {
            activity.SetTag(GenAiAttributes.ErrorStack, exception.StackTrace);
        }

        activity.AddEvent(new ActivityEvent("exception",
            tags: new ActivityTagsCollection
            {
                { "exception.type", exception.GetType().FullName },
                { "exception.message", exception.Message }
            }));
    }

    /// <summary>
    ///     Records input messages (prompt/chat history) on a Gen AI activity.
    ///     Messages are serialized to JSON following OpenTelemetry semantic conventions.
    ///     Also sets Langfuse-specific input attribute for dashboard visibility.
    /// </summary>
    /// <param name="activity">The activity to record messages on.</param>
    /// <param name="messages">The input messages to record.</param>
    public static void RecordInputMessages(Activity? activity, IEnumerable<GenAiMessage> messages)
    {
        if (activity == null)
        {
            return;
        }

        List<GenAiMessage> messageList = messages.ToList();
        if (messageList.Count == 0)
        {
            return;
        }

        var json = JsonSerializer.Serialize(messageList, JsonOptions);
        activity.SetTag(GenAiAttributes.Prompt, json);
    }

    /// <summary>
    ///     Records a single input message (prompt) on a Gen AI activity.
    /// </summary>
    /// <param name="activity">The activity to record the message on.</param>
    /// <param name="message">The input message to record.</param>
    public static void RecordInputMessage(Activity? activity, GenAiMessage message)
    {
        RecordInputMessages(activity, [message]);
    }

    /// <summary>
    ///     Records a simple user prompt as an input message on a Gen AI activity.
    /// </summary>
    /// <param name="activity">The activity to record the prompt on.</param>
    /// <param name="prompt">The user prompt text.</param>
    public static void RecordPrompt(Activity? activity, string prompt)
    {
        if (activity == null || string.IsNullOrEmpty(prompt))
        {
            return;
        }

        RecordInputMessage(activity, new GenAiMessage { Role = "user", Content = prompt });
    }

    /// <summary>
    ///     Records output messages (completions) on a Gen AI activity.
    ///     Messages are serialized to JSON following OpenTelemetry semantic conventions.
    ///     Also sets Langfuse-specific output attribute for dashboard visibility.
    /// </summary>
    /// <param name="activity">The activity to record messages on.</param>
    /// <param name="messages">The output messages to record.</param>
    public static void RecordOutputMessages(Activity? activity, IEnumerable<GenAiMessage> messages)
    {
        if (activity == null)
        {
            return;
        }

        List<GenAiMessage> messageList = messages.ToList();
        if (messageList.Count == 0)
        {
            return;
        }

        var json = JsonSerializer.Serialize(messageList, JsonOptions);
        activity.SetTag(GenAiAttributes.Completion, json);
    }

    /// <summary>
    ///     Records a single output message (completion) on a Gen AI activity.
    /// </summary>
    /// <param name="activity">The activity to record the message on.</param>
    /// <param name="message">The output message to record.</param>
    public static void RecordOutputMessage(Activity? activity, GenAiMessage message)
    {
        RecordOutputMessages(activity, [message]);
    }

    /// <summary>
    ///     Records a simple assistant completion as an output message on a Gen AI activity.
    /// </summary>
    /// <param name="activity">The activity to record the completion on.</param>
    /// <param name="completion">The assistant completion text.</param>
    public static void RecordCompletion(Activity? activity, string completion)
    {
        if (activity == null || string.IsNullOrEmpty(completion))
        {
            return;
        }

        RecordOutputMessage(activity, new GenAiMessage { Role = "assistant", Content = completion });
    }

    /// <summary>
    ///     Records both input and output messages on a Gen AI activity in a single call.
    /// </summary>
    /// <param name="activity">The activity to record messages on.</param>
    /// <param name="inputMessages">The input messages (prompt/chat history).</param>
    /// <param name="outputMessages">The output messages (completions).</param>
    public static void RecordMessages(
        Activity? activity,
        IEnumerable<GenAiMessage> inputMessages,
        IEnumerable<GenAiMessage> outputMessages)
    {
        RecordInputMessages(activity, inputMessages);
        RecordOutputMessages(activity, outputMessages);
    }

    /// <summary>
    ///     Creates and configures a root trace activity for distributed tracing.
    /// </summary>
    public static Activity? CreateTraceActivity(
        ActivitySource activitySource,
        string traceName,
        TraceConfig config,
        bool isRoot = false)
    {
        Activity? activity;
        if (isRoot)
        {
            var newContext = new ActivityContext(
                ActivityTraceId.CreateRandom(),
                default,
                ActivityTraceFlags.Recorded);
            activity = activitySource.StartActivity(traceName, ActivityKind.Internal, newContext);
        }
        else
        {
            activity = activitySource.StartActivity(traceName);
        }

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.TraceName, config.Name ?? traceName);

        if (!string.IsNullOrEmpty(config.TraceId))
        {
            activity.SetTag(LangfuseAttributes.TraceId, config.TraceId);
        }

        if (!string.IsNullOrEmpty(config.UserId))
        {
            activity.SetTag(LangfuseAttributes.UserId, config.UserId);
        }

        if (!string.IsNullOrEmpty(config.SessionId))
        {
            activity.SetTag(LangfuseAttributes.SessionId, config.SessionId);
        }

        if (!string.IsNullOrEmpty(config.Environment))
        {
            activity.SetTag(LangfuseAttributes.Environment, config.Environment);
        }

        if (!string.IsNullOrEmpty(config.Release))
        {
            activity.SetTag(LangfuseAttributes.Release, config.Release);
        }

        if (!string.IsNullOrEmpty(config.Version))
        {
            activity.SetTag(LangfuseAttributes.Version, config.Version);
        }

        if (!string.IsNullOrEmpty(config.ServiceName))
        {
            activity.SetTag(GenAiAttributes.ServiceName, config.ServiceName);
        }

        if (!string.IsNullOrEmpty(config.ServiceVersion))
        {
            activity.SetTag(GenAiAttributes.ServiceVersion, config.ServiceVersion);
        }

        if (config.Public.HasValue)
        {
            activity.SetTag(LangfuseAttributes.TracePublic, config.Public.Value);
        }

        if (config.Tags != null && config.Tags.Count > 0)
        {
            activity.SetTag(LangfuseAttributes.TraceTags, JsonSerializer.Serialize(config.Tags, JsonOptions));
        }

        if (config.Input != null)
        {
            var inputJson = config.Input is string s ? s : JsonSerializer.Serialize(config.Input, JsonOptions);
            activity.SetTag(LangfuseAttributes.TraceInput, inputJson);
        }

        if (config.Output != null)
        {
            var outputJson = config.Output is string s ? s : JsonSerializer.Serialize(config.Output, JsonOptions);
            activity.SetTag(LangfuseAttributes.TraceOutput, outputJson);
        }

        if (config.Metadata != null && config.Metadata.Count > 0)
        {
            foreach (KeyValuePair<string, object> kvp in config.Metadata)
            {
                activity.SetTag($"{LangfuseAttributes.TraceMetadataPrefix}{kvp.Key}", kvp.Value);
            }
        }

        return activity;
    }

    /// <summary>
    ///     Creates and configures a general span activity within a trace for tracking operations.
    ///     Parent is determined automatically via Activity.Current.
    /// </summary>
    public static Activity? CreateSpanActivity(
        ActivitySource activitySource,
        string spanName,
        SpanConfig config)
    {
        var activity = activitySource.StartActivity(spanName);

        if (activity == null)
        {
            return null;
        }

        activity.SetTag(LangfuseAttributes.ObservationType, LangfuseAttributes.ObservationTypeSpan);

        if (!string.IsNullOrEmpty(config.SpanType))
        {
            activity.SetTag("span.type", config.SpanType);
        }

        if (!string.IsNullOrEmpty(config.Description))
        {
            activity.SetTag("span.description", config.Description);
        }

        if (config.Attributes != null && config.Attributes.Count > 0)
        {
            foreach (KeyValuePair<string, object> kvp in config.Attributes)
            {
                activity.SetTag(kvp.Key, kvp.Value);
            }
        }

        return activity;
    }

    /// <summary>
    ///     Sets the request model on an activity.
    /// </summary>
    public static void SetRequestModel(Activity? activity, string model)
    {
        activity?.SetTag(GenAiAttributes.RequestModel, model);
    }

    /// <summary>
    ///     Sets the provider name on an activity.
    /// </summary>
    public static void SetProvider(Activity? activity, string provider)
    {
        activity?.SetTag(GenAiAttributes.ProviderName, provider);
    }

    /// <summary>
    ///     Sets the temperature parameter on an activity.
    /// </summary>
    public static void SetTemperature(Activity? activity, double temperature)
    {
        activity?.SetTag(GenAiAttributes.RequestTemperature, temperature);
    }

    /// <summary>
    ///     Sets the top_p parameter on an activity.
    /// </summary>
    public static void SetTopP(Activity? activity, double topP)
    {
        activity?.SetTag(GenAiAttributes.RequestTopP, topP);
    }

    /// <summary>
    ///     Sets the top_k parameter on an activity.
    /// </summary>
    public static void SetTopK(Activity? activity, int topK)
    {
        activity?.SetTag(GenAiAttributes.RequestTopK, topK);
    }

    /// <summary>
    ///     Sets the top_k parameter on an activity.
    /// </summary>
    [Obsolete("gen_ai.request.top_k is an int in the GenAI semantic conventions. Use the int overload.")]
    public static void SetTopK(Activity? activity, double topK)
    {
        SetTopK(activity, (int)topK);
    }

    /// <summary>
    ///     Sets the max tokens parameter on an activity.
    /// </summary>
    public static void SetMaxTokens(Activity? activity, int maxTokens)
    {
        activity?.SetTag(GenAiAttributes.RequestMaxTokens, maxTokens);
    }

    /// <summary>
    ///     Sets the frequency penalty parameter on an activity.
    /// </summary>
    public static void SetFrequencyPenalty(Activity? activity, double frequencyPenalty)
    {
        activity?.SetTag(GenAiAttributes.RequestFrequencyPenalty, frequencyPenalty);
    }

    /// <summary>
    ///     Sets the presence penalty parameter on an activity.
    /// </summary>
    public static void SetPresencePenalty(Activity? activity, double presencePenalty)
    {
        activity?.SetTag(GenAiAttributes.RequestPresencePenalty, presencePenalty);
    }

    /// <summary>
    ///     Sets the choice count (n) parameter on an activity.
    /// </summary>
    public static void SetChoiceCount(Activity? activity, int choiceCount)
    {
        activity?.SetTag(GenAiAttributes.RequestChoiceCount, choiceCount);
    }

    /// <summary>
    ///     Sets the seed parameter on an activity.
    /// </summary>
    public static void SetSeed(Activity? activity, int seed)
    {
        activity?.SetTag(GenAiAttributes.RequestSeed, seed);
    }

    /// <summary>
    ///     Sets the stop sequences on an activity.
    /// </summary>
    public static void SetStopSequences(Activity? activity, string[] stopSequences)
    {
        if (activity == null || stopSequences.Length == 0)
        {
            return;
        }

        activity.SetTag(GenAiAttributes.RequestStopSequences, stopSequences);
    }

    /// <summary>
    ///     Sets the output type on an activity.
    /// </summary>
    public static void SetOutputType(Activity? activity, string outputType)
    {
        activity?.SetTag(GenAiAttributes.OutputType, outputType);
    }

    /// <summary>
    ///     Sets the conversation ID on an activity.
    /// </summary>
    public static void SetConversationId(Activity? activity, string conversationId)
    {
        activity?.SetTag(GenAiAttributes.ConversationId, conversationId);
    }

    /// <summary>
    ///     Sets the system instructions on an activity.
    /// </summary>
    public static void SetSystemInstructions(Activity? activity, string systemInstructions)
    {
        activity?.SetTag(GenAiAttributes.SystemInstructions, systemInstructions);
    }

    /// <summary>
    ///     Sets the tool definitions on an activity.
    /// </summary>
    public static void SetToolDefinitions(Activity? activity, List<GenAiToolDefinition> tools)
    {
        if (activity == null || tools.Count == 0)
        {
            return;
        }

        activity.SetTag(GenAiAttributes.ToolDefinitions,
            JsonSerializer.Serialize(tools, JsonOptions));
    }

    /// <summary>
    ///     Sets the tool definitions on an activity from a raw JSON string.
    /// </summary>
    public static void SetToolDefinitions(Activity? activity, string toolDefinitionsJson)
    {
        if (activity == null || string.IsNullOrEmpty(toolDefinitionsJson))
        {
            return;
        }

        activity.SetTag(GenAiAttributes.ToolDefinitions, toolDefinitionsJson);
    }

    /// <summary>
    ///     Sets the server address on an activity.
    /// </summary>
    public static void SetServerAddress(Activity? activity, string serverAddress)
    {
        activity?.SetTag(GenAiAttributes.ServerAddress, serverAddress);
    }

    /// <summary>
    ///     Sets the server port on an activity.
    /// </summary>
    public static void SetServerPort(Activity? activity, int serverPort)
    {
        activity?.SetTag(GenAiAttributes.ServerPort, serverPort);
    }

    /// <summary>
    ///     Sets the trace name on an activity.
    /// </summary>
    public static void SetTraceName(Activity? activity, string name)
    {
        activity?.SetTag(LangfuseAttributes.TraceName, name);
    }

    /// <summary>
    ///     Sets the trace ID on an activity.
    /// </summary>
    public static void SetTraceId(Activity? activity, string traceId)
    {
        activity?.SetTag(LangfuseAttributes.TraceId, traceId);
    }

    /// <summary>
    ///     Sets the user ID on an activity.
    /// </summary>
    public static void SetUserId(Activity? activity, string userId)
    {
        activity?.SetTag(LangfuseAttributes.UserId, userId);
    }

    /// <summary>
    ///     Sets the session ID on an activity.
    /// </summary>
    public static void SetSessionId(Activity? activity, string sessionId)
    {
        activity?.SetTag(LangfuseAttributes.SessionId, sessionId);
    }

    /// <summary>
    ///     Sets the environment on an activity.
    /// </summary>
    public static void SetEnvironment(Activity? activity, string environment)
    {
        activity?.SetTag(LangfuseAttributes.Environment, environment);
    }

    /// <summary>
    ///     Sets the release on an activity.
    /// </summary>
    public static void SetRelease(Activity? activity, string release)
    {
        activity?.SetTag(LangfuseAttributes.Release, release);
    }

    /// <summary>
    ///     Sets the version on an activity.
    /// </summary>
    public static void SetVersion(Activity? activity, string version)
    {
        activity?.SetTag(LangfuseAttributes.Version, version);
    }

    /// <summary>
    ///     Sets whether the trace is public.
    /// </summary>
    public static void SetTracePublic(Activity? activity, bool isPublic)
    {
        activity?.SetTag(LangfuseAttributes.TracePublic, isPublic);
    }

    /// <summary>
    ///     Sets trace metadata on an activity.
    /// </summary>
    public static void SetTraceMetadata(Activity? activity, string key, object value)
    {
        activity?.SetTag($"{LangfuseAttributes.TraceMetadataPrefix}{key}", value);
    }

    // ── Observation-level setters ──────────────────────────────────────

    /// <summary>
    ///     Sets the observation status message on an activity.
    /// </summary>
    public static void SetObservationStatusMessage(Activity? activity, string statusMessage)
    {
        activity?.SetTag(LangfuseAttributes.ObservationStatusMessage, statusMessage);
    }

    /// <summary>
    ///     Sets the usage details on an activity.
    /// </summary>
    public static void SetUsageDetails(Activity? activity, Dictionary<string, long> usageDetails)
    {
        if (activity == null || usageDetails.Count == 0)
        {
            return;
        }

        activity.SetTag(LangfuseAttributes.ObservationUsageDetails,
            JsonSerializer.Serialize(usageDetails, JsonOptions));
    }

    /// <summary>
    ///     Sets the number of cached input tokens read from a provider-managed cache.
    /// </summary>
    public static void SetCacheReadInputTokens(Activity? activity, int cacheReadInputTokens)
    {
        activity?.SetTag(GenAiAttributes.UsageCacheReadInputTokens, cacheReadInputTokens);
    }

    /// <summary>
    ///     Sets the number of input tokens written to a provider-managed cache.
    /// </summary>
    public static void SetCacheWriteInputTokens(Activity? activity, int cacheWriteInputTokens)
    {
        activity?.SetTag(GenAiAttributes.UsageCacheWriteInputTokens, cacheWriteInputTokens);
    }

    /// <summary>
    ///     Sets the number of input tokens written to a provider-managed cache.
    /// </summary>
    [Obsolete("Renamed in the GenAI semantic conventions. Use SetCacheWriteInputTokens.")]
    public static void SetCacheCreationInputTokens(Activity? activity, int cacheCreationInputTokens)
    {
        SetCacheWriteInputTokens(activity, cacheCreationInputTokens);
    }

    /// <summary>
    ///     Sets the number of output tokens used for reasoning.
    /// </summary>
    public static void SetReasoningOutputTokens(Activity? activity, int reasoningOutputTokens)
    {
        activity?.SetTag(GenAiAttributes.UsageReasoningOutputTokens, reasoningOutputTokens);
    }

    /// <summary>
    ///     Sets the total cost as <c>gen_ai.usage.cost</c>. Langfuse stores it as the "total" cost.
    /// </summary>
    public static void SetTotalCost(Activity? activity, decimal totalCost)
    {
        // OTLP has no decimal type; an unsupported type would be exported as a string.
        activity?.SetTag(GenAiAttributes.UsageCost, (double)totalCost);
    }

    /// <summary>
    ///     Sets the cost details on an activity.
    /// </summary>
    public static void SetCostDetails(Activity? activity, Dictionary<string, decimal> costDetails)
    {
        if (activity == null || costDetails.Count == 0)
        {
            return;
        }

        activity.SetTag(LangfuseAttributes.ObservationCostDetails,
            JsonSerializer.Serialize(costDetails, JsonOptions));
    }

    internal static string Serialize(object value)
    {
        return value as string ?? JsonSerializer.Serialize(value, JsonOptions);
    }

    private static void SetTagIfValue(Activity activity, string key, int? value)
    {
        if (value.HasValue)
        {
            activity.SetTag(key, value.Value);
        }
    }
}

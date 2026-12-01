using Langfuse.Tests.Integration.Fixtures;
using Langfuse.Tests.Integration.Helpers;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using zborek.Langfuse;
using zborek.Langfuse.Client;
using zborek.Langfuse.OpenTelemetry.Models;
using zborek.Langfuse.OpenTelemetry.Trace;

namespace Langfuse.Tests.Integration;

[Collection(LangfuseTestCollection.Name)]
public class ModalityUsageTotalTests
{
    private readonly LangfuseTestFixture _fixture;

    public ModalityUsageTotalTests(LangfuseTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Total_WithoutModalityTokens_EqualsInputPlusOutput()
    {
        var usage = await SendAndReadUsage(new GenAiResponse
        {
            Model = "gpt-4",
            InputTokens = 50,
            OutputTokens = 100,
            CacheReadInputTokens = 20,
            CacheWriteInputTokens = 10,
            ReasoningOutputTokens = 40
        });

        usage.GetProperty("total").GetInt64().ShouldBe(150);
    }

    [Fact]
    public async Task Total_WithModalityTokens_EqualsInputPlusOutput()
    {
        // Same values as the GenAiResponse example in docs/tracing.md
        var usage = await SendAndReadUsage(new GenAiResponse
        {
            Model = "gpt-4",
            InputTokens = 50,
            OutputTokens = 100,
            CacheReadInputTokens = 20,
            CacheWriteInputTokens = 10,
            ReasoningOutputTokens = 40,
            TextInputTokens = 45,
            ImageInputTokens = 5
        });

        usage.GetProperty("total").GetInt64().ShouldBe(150);
    }

    private async Task<System.Text.Json.JsonElement> SendAndReadUsage(GenAiResponse response)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLangfuse(config =>
        {
            config.Url = _fixture.LangfuseBaseUrl;
            config.PublicKey = _fixture.PublicKey;
            config.SecretKey = _fixture.SecretKey;
        });
        var client = services.BuildServiceProvider().GetRequiredService<ILangfuseClient>();
        var helper = new TraceTestHelper(client, _fixture);

        string generationId;
        using (var trace = new OtelLangfuseTrace($"modality-{Guid.NewGuid():N}", input: "in", isRoot: true))
        {
            using var generation = trace.CreateGeneration("gen", "gpt-4", "openai", "prompt");
            generation.SetResponse(response);
            generationId = generation.Activity!.SpanId.ToHexString();
        }

        _fixture.FlushTraces();

        var observation = await helper.GetObservationV2Async(generationId, "core,basic,usage",
            cancellationToken: TestContext.Current.CancellationToken);
        var usage = TraceTestHelper.GetElement(observation, "usageDetails");
        usage.ShouldNotBeNull();
        TestContext.Current.TestOutputHelper?.WriteLine($"usageDetails: {usage.Value.GetRawText()}");
        return usage.Value;
    }
}

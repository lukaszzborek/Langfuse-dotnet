using System.Net;
using System.Text;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shouldly;
using zborek.Langfuse.Client;
using zborek.Langfuse.Models.Prompt;

namespace zborek.Langfuse.Tests.Client;

public class LangfuseClientPromptTests
{
    private readonly LangfuseClient _client;
    private readonly TestHttpMessageHandler _httpHandler;

    public LangfuseClientPromptTests()
    {
        _httpHandler = new TestHttpMessageHandler();
        var httpClient = new HttpClient(_httpHandler) { BaseAddress = new Uri("https://api.test.com/") };
        _client = new LangfuseClient(httpClient, Substitute.For<ILogger<LangfuseClient>>());
    }

    [Fact]
    public async Task GetPromptListV3Async_BuildsQuery_DeserializesPage()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{
            ""data"": [
                { ""name"": ""greeting"", ""type"": ""chat"", ""tags"": [""support""], ""latestVersion"": 3,
                  ""latestVersionCreatedAt"": ""2026-01-03T00:00:00Z"", ""productionVersion"": 2,
                  ""productionVersionCreatedAt"": ""2026-01-02T00:00:00Z"" },
                { ""name"": ""draft"", ""type"": ""text"", ""tags"": [], ""latestVersion"": 1,
                  ""latestVersionCreatedAt"": ""2026-01-01T00:00:00Z"", ""productionVersion"": null,
                  ""productionVersionCreatedAt"": null }
            ],
            ""meta"": { ""limit"": 2, ""cursor"": ""next"" }
        }");

        var result = await _client.GetPromptListV3Async(new PromptListV3Request
        {
            Name = "greeting",
            Label = "production",
            Tag = "support",
            Version = 2,
            Cursor = "abc",
            Limit = 2,
            Filter = "[]"
        }, TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe(
            "/api/public/v3/prompts?name=greeting&label=production&tag=support&version=2&cursor=abc&limit=2&filter=%5b%5d");
        result.Meta.Limit.ShouldBe(2);
        result.Meta.Cursor.ShouldBe("next");
        result.Data[0].Type.ShouldBe(PromptType.Chat);
        result.Data[0].ProductionVersion.ShouldBe(2);
        result.Data[1].ProductionVersion.ShouldBeNull();
        result.Data[1].ProductionVersionCreatedAt.ShouldBeNull();
    }

    [Fact]
    public async Task GetPromptAsync_WithResolveFalse_AddsResolveQuery()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK,
            @"{ ""type"": ""text"", ""name"": ""greeting"", ""version"": 1, ""prompt"": ""Hi"", ""labels"": [], ""tags"": [], ""config"": {} }");

        await _client.GetPromptAsync("greeting", label: "production", resolve: false,
            cancellationToken: TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe(
            "/api/public/v2/prompts/greeting?label=production&resolve=false");
    }

    [Fact]
    public async Task GetPromptListV3Async_NoRequest_HasNoQuery()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{ ""data"": [], ""meta"": { ""limit"": 10 } }");

        var result = await _client.GetPromptListV3Async(cancellationToken: TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe("/api/public/v3/prompts");
        result.Meta.Cursor.ShouldBeNull();
    }

    [Fact]
    public async Task UpdatePromptVersionAsync_OnlyRemoveLabels_OmitsNewLabels()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK,
            @"{ ""type"": ""text"", ""name"": ""p"", ""version"": 1, ""prompt"": ""x"", ""labels"": [], ""tags"": [], ""config"": {} }");

        await _client.UpdatePromptVersionAsync("p", 1, new UpdatePromptVersionRequest { RemoveLabels = ["staging"] },
            TestContext.Current.CancellationToken);

        var body = await _httpHandler.GetLastRequestBodyAsync();
        body.ShouldBe("{\"removeLabels\":[\"staging\"]}");
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Patch);
        _httpHandler.LastRequest?.RequestUri?.AbsolutePath.ShouldBe("/api/public/v2/prompts/p/versions/1");
    }

    private class TestHttpMessageHandler : HttpMessageHandler
    {
        private readonly List<HttpRequestMessage> _requests = new();
        private HttpResponseMessage? _response;

        public HttpRequestMessage? LastRequest => _requests.LastOrDefault();

        public void SetupJsonResponse(HttpStatusCode statusCode, string json)
        {
            _response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
        }

        public async Task<string?> GetLastRequestBodyAsync()
        {
            if (LastRequest?.Content == null)
            {
                return null;
            }

            return await LastRequest.Content.ReadAsStringAsync();
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            _requests.Add(request);
            _response ??= new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
            _response.RequestMessage = request;
            return Task.FromResult(_response);
        }
    }
}

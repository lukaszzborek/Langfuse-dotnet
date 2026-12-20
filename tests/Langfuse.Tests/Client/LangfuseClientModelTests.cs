using System.Net;
using System.Text;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shouldly;
using zborek.Langfuse.Client;
using zborek.Langfuse.Models.Model;

namespace zborek.Langfuse.Tests.Client;

public class LangfuseClientModelTests
{
    private readonly LangfuseClient _client;
    private readonly TestHttpMessageHandler _httpHandler;

    public LangfuseClientModelTests()
    {
        _httpHandler = new TestHttpMessageHandler();
        var httpClient = new HttpClient(_httpHandler) { BaseAddress = new Uri("https://api.test.com/") };
        _client = new LangfuseClient(httpClient, Substitute.For<ILogger<LangfuseClient>>());
    }

    [Fact]
    public async Task GetModelListAsync_WithScope_AddsUppercaseScopeQuery()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{ ""data"": [], ""meta"": {} }");

        await _client.GetModelListAsync(new ModelListRequest { Limit = 5, Scope = ModelScope.Langfuse },
            TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe("/api/public/models?limit=5&scope=LANGFUSE");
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

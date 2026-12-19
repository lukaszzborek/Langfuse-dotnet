using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shouldly;
using zborek.Langfuse.Client;
using zborek.Langfuse.Models.Model;

namespace zborek.Langfuse.Tests.Client;

public class LangfuseClientOrganizationModelsTests
{
    private const string OrganizationModelJson = @"{
        ""id"": ""om-1"",
        ""scope"": ""ORGANIZATION"",
        ""modelName"": ""gpt-4o"",
        ""matchPattern"": ""(?i)^gpt-4o$"",
        ""pricingTiers"": [{ ""id"": ""t1"", ""name"": ""Standard"", ""isDefault"": true, ""priority"": 0,
                            ""conditions"": [], ""prices"": { ""input"": 0.0000025 } }],
        ""createdAt"": ""2026-01-01T00:00:00Z"",
        ""updatedAt"": ""2026-01-02T00:00:00Z""
    }";

    private readonly LangfuseClient _client;
    private readonly TestHttpMessageHandler _httpHandler;

    public LangfuseClientOrganizationModelsTests()
    {
        _httpHandler = new TestHttpMessageHandler();
        var httpClient = new HttpClient(_httpHandler) { BaseAddress = new Uri("https://api.test.com/") };
        _client = new LangfuseClient(httpClient, Substitute.For<ILogger<LangfuseClient>>());
    }

    [Fact]
    public async Task GetOrganizationModelListAsync_BuildsQuery_DeserializesPage()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK,
            $@"{{ ""data"": [{OrganizationModelJson}], ""meta"": {{ ""page"": 1, ""limit"": 10, ""totalItems"": 1, ""totalPages"": 1 }} }}");

        var result = await _client.GetOrganizationModelListAsync(new OrganizationModelListRequest
        {
            Page = 1,
            Limit = 10,
            Scope = OrganizationModelScopeFilter.All,
            Search = "gpt"
        }, TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.RequestUri?.PathAndQuery
            .ShouldBe("/api/public/organizations/models?page=1&limit=10&scope=ALL&search=gpt");
        var model = result.Data.Single();
        model.Scope.ShouldBe(ModelScope.Organization);
        model.PricingTiers.Single().Prices["input"].ShouldBe(0.0000025);
        result.Meta.TotalItems.ShouldBe(1);
    }

    [Fact]
    public async Task GetModelListAsync_WithScope_AddsUppercaseScopeQuery()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{ ""data"": [], ""meta"": {} }");

        await _client.GetModelListAsync(new ModelListRequest { Limit = 5, Scope = ModelScope.Langfuse },
            TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe("/api/public/models?limit=5&scope=LANGFUSE");
    }

    [Fact]
    public async Task GetOrganizationModelListAsync_NoRequest_HasNoQuery()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{ ""data"": [], ""meta"": {} }");

        await _client.GetOrganizationModelListAsync(cancellationToken: TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe("/api/public/organizations/models");
    }

    [Fact]
    public async Task GetOrganizationModelAsync_GetsById()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, OrganizationModelJson);

        var result = await _client.GetOrganizationModelAsync("om/1", TestContext.Current.CancellationToken);

        result.Id.ShouldBe("om-1");
        result.UpdatedAt.ShouldBe(new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc));
        _httpHandler.LastRequest?.RequestUri?.AbsolutePath.ShouldBe("/api/public/organizations/models/om%2F1");
    }

    [Fact]
    public async Task UpsertOrganizationModelAsync_PutsDefinition()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.Created, OrganizationModelJson);

        var result = await _client.UpsertOrganizationModelAsync(new UpsertOrganizationModelRequest
        {
            ModelName = "gpt-4o",
            MatchPattern = "(?i)^gpt-4o$",
            PricingTiers =
            [
                new PricingTierInput
                {
                    Name = "Standard",
                    IsDefault = true,
                    Priority = 0,
                    Conditions = [],
                    Prices = new Dictionary<string, double> { ["input"] = 0.0000025 }
                }
            ]
        }, TestContext.Current.CancellationToken);

        result.ModelName.ShouldBe("gpt-4o");
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Put);
        _httpHandler.LastRequest?.RequestUri?.AbsolutePath.ShouldBe("/api/public/organizations/models");

        var body = await _httpHandler.GetLastRequestBodyAsync();
        using var json = JsonDocument.Parse(body!);
        json.RootElement.GetProperty("modelName").GetString().ShouldBe("gpt-4o");
        json.RootElement.GetProperty("pricingTiers")[0].GetProperty("prices").GetProperty("input").GetDouble()
            .ShouldBe(0.0000025);
    }

    [Fact]
    public async Task UpsertOrganizationModelAsync_NullRequest_ThrowsArgumentNullException()
    {
        await Should.ThrowAsync<ArgumentNullException>(async () =>
            await _client.UpsertOrganizationModelAsync(null!));
    }

    [Fact]
    public async Task DeleteOrganizationModelAsync_DeletesById()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{ ""message"": ""Model deleted"" }");

        var result = await _client.DeleteOrganizationModelAsync("om-1", TestContext.Current.CancellationToken);

        result.Message.ShouldBe("Model deleted");
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Delete);
        _httpHandler.LastRequest?.RequestUri?.AbsolutePath.ShouldBe("/api/public/organizations/models/om-1");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task GetAndDeleteOrganizationModelAsync_EmptyId_ThrowsArgumentException(string? modelId)
    {
        await Should.ThrowAsync<ArgumentException>(async () => await _client.GetOrganizationModelAsync(modelId!));
        await Should.ThrowAsync<ArgumentException>(async () => await _client.DeleteOrganizationModelAsync(modelId!));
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

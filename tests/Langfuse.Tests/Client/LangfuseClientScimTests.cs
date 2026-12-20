using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shouldly;
using zborek.Langfuse.Client;
using zborek.Langfuse.Models.Core;
using zborek.Langfuse.Models.Scim;

namespace zborek.Langfuse.Tests.Client;

public class LangfuseClientScimTests
{
    private const string GroupJson = @"{
        ""schemas"": [""urn:ietf:params:scim:schemas:core:2.0:Group""],
        ""id"": ""g-1"",
        ""displayName"": ""Engineering"",
        ""externalId"": ""ext-1"",
        ""members"": [{ ""value"": ""u-1"", ""display"": ""a@b.com"", ""$ref"": ""/Users/u-1"", ""type"": ""User"" }],
        ""meta"": { ""resourceType"": ""Group"", ""created"": ""2026-01-01T00:00:00Z"",
                    ""lastModified"": ""2026-01-02T00:00:00Z"", ""location"": ""/Groups/g-1"" }
    }";

    private readonly LangfuseClient _client;
    private readonly TestHttpMessageHandler _httpHandler;

    public LangfuseClientScimTests()
    {
        _httpHandler = new TestHttpMessageHandler();
        var httpClient = new HttpClient(_httpHandler) { BaseAddress = new Uri("https://api.test.com/") };
        _client = new LangfuseClient(httpClient, Substitute.For<ILogger<LangfuseClient>>());
    }

    [Fact]
    public async Task GetSchemasAsync_MapsResourceAttributes()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{
            ""schemas"": [""urn:ietf:params:scim:api:messages:2.0:ListResponse""], ""totalResults"": 1,
            ""Resources"": [{ ""id"": ""urn:user"", ""name"": ""User"", ""description"": ""User account"",
                ""attributes"": [{ ""name"": ""userName"", ""type"": ""string"", ""required"": true,
                    ""subAttributes"": [{ ""name"": ""sub"", ""type"": ""string"" }] }],
                ""meta"": { ""resourceType"": ""Schema"" } }] }");

        var result = await _client.GetSchemasAsync(TestContext.Current.CancellationToken);

        var attribute = result.Single().Attributes.ShouldHaveSingleItem();
        attribute.Name.ShouldBe("userName");
        attribute.Required.ShouldBeTrue();
        attribute.SubAttributes!.Single().Name.ShouldBe("sub");
    }

    [Fact]
    public async Task CreateUserAsync_PostsApplicationJson()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{ ""id"": ""u-1"", ""userName"": ""a@b.com"" }");

        var result = await _client.CreateUserAsync(
            new CreateScimUserRequest { UserName = "a@b.com", Name = new ScimUserName { Formatted = "Ada" } },
            TestContext.Current.CancellationToken);

        result.Id.ShouldBe("u-1");
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Post);
        _httpHandler.LastRequest?.Content?.Headers.ContentType?.MediaType.ShouldBe("application/json");
    }

    [Fact]
    public async Task ReplaceUserAsync_PutsMembership_ReturnsUser()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{
            ""schemas"": [""urn:ietf:params:scim:schemas:core:2.0:User""], ""id"": ""u-1"", ""userName"": ""a@b.com"",
            ""displayName"": ""Ada"", ""active"": true, ""name"": { ""formatted"": ""Ada"" },
            ""emails"": [{ ""primary"": true, ""value"": ""a@b.com"", ""type"": ""work"" }],
            ""meta"": { ""resourceType"": ""User"" } }");

        var result = await _client.ReplaceUserAsync("u-1",
            new ReplaceScimUserRequest { Active = true, Roles = ["MEMBER"] }, TestContext.Current.CancellationToken);

        result.UserName.ShouldBe("a@b.com");
        result.DisplayName.ShouldBe("Ada");
        result.Active.ShouldBeTrue();
        result.Emails.Single().Value.ShouldBe("a@b.com");
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Put);
        _httpHandler.LastRequest?.RequestUri?.AbsolutePath.ShouldBe("/api/public/scim/Users/u-1");
        using var json = JsonDocument.Parse((await _httpHandler.GetLastRequestBodyAsync())!);
        json.RootElement.GetProperty("schemas")[0].GetString()
            .ShouldBe("urn:ietf:params:scim:schemas:core:2.0:User");
        json.RootElement.GetProperty("active").GetBoolean().ShouldBeTrue();
        json.RootElement.GetProperty("roles")[0].GetString().ShouldBe("MEMBER");
    }

    [Fact]
    public async Task PatchUserAsync_SendsPatchOp()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, @"{ ""id"": ""u-1"", ""userName"": ""a@b.com"" }");

        await _client.PatchUserAsync("u-1", new ScimPatchRequest
        {
            Operations = [new ScimPatchOperation { Op = "replace", Value = new { active = false } }]
        }, TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Patch);
        using var json = JsonDocument.Parse((await _httpHandler.GetLastRequestBodyAsync())!);
        json.RootElement.GetProperty("schemas")[0].GetString()
            .ShouldBe("urn:ietf:params:scim:api:messages:2.0:PatchOp");
        var operation = json.RootElement.GetProperty("Operations")[0];
        operation.GetProperty("op").GetString().ShouldBe("replace");
        operation.TryGetProperty("path", out _).ShouldBeFalse();
        operation.GetProperty("value").GetProperty("active").GetBoolean().ShouldBeFalse();
    }

    [Fact]
    public async Task PatchUserAsync_NoContent_ReturnsNull()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.NoContent, "");

        var result = await _client.PatchUserAsync("u-1", new ScimPatchRequest
        {
            Operations = [new ScimPatchOperation { Op = "replace", Value = new { active = false } }]
        }, TestContext.Current.CancellationToken);

        result.ShouldBeNull();
    }

    [Fact]
    public async Task PatchUserAsync_HttpClientTimeout_ThrowsRequestTimeout()
    {
        var httpClient = new HttpClient(new HangingHttpMessageHandler())
        {
            BaseAddress = new Uri("https://api.test.com/"),
            Timeout = TimeSpan.FromMilliseconds(50)
        };
        var client = new LangfuseClient(httpClient, Substitute.For<ILogger<LangfuseClient>>());

        var ex = await Should.ThrowAsync<LangfuseApiException>(async () =>
            await client.PatchUserAsync("u-1", new ScimPatchRequest { Operations = [] }));

        ex.StatusCode.ShouldBe((int)HttpStatusCode.RequestTimeout);
    }

    [Fact]
    public async Task PatchUserAsync_Error_ThrowsLangfuseApiException()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.NotFound, @"{ ""message"": ""not found"" }");

        var ex = await Should.ThrowAsync<LangfuseApiException>(async () =>
            await _client.PatchUserAsync("u-1", new ScimPatchRequest { Operations = [] },
                TestContext.Current.CancellationToken));

        ex.StatusCode.ShouldBe(404);
    }

    [Fact]
    public async Task GetGroupsAsync_BuildsQuery_DeserializesPage()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK,
            $@"{{ ""schemas"": [], ""totalResults"": 1, ""startIndex"": 1, ""itemsPerPage"": 1, ""Resources"": [{GroupJson}] }}");

        var result = await _client.GetGroupsAsync("displayName eq \"Engineering\"", 1, 10, "members",
            TestContext.Current.CancellationToken);

        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe(
            "/api/public/scim/Groups?filter=displayName%20eq%20%22Engineering%22&startIndex=1&count=10&excludedAttributes=members");
        var group = result.Resources.Single();
        group.DisplayName.ShouldBe("Engineering");
        group.Members!.Single().Ref.ShouldBe("/Users/u-1");
        group.Meta.Location.ShouldBe("/Groups/g-1");
    }

    [Fact]
    public async Task CreateGroupAsync_PostsRequest()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, GroupJson);

        var result = await _client.CreateGroupAsync(new ScimGroupRequest
        {
            DisplayName = "Engineering",
            Members = [new ScimGroupMemberReference { Value = "u-1" }]
        }, TestContext.Current.CancellationToken);

        result.Id.ShouldBe("g-1");
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Post);
        _httpHandler.LastRequest?.RequestUri?.AbsolutePath.ShouldBe("/api/public/scim/Groups");
        using var json = JsonDocument.Parse((await _httpHandler.GetLastRequestBodyAsync())!);
        json.RootElement.GetProperty("displayName").GetString().ShouldBe("Engineering");
        json.RootElement.GetProperty("members")[0].GetProperty("value").GetString().ShouldBe("u-1");
    }

    [Fact]
    public async Task GroupByIdMethods_UseEscapedIdAndExcludedAttributes()
    {
        _httpHandler.SetupJsonResponse(HttpStatusCode.OK, GroupJson);
        var ct = TestContext.Current.CancellationToken;

        await _client.GetGroupAsync("g/1", "members", ct);
        _httpHandler.LastRequest?.RequestUri?.PathAndQuery
            .ShouldBe("/api/public/scim/Groups/g%2F1?excludedAttributes=members");

        await _client.ReplaceGroupAsync("g-1", new ScimGroupRequest { DisplayName = "Eng" }, cancellationToken: ct);
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Put);
        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe("/api/public/scim/Groups/g-1");

        await _client.PatchGroupAsync("g-1", new ScimPatchRequest
        {
            Operations = [new ScimPatchOperation { Op = "remove", Path = "members[value eq \"u-1\"]" }]
        }, cancellationToken: ct);
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Patch);

        await _client.DeleteGroupAsync("g-1", ct);
        _httpHandler.LastRequest?.Method.ShouldBe(HttpMethod.Delete);
        _httpHandler.LastRequest?.RequestUri?.PathAndQuery.ShouldBe("/api/public/scim/Groups/g-1");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task GroupAndUserMethods_EmptyId_ThrowArgumentException(string? id)
    {
        await Should.ThrowAsync<ArgumentException>(async () => await _client.GetGroupAsync(id!));
        await Should.ThrowAsync<ArgumentException>(async () => await _client.DeleteGroupAsync(id!));
        await Should.ThrowAsync<ArgumentException>(async () =>
            await _client.ReplaceUserAsync(id!, new ReplaceScimUserRequest()));
    }

    private class HangingHttpMessageHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }

    private class TestHttpMessageHandler : HttpMessageHandler
    {
        private readonly List<HttpRequestMessage> _requests = new();
        private string _json = "{}";
        private HttpStatusCode _statusCode = HttpStatusCode.OK;

        public HttpRequestMessage? LastRequest => _requests.LastOrDefault();

        public void SetupJsonResponse(HttpStatusCode statusCode, string json)
        {
            _statusCode = statusCode;
            _json = json;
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
            // A fresh response per call, because one test sends several requests.
            return Task.FromResult(new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_json, Encoding.UTF8, "application/json"),
                RequestMessage = request
            });
        }
    }
}

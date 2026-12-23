using System.Net;
using System.Text;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Shouldly;
using zborek.Langfuse.Client;
using zborek.Langfuse.Models.AuditLogExport;
using zborek.Langfuse.Models.BlobStorageIntegration;
using zborek.Langfuse.Models.Core;

namespace zborek.Langfuse.Tests.Client;

public class LangfuseClientAuditLogExportTests
{
    private const string Endpoint = "/api/public/organizations/audit-log-export";

    private const string ExportJson = """
                                      {
                                        "id": "export-1",
                                        "orgId": "org-1",
                                        "type": "S3",
                                        "bucketName": "audit-bucket",
                                        "endpoint": null,
                                        "region": "us-east-1",
                                        "authType": "ROLE_ARN",
                                        "accessKeyId": null,
                                        "roleArn": "arn:aws:iam::123456789012:role/audit",
                                        "externalId": "ext-1",
                                        "crossAccountRoleArn": "arn:aws:iam::210987654321:role/langfuse",
                                        "prefix": "audit/",
                                        "exportFrequency": "every_20_minutes",
                                        "enabled": false,
                                        "forcePathStyle": false,
                                        "fileType": "JSONL",
                                        "exportMode": "FULL_HISTORY",
                                        "exportStartDate": null,
                                        "compressed": true,
                                        "exportFieldGroups": ["audit_snapshots", "audit_query_details"],
                                        "syncStatus": "up_to_date",
                                        "nextSyncAt": null,
                                        "lastSyncAt": "2026-12-20T10:00:00.000Z",
                                        "lastError": null,
                                        "lastErrorAt": null,
                                        "createdAt": "2026-12-01T10:00:00.000Z",
                                        "updatedAt": "2026-12-02T10:00:00.000Z"
                                      }
                                      """;

    private readonly LangfuseClient _client;
    private readonly TestHttpMessageHandler _httpHandler = new();

    public LangfuseClientAuditLogExportTests()
    {
        var httpClient = new HttpClient(_httpHandler) { BaseAddress = new Uri("https://api.test.com/") };
        _client = new LangfuseClient(httpClient, Substitute.For<ILogger<LangfuseClient>>());
    }

    [Fact]
    public async Task GetAuditLogExportAsync_ReturnsExport()
    {
        _httpHandler.SetupResponse(HttpStatusCode.OK, ExportJson);

        var result = await _client.GetAuditLogExportAsync(TestContext.Current.CancellationToken);

        result.OrgId.ShouldBe("org-1");
        result.AuthType.ShouldBe(BlobStorageIntegrationAuthType.RoleArn);
        result.ExternalId.ShouldBe("ext-1");
        result.ExportFrequency.ShouldBe(BlobStorageExportFrequency.Every20Minutes);
        result.ExportFieldGroups.ShouldBe(
            [AuditLogExportFieldGroup.AuditSnapshots, AuditLogExportFieldGroup.AuditQueryDetails]);
        result.SyncStatus.ShouldBe(BlobStorageSyncStatus.Up_To_Date);
        result.NextSyncAt.ShouldBeNull();
        result.LastSyncAt.ShouldBe(new DateTime(2026, 12, 20, 10, 0, 0, DateTimeKind.Utc));
        _httpHandler.Method.ShouldBe(HttpMethod.Get);
        _httpHandler.Path.ShouldBe(Endpoint);
    }

    [Fact]
    public async Task GetAuditLogExportAsync_NotFound_ThrowsLangfuseApiException()
    {
        _httpHandler.SetupResponse(HttpStatusCode.NotFound, """{"message":"Not found"}""");

        var exception = await Should.ThrowAsync<LangfuseApiException>(async () =>
            await _client.GetAuditLogExportAsync());

        exception.StatusCode.ShouldBe(404);
    }

    [Fact]
    public async Task UpsertAuditLogExportAsync_PutsRequestInWireFormat()
    {
        _httpHandler.SetupResponse(HttpStatusCode.OK, ExportJson);

        var result = await _client.UpsertAuditLogExportAsync(new UpsertAuditLogExportRequest
        {
            Type = BlobStorageIntegrationType.S3,
            BucketName = "audit-bucket",
            Region = "us-east-1",
            AuthType = BlobStorageIntegrationAuthType.RoleArn,
            RoleArn = "arn:aws:iam::123456789012:role/audit",
            ExportFrequency = BlobStorageExportFrequency.Every20Minutes,
            Enabled = true,
            ForcePathStyle = false,
            FileType = BlobStorageIntegrationFileType.Jsonl,
            ExportMode = BlobStorageExportMode.FullHistory,
            ExportFieldGroups = [AuditLogExportFieldGroup.AuditSnapshots, AuditLogExportFieldGroup.AuditQueryDetails]
        }, TestContext.Current.CancellationToken);

        result.Id.ShouldBe("export-1");
        _httpHandler.Method.ShouldBe(HttpMethod.Put);
        _httpHandler.Path.ShouldBe(Endpoint);
        var body = _httpHandler.Body.ShouldNotBeNull();
        body.ShouldContain("\"authType\":\"ROLE_ARN\"");
        body.ShouldContain("\"exportFieldGroups\":[\"audit_snapshots\",\"audit_query_details\"]");
        body.ShouldNotContain("secretAccessKey");
    }

    [Fact]
    public async Task UpsertAuditLogExportAsync_NullRequest_ThrowsArgumentNullException()
    {
        await Should.ThrowAsync<ArgumentNullException>(async () => await _client.UpsertAuditLogExportAsync(null!));
    }

    [Fact]
    public async Task DeleteAuditLogExportAsync_ReturnsConfirmation()
    {
        _httpHandler.SetupResponse(HttpStatusCode.OK, """{"message":"Deleted"}""");

        var result = await _client.DeleteAuditLogExportAsync(TestContext.Current.CancellationToken);

        result.Message.ShouldBe("Deleted");
        _httpHandler.Method.ShouldBe(HttpMethod.Delete);
        _httpHandler.Path.ShouldBe(Endpoint);
    }

    private class TestHttpMessageHandler : HttpMessageHandler
    {
        private string _responseBody = "{}";
        private HttpStatusCode _statusCode;

        public HttpMethod? Method { get; private set; }
        public string? Path { get; private set; }
        public string? Body { get; private set; }

        public void SetupResponse(HttpStatusCode statusCode, string responseBody)
        {
            _statusCode = statusCode;
            _responseBody = responseBody;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Method = request.Method;
            Path = request.RequestUri?.AbsolutePath;
            Body = request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(_statusCode)
            {
                Content = new StringContent(_responseBody, Encoding.UTF8, "application/json")
            };
        }
    }
}

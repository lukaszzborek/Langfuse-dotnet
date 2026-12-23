using System.Text.Json;
using System.Text.Json.Serialization;
using Shouldly;
using zborek.Langfuse.Models.BlobStorageIntegration;
using zborek.Langfuse.Models.DashboardWidget;
using zborek.Langfuse.Models.LlmConnection;
using zborek.Langfuse.Models.Organization;
using zborek.Langfuse.Models.Project;
using zborek.Langfuse.Models.Score;

namespace zborek.Langfuse.Tests.Models;

public class UpdatedModelsTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    #region Organization Tests

    [Fact]
    public void Organization_Should_Serialize_Correctly()
    {
        // Arrange
        var org = new Organization
        {
            Id = "org-123",
            Name = "Test Organization"
        };

        // Act
        var json = JsonSerializer.Serialize(org, JsonOptions);

        // Assert
        json.ShouldContain("\"id\":\"org-123\"");
        json.ShouldContain("\"name\":\"Test Organization\"");
    }

    [Fact]
    public void Organization_Should_Deserialize_Correctly()
    {
        // Arrange
        var json = """
                   {
                     "id": "org-xyz",
                     "name": "My Company"
                   }
                   """;

        // Act
        var result = JsonSerializer.Deserialize<Organization>(json, JsonOptions);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe("org-xyz");
        result.Name.ShouldBe("My Company");
    }

    #endregion

    #region Project with Organization Tests

    [Fact]
    public void Project_Should_Deserialize_WithOrganization()
    {
        // Arrange
        var json = """
                   {
                     "id": "project-123",
                     "name": "My Project",
                     "organization": {
                       "id": "org-456",
                       "name": "My Org"
                     },
                     "metadata": null,
                     "retentionDays": 30
                   }
                   """;

        // Act
        var result = JsonSerializer.Deserialize<ProjectModel>(json, JsonOptions);

        // Assert
        result.ShouldNotBeNull();
        result.Id.ShouldBe("project-123");
        result.Name.ShouldBe("My Project");
        result.Organization.ShouldNotBeNull();
        result.Organization.Id.ShouldBe("org-456");
        result.Organization.Name.ShouldBe("My Org");
        result.RetentionDays.ShouldBe(30);
    }

    [Fact]
    public void Project_Should_Serialize_WithOrganization()
    {
        // Arrange
        var project = new ProjectModel
        {
            Id = "project-789",
            Name = "Test Project",
            Organization = new Organization
            {
                Id = "org-abc",
                Name = "Test Org"
            },
            RetentionDays = 90
        };

        // Act
        var json = JsonSerializer.Serialize(project, JsonOptions);

        // Assert
        json.ShouldContain("\"organization\":");
        json.ShouldContain("\"id\":\"org-abc\"");
        json.ShouldContain("\"name\":\"Test Org\"");
    }

    #endregion

    #region LlmConnection Config Tests

    [Fact]
    public void LlmConnection_Should_Deserialize_WithConfig()
    {
        // Arrange
        var json = """
                   {
                     "id": "conn-123",
                     "provider": "bedrock",
                     "adapter": "bedrock",
                     "displaySecretKey": "***",
                     "customModels": ["claude-3-sonnet"],
                     "withDefaultModels": true,
                     "extraHeaderKeys": [],
                     "config": {
                       "region": "us-east-1"
                     },
                     "createdAt": "2024-01-15T10:00:00Z",
                     "updatedAt": "2024-01-15T10:00:00Z"
                   }
                   """;

        // Act
        var result = JsonSerializer.Deserialize<LlmConnection>(json, JsonOptions);

        // Assert
        result.ShouldNotBeNull();
        result.Config.ShouldNotBeNull();
        result.Config["region"]?.ToString().ShouldBe("us-east-1");
    }

    [Fact]
    public void UpsertLlmConnectionRequest_Should_Serialize_WithConfig()
    {
        // Arrange
        var request = new UpsertLlmConnectionRequest
        {
            Provider = "vertex-ai",
            Adapter = LlmAdapter.GoogleVertexAi,
            SecretKey = "secret",
            Config = new Dictionary<string, object>
            {
                ["location"] = "us-central1"
            }
        };

        // Act
        var json = JsonSerializer.Serialize(request, JsonOptions);

        // Assert
        json.ShouldContain("\"config\":");
        json.ShouldContain("\"location\":\"us-central1\"");
    }

    #endregion

    #region Enum Wire Value Tests

    [Theory]
    [InlineData(BlobStorageExportFrequency.Every20Minutes, "every_20_minutes")]
    [InlineData(BlobStorageExportFrequency.Hourly, "hourly")]
    [InlineData(BlobStorageExportFrequency.Daily, "daily")]
    [InlineData(BlobStorageExportFrequency.Weekly, "weekly")]
    public void BlobStorageExportFrequency_RoundTripsWireValue(BlobStorageExportFrequency value, string wire)
    {
        JsonSerializer.Serialize(value, JsonOptions).ShouldBe($"\"{wire}\"");
        JsonSerializer.Deserialize<BlobStorageExportFrequency>($"\"{wire}\"", JsonOptions).ShouldBe(value);
    }

    [Fact]
    public void ScoreDataTypes_SupportText()
    {
        JsonSerializer.Serialize(ScoreDataType.Text, JsonOptions).ShouldBe("\"TEXT\"");
        JsonSerializer.Deserialize<ScoreConfigDataType>("\"TEXT\"", JsonOptions).ShouldBe(ScoreConfigDataType.Text);
    }

    [Fact]
    public void DashboardWidgetView_ReadsLegacyTraces()
    {
        JsonSerializer.Deserialize<DashboardWidgetView>("\"traces\"", JsonOptions).ShouldBe(DashboardWidgetView.Traces);
    }

    #endregion
}

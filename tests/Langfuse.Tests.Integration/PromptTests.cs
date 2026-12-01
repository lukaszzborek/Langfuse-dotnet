using Langfuse.Tests.Integration.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using zborek.Langfuse;
using zborek.Langfuse.Client;
using zborek.Langfuse.Models.Core;
using zborek.Langfuse.Models.Prompt;

namespace Langfuse.Tests.Integration;

[Collection(LangfuseTestCollection.Name)]
public class PromptTests
{
    private readonly LangfuseTestFixture _fixture;

    public PromptTests(LangfuseTestFixture fixture)
    {
        _fixture = fixture;
    }

    private ILangfuseClient CreateClient()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddLangfuse(config =>
        {
            config.Url = _fixture.LangfuseBaseUrl;
            config.PublicKey = _fixture.PublicKey;
            config.SecretKey = _fixture.SecretKey;
        });

        var provider = services.BuildServiceProvider();
        return provider.GetRequiredService<ILangfuseClient>();
    }

    [Fact]
    public async Task CreatePromptAsync_CreatesTextPrompt()
    {
        var client = CreateClient();
        var promptName = $"test-prompt-{Guid.NewGuid():N}";
        var request = new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Hello {{name}}, how can I help you today?",
            Config = new { temperature = 0.7, model = "gpt-4" },
            Labels = ["test"],
            Tags = ["integration-test"]
        };

        var prompt = await client.CreatePromptAsync(request, TestContext.Current.CancellationToken);

        prompt.ShouldNotBeNull();
        prompt.Name.ShouldBe(promptName);
        prompt.Version.ShouldBe(1);
        prompt.Type.ShouldBe("text");
        prompt.ShouldBeOfType<TextPrompt>();
        var textPrompt = (TextPrompt)prompt;
        textPrompt.PromptText.ShouldBe("Hello {{name}}, how can I help you today?");
    }

    [Fact]
    public async Task CreatePromptAsync_CreatesChatPrompt()
    {
        var client = CreateClient();
        var promptName = $"test-chat-prompt-{Guid.NewGuid():N}";
        var request = new CreateChatPromptRequest
        {
            Name = promptName,
            Prompt =
            [
                new ChatMessage { Role = "system", Content = "You are a helpful assistant." },
                new ChatMessage { Role = "user", Content = "{{user_input}}" }
            ],
            Config = new { temperature = 0.5 },
            Labels = ["test", "chat"]
        };

        var prompt = await client.CreatePromptAsync(request, TestContext.Current.CancellationToken);

        prompt.ShouldNotBeNull();
        prompt.Name.ShouldBe(promptName);
        prompt.Version.ShouldBe(1);
        prompt.Type.ShouldBe("chat");
        prompt.ShouldBeOfType<ChatPrompt>();
    }

    [Fact]
    public async Task GetPromptAsync_ReturnsByName()
    {
        var client = CreateClient();
        var promptName = $"test-prompt-{Guid.NewGuid():N}";
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Test prompt content",
            Labels = ["production"]
        }, TestContext.Current.CancellationToken);

        var prompt = await client.GetPromptAsync(promptName, cancellationToken: TestContext.Current.CancellationToken);

        prompt.ShouldNotBeNull();
        prompt.Name.ShouldBe(promptName);
        prompt.Version.ShouldBe(1);
    }

    [Fact]
    public async Task GetPromptAsync_ReturnsByVersion()
    {
        var client = CreateClient();
        var promptName = $"test-prompt-{Guid.NewGuid():N}";

        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Version 1 content"
        }, TestContext.Current.CancellationToken);

        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Version 2 content"
        }, TestContext.Current.CancellationToken);

        var promptV1 = await client.GetPromptAsync(promptName, 1, cancellationToken: TestContext.Current.CancellationToken);
        var promptV2 = await client.GetPromptAsync(promptName, 2, cancellationToken: TestContext.Current.CancellationToken);

        promptV1.Version.ShouldBe(1);
        promptV2.Version.ShouldBe(2);
        promptV1.ShouldBeOfType<TextPrompt>();
        promptV2.ShouldBeOfType<TextPrompt>();
        ((TextPrompt)promptV1).PromptText.ShouldBe("Version 1 content");
        ((TextPrompt)promptV2).PromptText.ShouldBe("Version 2 content");
    }

    [Fact]
    public async Task GetPromptAsync_ReturnsByLabel()
    {
        var client = CreateClient();
        var promptName = $"test-prompt-{Guid.NewGuid():N}";

        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Production content",
            Labels = ["production"]
        }, TestContext.Current.CancellationToken);

        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Development content",
            Labels = ["development"]
        }, TestContext.Current.CancellationToken);

        var prodPrompt = await client.GetPromptAsync(promptName, label: "production", cancellationToken: TestContext.Current.CancellationToken);

        prodPrompt.Version.ShouldBe(1);
        prodPrompt.Labels.ShouldContain("production");
    }

    [Fact(Skip = "GET /api/public/v3/prompts is on Langfuse main but not in release v4.90.0. Enable after the next release.")]
    public async Task GetPromptListV3Async_ReturnsPaginatedList()
    {
        var client = CreateClient();
        var prefix = $"list-prompt-{Guid.NewGuid():N}";

        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = $"{prefix}-1",
            Prompt = "Prompt 1",
            Labels = ["production"]
        }, TestContext.Current.CancellationToken);
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = $"{prefix}-2",
            Prompt = "Prompt 2"
        }, TestContext.Current.CancellationToken);

        var filter = $$"""[{"type":"string","column":"name","operator":"starts with","value":"{{prefix}}"}]""";
        var firstPage = await client.GetPromptListV3Async(new PromptListV3Request { Limit = 1, Filter = filter },
            TestContext.Current.CancellationToken);

        firstPage.Meta.Limit.ShouldBe(1);
        firstPage.Meta.Cursor.ShouldNotBeNull();
        firstPage.Data.Count.ShouldBe(1);

        var secondPage = await client.GetPromptListV3Async(
            new PromptListV3Request { Limit = 1, Filter = filter, Cursor = firstPage.Meta.Cursor },
            TestContext.Current.CancellationToken);

        secondPage.Data.Count.ShouldBe(1);
        var prompts = firstPage.Data.Concat(secondPage.Data).ToList();
        prompts.Select(p => p.Name).ShouldBe([$"{prefix}-1", $"{prefix}-2"], ignoreOrder: true);

        var withProduction = prompts.Single(p => p.Name == $"{prefix}-1");
        withProduction.Type.ShouldBe(PromptType.Text);
        withProduction.LatestVersion.ShouldBe(1);
        withProduction.ProductionVersion.ShouldBe(1);
        withProduction.ProductionVersionCreatedAt.ShouldNotBeNull();

        var withoutProduction = prompts.Single(p => p.Name == $"{prefix}-2");
        withoutProduction.ProductionVersion.ShouldBeNull();
        withoutProduction.ProductionVersionCreatedAt.ShouldBeNull();
    }

    [Fact]
    public async Task UpdatePromptVersionAsync_UpdatesLabels()
    {
        var client = CreateClient();
        var promptName = $"test-prompt-{Guid.NewGuid():N}";
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Test content",
            Labels = ["draft"]
        }, TestContext.Current.CancellationToken);

        var updated = await client.UpdatePromptVersionAsync(promptName, 1, new UpdatePromptVersionRequest
        {
            NewLabels = ["production", "active"]
        }, TestContext.Current.CancellationToken);

        updated.ShouldNotBeNull();
        updated.Labels.ShouldContain("production");
        updated.Labels.ShouldContain("active");
    }

    [Fact]
    public async Task UpdatePromptVersionAsync_RemovesLabels()
    {
        var client = CreateClient();
        var promptName = $"test-prompt-{Guid.NewGuid():N}";
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Test content",
            Labels = ["draft", "staging"]
        }, TestContext.Current.CancellationToken);

        var updated = await client.UpdatePromptVersionAsync(promptName, 1, new UpdatePromptVersionRequest
        {
            RemoveLabels = ["draft"]
        }, TestContext.Current.CancellationToken);

        updated.Labels.ShouldNotContain("draft");
        updated.Labels.ShouldContain("staging");
    }

    [Fact]
    public async Task GetPromptAsync_NotFound_ThrowsException()
    {
        var client = CreateClient();

        var exception = await Should.ThrowAsync<LangfuseApiException>(async () =>
            await client.GetPromptAsync("non-existent-prompt"));

        exception.StatusCode.ShouldBe(404);
    }

    [Fact]
    public async Task CreatePromptAsync_WithTags_SetsTagsCorrectly()
    {
        var client = CreateClient();
        var promptName = $"test-prompt-{Guid.NewGuid():N}";
        var request = new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Tagged prompt",
            Tags = ["tag1", "tag2", "tag3"]
        };

        var prompt = await client.CreatePromptAsync(request, TestContext.Current.CancellationToken);

        prompt.Tags.Count.ShouldBe(3);
        prompt.Tags.ShouldContain("tag1");
        prompt.Tags.ShouldContain("tag2");
        prompt.Tags.ShouldContain("tag3");
    }

    [Fact]
    public async Task GetPromptListAsync_FiltersByName()
    {
        var client = CreateClient();
        var uniqueName = $"unique-prompt-{Guid.NewGuid():N}";
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = uniqueName,
            Prompt = "Unique content"
        }, TestContext.Current.CancellationToken);

#pragma warning disable CS0618 // The v2 list stays covered until it is removed from the API.
        var result = await client.GetPromptListAsync(new PromptListRequest
#pragma warning restore CS0618
        {
            Name = uniqueName,
            Page = 1,
            Limit = 10
        }, TestContext.Current.CancellationToken);

        result.ShouldNotBeNull();
        result.Data.Length.ShouldBe(1);
        result.Data[0].Name.ShouldBe(uniqueName);
    }

    [Fact]
    public async Task CreatePromptAsync_TextPrompt_ValidatesAllResponseFields()
    {
        var client = CreateClient();
        var promptName = $"comprehensive-prompt-{Guid.NewGuid():N}";
        var promptContent = "Hello {{name}}, welcome to {{platform}}! Your query is: {{query}}";
        var config = new { temperature = 0.7, model = "gpt-4", maxTokens = 1000 };

        var request = new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = promptContent,
            Config = config,
            Labels = ["production", "active"],
            Tags = ["integration-test", "comprehensive"]
        };

        var prompt = await client.CreatePromptAsync(request, TestContext.Current.CancellationToken);

        prompt.ShouldBeOfType<TextPrompt>();
        var textPrompt = (TextPrompt)prompt;
        prompt.Name.ShouldBe(promptName);
        prompt.Version.ShouldBe(1);
        prompt.Type.ShouldBe("text");
        textPrompt.PromptText.ShouldBe(promptContent);
        prompt.Config.ShouldNotBeNull();
        prompt.Labels.ShouldNotBeNull();
        prompt.Labels.Count.ShouldBe(3);
        prompt.Labels.ShouldContain("production");
        prompt.Labels.ShouldContain("active");
        prompt.Labels.ShouldContain("latest");
        prompt.Tags.ShouldNotBeNull();
        prompt.Tags.Count.ShouldBe(2);
        prompt.Tags.ShouldContain("integration-test");
        prompt.Tags.ShouldContain("comprehensive");
    }

    [Fact]
    public async Task CreatePromptAsync_ChatPrompt_ValidatesAllResponseFields()
    {
        var client = CreateClient();
        var promptName = $"comprehensive-chat-{Guid.NewGuid():N}";
        var messages = new[]
        {
            new ChatMessage { Role = "system", Content = "You are a helpful assistant specialized in {{domain}}." },
            new ChatMessage { Role = "user", Content = "{{user_query}}" }
        };
        var config = new { temperature = 0.5, model = "gpt-4-turbo" };

        var request = new CreateChatPromptRequest
        {
            Name = promptName,
            Prompt = messages,
            Config = config,
            Labels = ["development"],
            Tags = ["chat", "integration-test"]
        };

        var prompt = await client.CreatePromptAsync(request, TestContext.Current.CancellationToken);

        prompt.ShouldBeOfType<ChatPrompt>();
        var chatPrompt = (ChatPrompt)prompt;
        prompt.Name.ShouldBe(promptName);
        prompt.Version.ShouldBe(1);
        prompt.Type.ShouldBe("chat");
        chatPrompt.PromptMessages.ShouldNotBeNull();
        chatPrompt.PromptMessages.Count.ShouldBe(2);
        prompt.Config.ShouldNotBeNull();
        prompt.Labels.ShouldContain("development");
        prompt.Tags.ShouldContain("chat");
        prompt.Tags.ShouldContain("integration-test");
    }

    [Fact]
    public async Task GetPromptAsync_ValidatesAllResponseFields()
    {
        var client = CreateClient();
        var promptName = $"get-{Guid.NewGuid():N}";
        var promptContent = "Test prompt for get validation with {{placeholder}}";
        var config = new { temperature = 0.8 };

        var result = await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = promptContent,
            Config = config,
            Labels = ["production"],
            Tags = ["validation"]
        }, TestContext.Current.CancellationToken);

        result.ShouldNotBeNull();

        var prompt = await client.GetPromptAsync(promptName, cancellationToken: TestContext.Current.CancellationToken);

        prompt.ShouldBeOfType<TextPrompt>();
        var textPrompt = (TextPrompt)prompt;
        prompt.Name.ShouldBe(promptName);
        prompt.Version.ShouldBe(1);
        prompt.Type.ShouldBe("text");
        textPrompt.PromptText.ShouldBe(promptContent);
        prompt.Config.ShouldNotBeNull();
        prompt.Labels.ShouldContain("production");
        prompt.Tags.ShouldContain("validation");
    }

    [Fact]
    public async Task GetPromptAsync_TestLabel()
    {
        var client = CreateClient();
        var promptName = $"get-{Guid.NewGuid():N}";
        var promptContent = "Test prompt for get validation with {{placeholder}}";
        var config = new { temperature = 0.8 };

        var result = await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = promptContent,
            Config = config,
            Labels = ["test"],
            Tags = ["validation"]
        }, TestContext.Current.CancellationToken);

        var exception = await Should.ThrowAsync<LangfuseApiException>(() => client.GetPromptAsync(promptName));
        exception.StatusCode.ShouldBe(404);

        var prompt = await client.GetPromptAsync(promptName, label: "test", cancellationToken: TestContext.Current.CancellationToken);

        prompt.ShouldBeOfType<TextPrompt>();
        var textPrompt = (TextPrompt)prompt;
        prompt.Name.ShouldBe(promptName);
        prompt.Version.ShouldBe(1);
        prompt.Type.ShouldBe("text");
        textPrompt.PromptText.ShouldBe(promptContent);
        prompt.Config.ShouldNotBeNull();
        prompt.Labels.ShouldContain("test");
        prompt.Tags.ShouldContain("validation");
    }

    [Fact]
    public async Task UpdatePromptVersionAsync_ValidatesAllResponseFields()
    {
        var client = CreateClient();
        var promptName = $"update-validation-{Guid.NewGuid():N}";
        var promptContent = "Test prompt for update validation";

        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = promptContent,
            Config = new { temperature = 0.7 },
            Labels = ["draft"],
            Tags = ["test"]
        }, TestContext.Current.CancellationToken);

        var updated = await client.UpdatePromptVersionAsync(promptName, 1, new UpdatePromptVersionRequest
        {
            NewLabels = ["production", "active"]
        }, TestContext.Current.CancellationToken);

        updated.ShouldNotBeNull();
        updated.Name.ShouldBe(promptName);
        updated.Version.ShouldBe(1);
        updated.Type.ShouldBe("text");
        updated.Config.ShouldNotBeNull();
        updated.Labels.ShouldNotBeNull();
        updated.Labels.ShouldContain("production");
        updated.Labels.ShouldContain("active");
        updated.Tags.ShouldNotBeNull();
        updated.Tags.ShouldContain("test");
    }

    #region Delete Prompt Tests

    [Fact]
    public async Task DeletePromptAsync_DeletesAllVersions()
    {
        var client = CreateClient();
        var promptName = $"delete-all-{Guid.NewGuid():N}";

        // Create multiple versions
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Version 1 content"
        }, TestContext.Current.CancellationToken);

        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Version 2 content"
        }, TestContext.Current.CancellationToken);

        // Verify prompts exist
        var prompt = await client.GetPromptAsync(promptName, label: "latest",
            cancellationToken: TestContext.Current.CancellationToken);
        prompt.Version.ShouldBe(2);

        // Delete all versions
        await client.DeletePromptAsync(promptName, cancellationToken: TestContext.Current.CancellationToken);

        // Verify prompts are deleted
        var exception = await Should.ThrowAsync<LangfuseApiException>(async () =>
            await client.GetPromptAsync(promptName));
        exception.StatusCode.ShouldBe(404);
    }

    [Fact]
    public async Task DeletePromptAsync_ByVersion_DeletesSpecificVersion()
    {
        var client = CreateClient();
        var promptName = $"delete-version-{Guid.NewGuid():N}";

        // Create two versions
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Version 1 content"
        }, TestContext.Current.CancellationToken);

        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Version 2 content"
        }, TestContext.Current.CancellationToken);

        // Delete version 1
        await client.DeletePromptAsync(promptName, 1, cancellationToken: TestContext.Current.CancellationToken);

        // Version 1 should be deleted
        var exception = await Should.ThrowAsync<LangfuseApiException>(async () =>
            await client.GetPromptAsync(promptName, 1));
        exception.StatusCode.ShouldBe(404);

        // Version 2 should still exist
        var v2Prompt = await client.GetPromptAsync(promptName, 2, cancellationToken: TestContext.Current.CancellationToken);
        v2Prompt.ShouldNotBeNull();
        v2Prompt.Version.ShouldBe(2);
    }

    [Fact]
    public async Task DeletePromptAsync_ByLabel_DeletesVersionWithLabel()
    {
        var client = CreateClient();
        var promptName = $"delete-label-{Guid.NewGuid():N}";

        // Create a prompt with a specific label
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Production version",
            Labels = ["production"]
        }, TestContext.Current.CancellationToken);

        // Create another version with different label
        await client.CreatePromptAsync(new CreateTextPromptRequest
        {
            Name = promptName,
            Prompt = "Staging version",
            Labels = ["staging"]
        }, TestContext.Current.CancellationToken);

        // Delete by label
        await client.DeletePromptAsync(promptName, label: "production", cancellationToken: TestContext.Current.CancellationToken);

        // Production version should be deleted
        var exception = await Should.ThrowAsync<LangfuseApiException>(async () =>
            await client.GetPromptAsync(promptName, label: "production"));
        exception.StatusCode.ShouldBe(404);

        // Staging version should still exist
        var stagingPrompt = await client.GetPromptAsync(promptName, label: "staging", cancellationToken: TestContext.Current.CancellationToken);
        stagingPrompt.ShouldNotBeNull();
    }

    [Fact]
    public async Task DeletePromptAsync_NonExistent_ThrowsException()
    {
        var client = CreateClient();
        var nonExistentName = $"non-existent-{Guid.NewGuid():N}";

        var exception = await Should.ThrowAsync<LangfuseApiException>(async () =>
            await client.DeletePromptAsync(nonExistentName));

        exception.StatusCode.ShouldBe(404);
    }

    [Fact]
    public async Task DeletePromptAsync_EmptyName_ThrowsArgumentException()
    {
        var client = CreateClient();

        await Should.ThrowAsync<ArgumentException>(async () =>
            await client.DeletePromptAsync(string.Empty));
    }

    #endregion
}
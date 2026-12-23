# LangfuseDotnet — API Client

> ILangfuseClient provides full access to the Langfuse REST API.
> All methods accept an optional `CancellationToken`.
> See [api-types.md](api-types.md) for request/response type definitions.
> The client targets the Langfuse v4 API. The v3 read and ingestion endpoints (traces, sessions, v1 observations and metrics, v2 scores, dataset runs) are not available. Send traces through OpenTelemetry (see [tracing.md](tracing.md)) and read data with the Observations V2, Scores V3, Metrics V2 and Experiments APIs.

## Prompts

```
GetPromptListV3Async(PromptListV3Request?) → PromptMetaListV3Response   // cursor pagination
GetPromptListAsync(PromptListRequest?) → PromptMetaListResponse         // obsolete: v2 endpoint is deprecated
GetPromptAsync(name, version?, label?, resolve?) → Prompt
UpdatePromptVersionAsync(name, version, UpdatePromptVersionRequest) → Prompt   // add or remove labels
CreatePromptAsync(CreatePromptRequest) → Prompt
UpdatePromptAsync(name, CreatePromptRequest) → Prompt
DeletePromptAsync(name)
DeletePromptVersionAsync(name, version)
```

Example:
```csharp
var prompt = await _langfuseClient.GetPromptAsync("my-prompt", label: "production");
```

## Datasets

```
GetDatasetListAsync(DatasetListRequest) → PaginatedDatasets
GetDatasetAsync(name) → DatasetModel
CreateDatasetAsync(CreateDatasetRequest) → DatasetModel
```

## Dataset Items

```
GetDatasetItemListAsync(DatasetItemListRequest) → PaginatedDatasetItems
GetDatasetItemAsync(id) → DatasetItem
CreateDatasetItemAsync(CreateDatasetItemRequest) → DatasetItem
DeleteDatasetItemAsync(id) → DeleteDatasetItemResponse
```

`DatasetItem.Version` is the time this version of the item became current. Pass a timestamp in `DatasetItemListRequest.Version` to list items as they were at that time.

## Experiments

Experiments replace the v3 dataset runs and dataset run items.

```
GetExperimentsAsync(ExperimentListRequest) → ExperimentsResponse
GetExperimentItemsAsync(ExperimentItemListRequest) → ExperimentItemsResponse
```

## Scores

```
CreateScoreAsync(ScoreCreateRequest) → CreateScoreBatchResponse
CreateScoresAsync(IReadOnlyCollection<ScoreCreateRequest>) → CreateScoreBatchResponse
GetScoresV3Async(ScoreV3ListRequest?) → GetScoresV3Response
DeleteScoreAsync(id)
```

Scores are created asynchronously. The response has no score id: `Message` is `"Accepted"` on HTTP 202, and `Accepted`/`Rejected`/`Errors` are set on partial acceptance (HTTP 207). `CreateScoreAsync` throws `LangfuseApiException` when the server rejects its score. When `ScoreCreateRequest.Id` is null, the client sets it to a new GUID before sending, so read `request.Id` afterwards to find or delete the score. To update a score, send it again with the same `Id` and `Timestamp`.

Example:
```csharp
await _langfuseClient.CreateScoreAsync(new ScoreCreateRequest
{
    Id = "score-123",
    TraceId = "trace-123",
    Name = "accuracy",
    Value = 0.95
});
```

## Score Configs

```
GetScoreConfigListAsync(ScoreConfigListRequest?) → ScoreConfigListResponse
GetScoreConfigAsync(id) → ScoreConfig
CreateScoreConfigAsync(CreateScoreConfigRequest) → ScoreConfig
UpdateScoreConfigAsync(id, UpdateScoreConfigRequest) → ScoreConfig
DeleteScoreConfigAsync(id)
```

## Traces

```
DeleteTraceAsync(id) → DeleteTraceResponse
DeleteTraceManyAsync(DeleteTraceManyRequest) → DeleteTraceResponse
```

## Observations

Read traces, spans, generations and events through Observations V2. Filter by `TraceId` or `SessionId` to read one trace or session.

```
GetObservationsV2Async(ObservationsV2Request?) → ObservationsV2Response
```

## Comments

```
GetCommentListAsync(objectId) → GetCommentsResponse
CreateCommentAsync(CreateCommentRequest) → CreateCommentResponse
DeleteCommentAsync(id)
```

## Media

```
UploadMediaAsync(MediaUploadRequest) → MediaUploadResponse
GetMediaAsync(id) → GetMediaResponse
UpdateMediaAsync(id, MediaUpdateRequest) → MediaModel
DeleteMediaAsync(id)
```

## Models

```
GetModelListAsync(ModelListRequest?) → PaginatedModels
GetModelAsync(id) → Model
CreateModelAsync(CreateModelRequest) → Model
```

Organization-level models need an organization API key:

```
GetOrganizationModelListAsync(OrganizationModelListRequest?) → PaginatedOrganizationModels
GetOrganizationModelAsync(id) → OrganizationModel
UpsertOrganizationModelAsync(UpsertOrganizationModelRequest) → OrganizationModel   // keyed by ModelName
DeleteOrganizationModelAsync(id) → DeleteOrganizationModelResponse
```

## Metrics

```
GetMetricsV2Async(MetricsV2Request) → MetricsV2Response
```

## Annotation Queues

```
GetAnnotationQueueListAsync(AnnotationQueueListRequest?) → AnnotationQueueListResponse
CreateAnnotationQueueAsync(CreateAnnotationQueueRequest) → AnnotationQueueModel
GetAnnotationQueueItemsAsync(queueId, AnnotationQueueItemListRequest) → AnnotationQueueItemListResponse
CreateAnnotationQueueItemAsync(queueId, CreateAnnotationQueueItemRequest) → AnnotationQueueItem
UpdateAnnotationQueueItemAsync(itemId, UpdateAnnotationQueueItemRequest) → AnnotationQueueItem
DeleteAnnotationQueueItemAsync(itemId) → DeleteAnnotationQueueItemResponse
AssignAnnotationQueueItemAsync(itemId, AnnotationQueueAssignmentRequest) → CreateAnnotationQueueAssignmentResponse
DeleteAnnotationQueueAssignmentAsync(assignmentId) → DeleteAnnotationQueueAssignmentResponse
```

## Blob Storage Integrations

```
GetBlobStorageIntegrationsAsync() → BlobStorageIntegrationsResponse
CreateBlobStorageIntegrationAsync(CreateBlobStorageIntegrationRequest) → BlobStorageIntegrationResponse
DeleteBlobStorageIntegrationAsync(id) → BlobStorageIntegrationDeletionResponse
```

## Audit Log Export

Needs an organization API key:

```
GetAuditLogExportAsync() → AuditLogExportResponse
UpsertAuditLogExportAsync(UpsertAuditLogExportRequest) → AuditLogExportResponse
DeleteAuditLogExportAsync() → BlobStorageIntegrationDeletionResponse
```

Get and delete throw `LangfuseApiException` (404) when the organization has no export.

## LLM Connections

```
GetLlmConnectionsAsync(page?, limit?) → PaginatedLlmConnections
UpsertLlmConnectionAsync(UpsertLlmConnectionRequest) → LlmConnection
DeleteLlmConnectionAsync(id) → DeleteLlmConnectionResponse
```

Organization-level connections need an organization API key:

```
GetOrganizationLlmConnectionsAsync(page?, limit?) → PaginatedLlmConnections
UpsertOrganizationLlmConnectionAsync(UpsertLlmConnectionRequest) → LlmConnection
DeleteOrganizationLlmConnectionAsync(id) → DeleteLlmConnectionResponse
```

## Skills

```
GetSkillListAsync(SkillListRequest?) → SkillMetaListResponse
GetSkillAsync(skillName, version?, label?, includeContent?) → SkillVersion
CreateSkillVersionAsync(CreateSkillVersionRequest) → SkillVersion
UpdateSkillAsync(skillName, UpdateSkillRequest) → SkillVersion
GetSkillFileContentsAsync(sha256Hashes) → SkillFileContentsResponse
UpdateSkillVersionLabelsAsync(skillName, version, UpdateSkillLabelsRequest) → SkillVersion
DeleteSkillVersionAsync(skillName, version) → DeleteSkillVersionResponse
```

`GetSkillAsync` returns the `production` label when no version or label is given. Set `includeContent` to get file text in `SkillFile.Content`.

## Organization

```
GetOrganizationProjectsAsync() → OrganizationProjectsResponse
GetOrganizationApiKeysAsync() → OrganizationApiKeysResponse
GetMembershipsAsync(email?) → MembershipsResponse
CreateOrUpdateMembershipAsync(CreateMembershipRequest) → MembershipResponse
DeleteOrganizationMembershipAsync(DeleteMembershipRequest) → MembershipDeletionResponse
GetProjectMembershipsAsync(projectId) → MembershipsResponse
CreateOrUpdateOrganizationProjectMembershipAsync(projectId, CreateMembershipRequest) → MembershipResponse
DeleteProjectMembershipAsync(projectId, DeleteMembershipRequest) → MembershipDeletionResponse
```

## Project

```
GetProjectsAsync() → PaginatedProjects
CreateProjectAsync(CreateProjectRequest) → Project
UpdateProjectAsync(projectId, UpdateProjectRequest) → Project
DeleteProjectAsync(projectId) → ProjectDeletionResponse
GetApiKeysAsync(projectId) → ApiKeyList
CreateApiKeyAsync(projectId, CreateApiKeyRequest) → ApiKeyResponse
DeleteApiKeyAsync(projectId, apiKeyId) → ApiKeyDeletionResponse
```

## SCIM (User Provisioning)

```
GetServiceProviderConfigAsync() → ScimServiceProviderConfig
GetSchemasAsync() → List<ScimSchema>
GetResourceTypesAsync() → List<ScimResourceType>
GetUsersAsync(filter?, startIndex?, count?) → PaginatedScimUsers
CreateUserAsync(CreateScimUserRequest) → ScimUser
GetUserAsync(userId) → ScimUser
ReplaceUserAsync(userId, ReplaceScimUserRequest) → ScimUser
PatchUserAsync(userId, ScimPatchRequest) → ScimUser?   // null when the user was removed (204)
DeleteUserAsync(userId)
GetGroupsAsync(filter?, startIndex?, count?, excludedAttributes?) → PaginatedScimGroups
CreateGroupAsync(ScimGroupRequest) → ScimGroup
GetGroupAsync(groupId, excludedAttributes?) → ScimGroup
ReplaceGroupAsync(groupId, ScimGroupRequest, excludedAttributes?) → ScimGroup
PatchGroupAsync(groupId, ScimPatchRequest, excludedAttributes?) → ScimGroup
DeleteGroupAsync(groupId)
```

## Health

```
GetHealthAsync() → HealthResponse
```

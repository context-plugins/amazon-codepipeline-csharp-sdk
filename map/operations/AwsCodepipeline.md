<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsCodepipeline — operations

Accessor: `client.AwsCodepipeline` · Source: `src/AmazonCodepipeline/Api/AwsCodepipeline.cs` · 39 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcknowledgeJob

- **Auth**: `options.Sigv4`
- **Signature**: `AcknowledgeJob(AcknowledgeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AcknowledgeJobError>> AcknowledgeJobAsResult(AcknowledgeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcknowledgeJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcknowledgeJobRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/AcknowledgeJobRequest.cs` |
| `XAmzTarget` | `src/AmazonCodepipeline/Models/Enums/XAmzTarget.cs` |
| `AcknowledgeJobError` | `src/AmazonCodepipeline/Errors/AcknowledgeJobError.cs` |

### AcknowledgeThirdPartyJob

- **Auth**: `options.Sigv4`
- **Signature**: `AcknowledgeThirdPartyJob(AcknowledgeThirdPartyJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AcknowledgeThirdPartyJobError>> AcknowledgeThirdPartyJobAsResult(AcknowledgeThirdPartyJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcknowledgeThirdPartyJobError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcknowledgeThirdPartyJobRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/AcknowledgeThirdPartyJobRequest.cs` |
| `XAmzTargetAcknowledgeThirdPartyJob` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetAcknowledgeThirdPartyJob.cs` |
| `AcknowledgeThirdPartyJobError` | `src/AmazonCodepipeline/Errors/AcknowledgeThirdPartyJobError.cs` |

### CreateCustomActionType

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomActionType(CreateCustomActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCustomActionTypeError>> CreateCustomActionTypeAsResult(CreateCustomActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCustomActionTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomActionTypeRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/CreateCustomActionTypeRequest.cs` |
| `XAmzTargetCreateCustomActionType` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetCreateCustomActionType.cs` |
| `CreateCustomActionTypeError` | `src/AmazonCodepipeline/Errors/CreateCustomActionTypeError.cs` |

### CreatePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePipeline(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePipelineError>> CreatePipelineAsResult(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePipelineRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/CreatePipelineRequest.cs` |
| `XAmzTargetCreatePipeline` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetCreatePipeline.cs` |
| `CreatePipelineError` | `src/AmazonCodepipeline/Errors/CreatePipelineError.cs` |

### DeleteCustomActionType

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomActionType(DeleteCustomActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCustomActionTypeError>> DeleteCustomActionTypeAsResult(DeleteCustomActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCustomActionTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomActionTypeRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/DeleteCustomActionTypeRequest.cs` |
| `XAmzTargetDeleteCustomActionType` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetDeleteCustomActionType.cs` |
| `DeleteCustomActionTypeError` | `src/AmazonCodepipeline/Errors/DeleteCustomActionTypeError.cs` |

### DeletePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePipeline(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePipelineError>> DeletePipelineAsResult(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePipelineRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/DeletePipelineRequest.cs` |
| `XAmzTargetDeletePipeline` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetDeletePipeline.cs` |
| `DeletePipelineError` | `src/AmazonCodepipeline/Errors/DeletePipelineError.cs` |

### DeleteWebhook

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteWebhookError>> DeleteWebhookAsResult(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteWebhookRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/DeleteWebhookRequest.cs` |
| `XAmzTargetDeleteWebhook` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetDeleteWebhook.cs` |
| `DeleteWebhookError` | `src/AmazonCodepipeline/Errors/DeleteWebhookError.cs` |

### DeregisterWebhookWithThirdParty

- **Auth**: `options.Sigv4`
- **Signature**: `DeregisterWebhookWithThirdParty(DeregisterWebhookWithThirdPartyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeregisterWebhookWithThirdPartyError>> DeregisterWebhookWithThirdPartyAsResult(DeregisterWebhookWithThirdPartyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeregisterWebhookWithThirdPartyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeregisterWebhookWithThirdPartyRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/DeregisterWebhookWithThirdPartyRequest.cs` |
| `XAmzTargetDeregisterWebhookWithThirdParty` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetDeregisterWebhookWithThirdParty.cs` |
| `DeregisterWebhookWithThirdPartyError` | `src/AmazonCodepipeline/Errors/DeregisterWebhookWithThirdPartyError.cs` |

### DisableStageTransition

- **Auth**: `options.Sigv4`
- **Signature**: `DisableStageTransition(DisableStageTransitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisableStageTransitionError>> DisableStageTransitionAsResult(DisableStageTransitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisableStageTransitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableStageTransitionRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/DisableStageTransitionRequest.cs` |
| `XAmzTargetDisableStageTransition` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetDisableStageTransition.cs` |
| `DisableStageTransitionError` | `src/AmazonCodepipeline/Errors/DisableStageTransitionError.cs` |

### EnableStageTransition

- **Auth**: `options.Sigv4`
- **Signature**: `EnableStageTransition(EnableStageTransitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, EnableStageTransitionError>> EnableStageTransitionAsResult(EnableStageTransitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<EnableStageTransitionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableStageTransitionRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/EnableStageTransitionRequest.cs` |
| `XAmzTargetEnableStageTransition` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetEnableStageTransition.cs` |
| `EnableStageTransitionError` | `src/AmazonCodepipeline/Errors/EnableStageTransitionError.cs` |

### GetActionType

- **Auth**: `options.Sigv4`
- **Signature**: `GetActionType(GetActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetActionTypeError>> GetActionTypeAsResult(GetActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetActionTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetActionTypeRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/GetActionTypeRequest.cs` |
| `XAmzTargetGetActionType` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetGetActionType.cs` |
| `GetActionTypeError` | `src/AmazonCodepipeline/Errors/GetActionTypeError.cs` |

### GetJobDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetJobDetails(GetJobDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetJobDetailsError>> GetJobDetailsAsResult(GetJobDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetJobDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetJobDetailsRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/GetJobDetailsRequest.cs` |
| `XAmzTargetGetJobDetails` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetGetJobDetails.cs` |
| `GetJobDetailsError` | `src/AmazonCodepipeline/Errors/GetJobDetailsError.cs` |

### GetPipeline

- **Auth**: `options.Sigv4`
- **Signature**: `GetPipeline(GetPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPipelineError>> GetPipelineAsResult(GetPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipelineRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/GetPipelineRequest.cs` |
| `XAmzTargetGetPipeline` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetGetPipeline.cs` |
| `GetPipelineError` | `src/AmazonCodepipeline/Errors/GetPipelineError.cs` |

### GetPipelineExecution

- **Auth**: `options.Sigv4`
- **Signature**: `GetPipelineExecution(GetPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPipelineExecutionError>> GetPipelineExecutionAsResult(GetPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPipelineExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipelineExecutionRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/GetPipelineExecutionRequest.cs` |
| `XAmzTargetGetPipelineExecution` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetGetPipelineExecution.cs` |
| `GetPipelineExecutionError` | `src/AmazonCodepipeline/Errors/GetPipelineExecutionError.cs` |

### GetPipelineState

- **Auth**: `options.Sigv4`
- **Signature**: `GetPipelineState(GetPipelineStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPipelineStateError>> GetPipelineStateAsResult(GetPipelineStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPipelineStateError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipelineStateRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/GetPipelineStateRequest.cs` |
| `XAmzTargetGetPipelineState` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetGetPipelineState.cs` |
| `GetPipelineStateError` | `src/AmazonCodepipeline/Errors/GetPipelineStateError.cs` |

### GetThirdPartyJobDetails

- **Auth**: `options.Sigv4`
- **Signature**: `GetThirdPartyJobDetails(GetThirdPartyJobDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetThirdPartyJobDetailsError>> GetThirdPartyJobDetailsAsResult(GetThirdPartyJobDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetThirdPartyJobDetailsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetThirdPartyJobDetailsRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/GetThirdPartyJobDetailsRequest.cs` |
| `XAmzTargetGetThirdPartyJobDetails` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetGetThirdPartyJobDetails.cs` |
| `GetThirdPartyJobDetailsError` | `src/AmazonCodepipeline/Errors/GetThirdPartyJobDetailsError.cs` |

### ListActionExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListActionExecutions(ListActionExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListActionExecutionsError>> ListActionExecutionsAsResult(ListActionExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListActionExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActionExecutionsRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/ListActionExecutionsRequest.cs` |
| `XAmzTargetListActionExecutions` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListActionExecutions.cs` |
| `ListActionExecutionsError` | `src/AmazonCodepipeline/Errors/ListActionExecutionsError.cs` |

### ListActionTypes

- **Auth**: `options.Sigv4`
- **Signature**: `ListActionTypes(ListActionTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListActionTypesError>> ListActionTypesAsResult(ListActionTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListActionTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListActionTypesRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/ListActionTypesRequest.cs` |
| `XAmzTargetListActionTypes` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListActionTypes.cs` |
| `ListActionTypesError` | `src/AmazonCodepipeline/Errors/ListActionTypesError.cs` |

### ListPipelineExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelineExecutions(ListPipelineExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPipelineExecutionsError>> ListPipelineExecutionsAsResult(ListPipelineExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPipelineExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelineExecutionsRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/ListPipelineExecutionsRequest.cs` |
| `XAmzTargetListPipelineExecutions` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListPipelineExecutions.cs` |
| `ListPipelineExecutionsError` | `src/AmazonCodepipeline/Errors/ListPipelineExecutionsError.cs` |

### ListPipelines

- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelines(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPipelinesError>> ListPipelinesAsResult(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPipelinesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelinesRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/ListPipelinesRequest.cs` |
| `XAmzTargetListPipelines` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListPipelines.cs` |
| `ListPipelinesError` | `src/AmazonCodepipeline/Errors/ListPipelinesError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/ListTagsForResourceRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonCodepipeline/Errors/ListTagsForResourceError.cs` |

### ListWebhooks

- **Auth**: `options.Sigv4`
- **Signature**: `ListWebhooks(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListWebhooksError>> ListWebhooksAsResult(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListWebhooksError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListWebhooksRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/ListWebhooksRequest.cs` |
| `XAmzTargetListWebhooks` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListWebhooks.cs` |
| `ListWebhooksError` | `src/AmazonCodepipeline/Errors/ListWebhooksError.cs` |

### PollForJobs

- **Auth**: `options.Sigv4`
- **Signature**: `PollForJobs(PollForJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PollForJobsError>> PollForJobsAsResult(PollForJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PollForJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PollForJobsRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PollForJobsRequest.cs` |
| `XAmzTargetPollForJobs` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPollForJobs.cs` |
| `PollForJobsError` | `src/AmazonCodepipeline/Errors/PollForJobsError.cs` |

### PollForThirdPartyJobs

- **Auth**: `options.Sigv4`
- **Signature**: `PollForThirdPartyJobs(PollForThirdPartyJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PollForThirdPartyJobsError>> PollForThirdPartyJobsAsResult(PollForThirdPartyJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PollForThirdPartyJobsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PollForThirdPartyJobsRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PollForThirdPartyJobsRequest.cs` |
| `XAmzTargetPollForThirdPartyJobs` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPollForThirdPartyJobs.cs` |
| `PollForThirdPartyJobsError` | `src/AmazonCodepipeline/Errors/PollForThirdPartyJobsError.cs` |

### PutActionRevision

- **Auth**: `options.Sigv4`
- **Signature**: `PutActionRevision(PutActionRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutActionRevisionError>> PutActionRevisionAsResult(PutActionRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutActionRevisionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutActionRevisionRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PutActionRevisionRequest.cs` |
| `XAmzTargetPutActionRevision` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPutActionRevision.cs` |
| `PutActionRevisionError` | `src/AmazonCodepipeline/Errors/PutActionRevisionError.cs` |

### PutApprovalResult

- **Auth**: `options.Sigv4`
- **Signature**: `PutApprovalResult(PutApprovalResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutApprovalResultError>> PutApprovalResultAsResult(PutApprovalResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutApprovalResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutApprovalResultRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PutApprovalResultRequest.cs` |
| `XAmzTargetPutApprovalResult` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPutApprovalResult.cs` |
| `PutApprovalResultError` | `src/AmazonCodepipeline/Errors/PutApprovalResultError.cs` |

### PutJobFailureResult

- **Auth**: `options.Sigv4`
- **Signature**: `PutJobFailureResult(PutJobFailureResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutJobFailureResultError>> PutJobFailureResultAsResult(PutJobFailureResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutJobFailureResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutJobFailureResultRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PutJobFailureResultRequest.cs` |
| `XAmzTargetPutJobFailureResult` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPutJobFailureResult.cs` |
| `PutJobFailureResultError` | `src/AmazonCodepipeline/Errors/PutJobFailureResultError.cs` |

### PutJobSuccessResult

- **Auth**: `options.Sigv4`
- **Signature**: `PutJobSuccessResult(PutJobSuccessResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutJobSuccessResultError>> PutJobSuccessResultAsResult(PutJobSuccessResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutJobSuccessResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutJobSuccessResultRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PutJobSuccessResultRequest.cs` |
| `XAmzTargetPutJobSuccessResult` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPutJobSuccessResult.cs` |
| `PutJobSuccessResultError` | `src/AmazonCodepipeline/Errors/PutJobSuccessResultError.cs` |

### PutThirdPartyJobFailureResult

- **Auth**: `options.Sigv4`
- **Signature**: `PutThirdPartyJobFailureResult(PutThirdPartyJobFailureResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutThirdPartyJobFailureResultError>> PutThirdPartyJobFailureResultAsResult(PutThirdPartyJobFailureResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutThirdPartyJobFailureResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutThirdPartyJobFailureResultRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PutThirdPartyJobFailureResultRequest.cs` |
| `XAmzTargetPutThirdPartyJobFailureResult` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPutThirdPartyJobFailureResult.cs` |
| `PutThirdPartyJobFailureResultError` | `src/AmazonCodepipeline/Errors/PutThirdPartyJobFailureResultError.cs` |

### PutThirdPartyJobSuccessResult

- **Auth**: `options.Sigv4`
- **Signature**: `PutThirdPartyJobSuccessResult(PutThirdPartyJobSuccessResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutThirdPartyJobSuccessResultError>> PutThirdPartyJobSuccessResultAsResult(PutThirdPartyJobSuccessResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutThirdPartyJobSuccessResultError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutThirdPartyJobSuccessResultRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PutThirdPartyJobSuccessResultRequest.cs` |
| `XAmzTargetPutThirdPartyJobSuccessResult` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPutThirdPartyJobSuccessResult.cs` |
| `PutThirdPartyJobSuccessResultError` | `src/AmazonCodepipeline/Errors/PutThirdPartyJobSuccessResultError.cs` |

### PutWebhook

- **Auth**: `options.Sigv4`
- **Signature**: `PutWebhook(PutWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PutWebhookError>> PutWebhookAsResult(PutWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PutWebhookError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutWebhookRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/PutWebhookRequest.cs` |
| `XAmzTargetPutWebhook` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPutWebhook.cs` |
| `PutWebhookError` | `src/AmazonCodepipeline/Errors/PutWebhookError.cs` |

### RegisterWebhookWithThirdParty

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterWebhookWithThirdParty(RegisterWebhookWithThirdPartyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RegisterWebhookWithThirdPartyError>> RegisterWebhookWithThirdPartyAsResult(RegisterWebhookWithThirdPartyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterWebhookWithThirdPartyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterWebhookWithThirdPartyRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/RegisterWebhookWithThirdPartyRequest.cs` |
| `XAmzTargetRegisterWebhookWithThirdParty` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetRegisterWebhookWithThirdParty.cs` |
| `RegisterWebhookWithThirdPartyError` | `src/AmazonCodepipeline/Errors/RegisterWebhookWithThirdPartyError.cs` |

### RetryStageExecution

- **Auth**: `options.Sigv4`
- **Signature**: `RetryStageExecution(RetryStageExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RetryStageExecutionError>> RetryStageExecutionAsResult(RetryStageExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetryStageExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetryStageExecutionRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/RetryStageExecutionRequest.cs` |
| `XAmzTargetRetryStageExecution` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetRetryStageExecution.cs` |
| `RetryStageExecutionError` | `src/AmazonCodepipeline/Errors/RetryStageExecutionError.cs` |

### StartPipelineExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StartPipelineExecution(StartPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartPipelineExecutionError>> StartPipelineExecutionAsResult(StartPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartPipelineExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartPipelineExecutionRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/StartPipelineExecutionRequest.cs` |
| `XAmzTargetStartPipelineExecution` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetStartPipelineExecution.cs` |
| `StartPipelineExecutionError` | `src/AmazonCodepipeline/Errors/StartPipelineExecutionError.cs` |

### StopPipelineExecution

- **Auth**: `options.Sigv4`
- **Signature**: `StopPipelineExecution(StopPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopPipelineExecutionError>> StopPipelineExecutionAsResult(StopPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopPipelineExecutionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopPipelineExecutionRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/StopPipelineExecutionRequest.cs` |
| `XAmzTargetStopPipelineExecution` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetStopPipelineExecution.cs` |
| `StopPipelineExecutionError` | `src/AmazonCodepipeline/Errors/StopPipelineExecutionError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TagResourceError>> TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/TagResourceRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonCodepipeline/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UntagResourceError>> UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/UntagResourceRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonCodepipeline/Errors/UntagResourceError.cs` |

### UpdateActionType

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateActionType(UpdateActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdateActionTypeError>> UpdateActionTypeAsResult(UpdateActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateActionTypeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateActionTypeRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/UpdateActionTypeRequest.cs` |
| `XAmzTargetUpdateActionType` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetUpdateActionType.cs` |
| `UpdateActionTypeError` | `src/AmazonCodepipeline/Errors/UpdateActionTypeError.cs` |

### UpdatePipeline

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePipeline(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdatePipelineError>> UpdatePipelineAsResult(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePipelineError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePipelineRequest` | `src/AmazonCodepipeline/Requests/AwsCodepipeline/UpdatePipelineRequest.cs` |
| `XAmzTargetUpdatePipeline` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetUpdatePipeline.cs` |
| `UpdatePipelineError` | `src/AmazonCodepipeline/Errors/UpdatePipelineError.cs` |


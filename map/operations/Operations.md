<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCodepipeline/Api/Operations.cs` · 10 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AcknowledgeJob2

- **Auth**: `options.Sigv4`
- **Signature**: `AcknowledgeJob2(AcknowledgeJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AcknowledgeJob2Error>> AcknowledgeJob2AsResult(AcknowledgeJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcknowledgeJob2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcknowledgeJob2Request` | `src/AmazonCodepipeline/Requests/Operations/AcknowledgeJob2Request.cs` |
| `XAmzTarget` | `src/AmazonCodepipeline/Models/Enums/XAmzTarget.cs` |
| `AcknowledgeJob2Error` | `src/AmazonCodepipeline/Errors/AcknowledgeJob2Error.cs` |

### AcknowledgeThirdPartyJob2

- **Auth**: `options.Sigv4`
- **Signature**: `AcknowledgeThirdPartyJob2(AcknowledgeThirdPartyJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AcknowledgeThirdPartyJob2Error>> AcknowledgeThirdPartyJob2AsResult(AcknowledgeThirdPartyJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AcknowledgeThirdPartyJob2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AcknowledgeThirdPartyJob2Request` | `src/AmazonCodepipeline/Requests/Operations/AcknowledgeThirdPartyJob2Request.cs` |
| `XAmzTargetAcknowledgeThirdPartyJob` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetAcknowledgeThirdPartyJob.cs` |
| `AcknowledgeThirdPartyJob2Error` | `src/AmazonCodepipeline/Errors/AcknowledgeThirdPartyJob2Error.cs` |

### ListDeployActionExecutionTargets

- **Auth**: `options.Sigv4`
- **Signature**: `ListDeployActionExecutionTargets(ListDeployActionExecutionTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListDeployActionExecutionTargetsError>> ListDeployActionExecutionTargetsAsResult(ListDeployActionExecutionTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListDeployActionExecutionTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDeployActionExecutionTargetsRequest` | `src/AmazonCodepipeline/Requests/Operations/ListDeployActionExecutionTargetsRequest.cs` |
| `XAmzTargetListDeployActionExecutionTargets` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListDeployActionExecutionTargets.cs` |
| `ListDeployActionExecutionTargetsError` | `src/AmazonCodepipeline/Errors/ListDeployActionExecutionTargetsError.cs` |

### ListRuleExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `ListRuleExecutions(ListRuleExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListRuleExecutionsError>> ListRuleExecutionsAsResult(ListRuleExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRuleExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRuleExecutionsRequest` | `src/AmazonCodepipeline/Requests/Operations/ListRuleExecutionsRequest.cs` |
| `XAmzTargetListRuleExecutions` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListRuleExecutions.cs` |
| `ListRuleExecutionsError` | `src/AmazonCodepipeline/Errors/ListRuleExecutionsError.cs` |

### ListRuleTypes

- **Auth**: `options.Sigv4`
- **Signature**: `ListRuleTypes(ListRuleTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListRuleTypesError>> ListRuleTypesAsResult(ListRuleTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListRuleTypesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRuleTypesRequest` | `src/AmazonCodepipeline/Requests/Operations/ListRuleTypesRequest.cs` |
| `XAmzTargetListRuleTypes` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListRuleTypes.cs` |
| `ListRuleTypesError` | `src/AmazonCodepipeline/Errors/ListRuleTypesError.cs` |

### OverrideStageCondition

- **Auth**: `options.Sigv4`
- **Signature**: `OverrideStageCondition(OverrideStageConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, OverrideStageConditionError>> OverrideStageConditionAsResult(OverrideStageConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<OverrideStageConditionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `OverrideStageConditionRequest` | `src/AmazonCodepipeline/Requests/Operations/OverrideStageConditionRequest.cs` |
| `XAmzTargetOverrideStageCondition` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetOverrideStageCondition.cs` |
| `OverrideStageConditionError` | `src/AmazonCodepipeline/Errors/OverrideStageConditionError.cs` |

### PollForJobs2

- **Auth**: `options.Sigv4`
- **Signature**: `PollForJobs2(PollForJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PollForJobs2Error>> PollForJobs2AsResult(PollForJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PollForJobs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PollForJobs2Request` | `src/AmazonCodepipeline/Requests/Operations/PollForJobs2Request.cs` |
| `XAmzTargetPollForJobs` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPollForJobs.cs` |
| `PollForJobs2Error` | `src/AmazonCodepipeline/Errors/PollForJobs2Error.cs` |

### PollForThirdPartyJobs2

- **Auth**: `options.Sigv4`
- **Signature**: `PollForThirdPartyJobs2(PollForThirdPartyJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PollForThirdPartyJobs2Error>> PollForThirdPartyJobs2AsResult(PollForThirdPartyJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PollForThirdPartyJobs2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PollForThirdPartyJobs2Request` | `src/AmazonCodepipeline/Requests/Operations/PollForThirdPartyJobs2Request.cs` |
| `XAmzTargetPollForThirdPartyJobs` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetPollForThirdPartyJobs.cs` |
| `PollForThirdPartyJobs2Error` | `src/AmazonCodepipeline/Errors/PollForThirdPartyJobs2Error.cs` |

### RetryStageExecution2

- **Auth**: `options.Sigv4`
- **Signature**: `RetryStageExecution2(RetryStageExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RetryStageExecution2Error>> RetryStageExecution2AsResult(RetryStageExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RetryStageExecution2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RetryStageExecution2Request` | `src/AmazonCodepipeline/Requests/Operations/RetryStageExecution2Request.cs` |
| `XAmzTargetRetryStageExecution` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetRetryStageExecution.cs` |
| `RetryStageExecution2Error` | `src/AmazonCodepipeline/Errors/RetryStageExecution2Error.cs` |

### RollbackStage

- **Auth**: `options.Sigv4`
- **Signature**: `RollbackStage(RollbackStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RollbackStageError>> RollbackStageAsResult(RollbackStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RollbackStageError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RollbackStageRequest` | `src/AmazonCodepipeline/Requests/Operations/RollbackStageRequest.cs` |
| `XAmzTargetRollbackStage` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetRollbackStage.cs` |
| `RollbackStageError` | `src/AmazonCodepipeline/Errors/RollbackStageError.cs` |


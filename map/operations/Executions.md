<!-- Generated file — do not edit; regenerated with the SDK. -->

# Executions — operations

Accessor: `client.Executions` · Source: `src/AmazonCodepipeline/Api/Executions.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetPipelineExecution2

- **Auth**: `options.Sigv4`
- **Signature**: `GetPipelineExecution2(GetPipelineExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPipelineExecution2Error>> GetPipelineExecution2AsResult(GetPipelineExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPipelineExecution2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipelineExecution2Request` | `src/AmazonCodepipeline/Requests/Executions/GetPipelineExecution2Request.cs` |
| `XAmzTargetGetPipelineExecution` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetGetPipelineExecution.cs` |
| `GetPipelineExecution2Error` | `src/AmazonCodepipeline/Errors/GetPipelineExecution2Error.cs` |

### StartPipelineExecution2

- **Auth**: `options.Sigv4`
- **Signature**: `StartPipelineExecution2(StartPipelineExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartPipelineExecution2Error>> StartPipelineExecution2AsResult(StartPipelineExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartPipelineExecution2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartPipelineExecution2Request` | `src/AmazonCodepipeline/Requests/Executions/StartPipelineExecution2Request.cs` |
| `XAmzTargetStartPipelineExecution` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetStartPipelineExecution.cs` |
| `StartPipelineExecution2Error` | `src/AmazonCodepipeline/Errors/StartPipelineExecution2Error.cs` |


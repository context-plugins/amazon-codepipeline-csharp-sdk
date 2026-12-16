<!-- Generated file — do not edit; regenerated with the SDK. -->

# Pipelines — operations

Accessor: `client.Pipelines` · Source: `src/AmazonCodepipeline/Api/Pipelines.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePipeline2

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePipeline2(CreatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreatePipeline2Error>> CreatePipeline2AsResult(CreatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreatePipeline2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePipeline2Request` | `src/AmazonCodepipeline/Requests/Pipelines/CreatePipeline2Request.cs` |
| `XAmzTargetCreatePipeline` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetCreatePipeline.cs` |
| `CreatePipeline2Error` | `src/AmazonCodepipeline/Errors/CreatePipeline2Error.cs` |

### DeletePipeline2

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePipeline2(DeletePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeletePipeline2Error>> DeletePipeline2AsResult(DeletePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeletePipeline2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePipeline2Request` | `src/AmazonCodepipeline/Requests/Pipelines/DeletePipeline2Request.cs` |
| `XAmzTargetDeletePipeline` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetDeletePipeline.cs` |
| `DeletePipeline2Error` | `src/AmazonCodepipeline/Errors/DeletePipeline2Error.cs` |

### GetPipeline2

- **Auth**: `options.Sigv4`
- **Signature**: `GetPipeline2(GetPipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, GetPipeline2Error>> GetPipeline2AsResult(GetPipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<GetPipeline2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetPipeline2Request` | `src/AmazonCodepipeline/Requests/Pipelines/GetPipeline2Request.cs` |
| `XAmzTargetGetPipeline` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetGetPipeline.cs` |
| `GetPipeline2Error` | `src/AmazonCodepipeline/Errors/GetPipeline2Error.cs` |

### ListPipelines2

- **Auth**: `options.Sigv4`
- **Signature**: `ListPipelines2(ListPipelines2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListPipelines2Error>> ListPipelines2AsResult(ListPipelines2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListPipelines2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPipelines2Request` | `src/AmazonCodepipeline/Requests/Pipelines/ListPipelines2Request.cs` |
| `XAmzTargetListPipelines` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetListPipelines.cs` |
| `ListPipelines2Error` | `src/AmazonCodepipeline/Errors/ListPipelines2Error.cs` |

### UpdatePipeline2

- **Auth**: `options.Sigv4`
- **Signature**: `UpdatePipeline2(UpdatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, UpdatePipeline2Error>> UpdatePipeline2AsResult(UpdatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdatePipeline2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdatePipeline2Request` | `src/AmazonCodepipeline/Requests/Pipelines/UpdatePipeline2Request.cs` |
| `XAmzTargetUpdatePipeline` | `src/AmazonCodepipeline/Models/Enums/XAmzTargetUpdatePipeline.cs` |
| `UpdatePipeline2Error` | `src/AmazonCodepipeline/Errors/UpdatePipeline2Error.cs` |


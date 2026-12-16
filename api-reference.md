# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCodepipelineClient](src/AmazonCodepipeline/AmazonCodepipelineClient.cs)

## AwsCodepipeline

> Source: [AwsCodepipeline](src/AmazonCodepipeline/Api/AwsCodepipeline.cs)

<details>
<summary><code>Task AcknowledgeJob(AcknowledgeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specified job and whether that job has been received by the job worker. Used for custom actions only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.AcknowledgeJob(new AcknowledgeJobRequest
    {
        XAmzTarget = XAmzTarget.CodePipeline20150709AcknowledgeJob,
    });
}
catch (ApiException<AcknowledgeJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.AcknowledgeJobAsResult(new AcknowledgeJobRequest
{
    XAmzTarget = XAmzTarget.CodePipeline20150709AcknowledgeJob,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcknowledgeJobRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/AcknowledgeJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[AcknowledgeJobError](src/AmazonCodepipeline/Errors/AcknowledgeJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AcknowledgeJobError&gt;&gt; AcknowledgeJobAsResult(AcknowledgeJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AcknowledgeThirdPartyJob(AcknowledgeThirdPartyJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms a job worker has received the specified job. Used for partner actions only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.AcknowledgeThirdPartyJob(new AcknowledgeThirdPartyJobRequest
    {
        XAmzTarget = XAmzTargetAcknowledgeThirdPartyJob.CodePipeline20150709AcknowledgeThirdPartyJob,
    });
}
catch (ApiException<AcknowledgeThirdPartyJobError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.AcknowledgeThirdPartyJobAsResult(new AcknowledgeThirdPartyJobRequest
{
    XAmzTarget = XAmzTargetAcknowledgeThirdPartyJob.CodePipeline20150709AcknowledgeThirdPartyJob,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcknowledgeThirdPartyJobRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/AcknowledgeThirdPartyJobRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[AcknowledgeThirdPartyJobError](src/AmazonCodepipeline/Errors/AcknowledgeThirdPartyJobError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AcknowledgeThirdPartyJobError&gt;&gt; AcknowledgeThirdPartyJobAsResult(AcknowledgeThirdPartyJobRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCustomActionType(CreateCustomActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new custom action that can be used in all pipelines associated with the Amazon Web Services account. Only used for custom actions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.CreateCustomActionType(new CreateCustomActionTypeRequest
    {
        XAmzTarget = XAmzTargetCreateCustomActionType.CodePipeline20150709CreateCustomActionType,
    });
}
catch (ApiException<CreateCustomActionTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.CreateCustomActionTypeAsResult(new CreateCustomActionTypeRequest
{
    XAmzTarget = XAmzTargetCreateCustomActionType.CodePipeline20150709CreateCustomActionType,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomActionTypeRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/CreateCustomActionTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[CreateCustomActionTypeError](src/AmazonCodepipeline/Errors/CreateCustomActionTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateCustomActionTypeError&gt;&gt; CreateCustomActionTypeAsResult(CreateCustomActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreatePipeline(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a pipeline. In the pipeline structure, you must include either artifactStore or artifactStores in your pipeline, but you cannot use both. If you create a cross-region action in your pipeline, you must use artifactStores.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.CreatePipeline(new CreatePipelineRequest
    {
        XAmzTarget = XAmzTargetCreatePipeline.CodePipeline20150709CreatePipeline,
    });
}
catch (ApiException<CreatePipelineError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.CreatePipelineAsResult(new CreatePipelineRequest
{
    XAmzTarget = XAmzTargetCreatePipeline.CodePipeline20150709CreatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePipelineRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/CreatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[CreatePipelineError](src/AmazonCodepipeline/Errors/CreatePipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePipelineError&gt;&gt; CreatePipelineAsResult(CreatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCustomActionType(DeleteCustomActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Marks a custom action as deleted. PollForJobs for the custom action fails after the action is marked for deletion. Used for custom actions only. To re-create a custom action after it has been deleted you must use a string in the version field that has never been used before. This string can be an incremented version number, for example. To restore a deleted custom action, use a JSON file that is identical to the deleted action, including the original string in the version field.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.DeleteCustomActionType(new DeleteCustomActionTypeRequest
    {
        XAmzTarget = XAmzTargetDeleteCustomActionType.CodePipeline20150709DeleteCustomActionType,
    });
}
catch (ApiException<DeleteCustomActionTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.DeleteCustomActionTypeAsResult(new DeleteCustomActionTypeRequest
{
    XAmzTarget = XAmzTargetDeleteCustomActionType.CodePipeline20150709DeleteCustomActionType,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomActionTypeRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/DeleteCustomActionTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomActionTypeError](src/AmazonCodepipeline/Errors/DeleteCustomActionTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCustomActionTypeError&gt;&gt; DeleteCustomActionTypeAsResult(DeleteCustomActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePipeline(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.DeletePipeline(new DeletePipelineRequest
    {
        XAmzTarget = XAmzTargetDeletePipeline.CodePipeline20150709DeletePipeline,
    });
}
catch (ApiException<DeletePipelineError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.DeletePipelineAsResult(new DeletePipelineRequest
{
    XAmzTarget = XAmzTargetDeletePipeline.CodePipeline20150709DeletePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePipelineRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/DeletePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[DeletePipelineError](src/AmazonCodepipeline/Errors/DeletePipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePipelineError&gt;&gt; DeletePipelineAsResult(DeletePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteWebhook(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously created webhook by name. Deleting the webhook stops CodePipeline from starting a pipeline every time an external event occurs. The API returns successfully when trying to delete a webhook that is already deleted. If a deleted webhook is re-created by calling PutWebhook with the same name, it will have a different URL.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.DeleteWebhook(new DeleteWebhookRequest
    {
        XAmzTarget = XAmzTargetDeleteWebhook.CodePipeline20150709DeleteWebhook,
    });
}
catch (ApiException<DeleteWebhookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.DeleteWebhookAsResult(new DeleteWebhookRequest
{
    XAmzTarget = XAmzTargetDeleteWebhook.CodePipeline20150709DeleteWebhook,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteWebhookRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/DeleteWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[DeleteWebhookError](src/AmazonCodepipeline/Errors/DeleteWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteWebhookError&gt;&gt; DeleteWebhookAsResult(DeleteWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeregisterWebhookWithThirdParty(DeregisterWebhookWithThirdPartyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the connection between the webhook that was created by CodePipeline and the external tool with events to be detected. Currently supported only for webhooks that target an action type of GitHub.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.DeregisterWebhookWithThirdParty(new DeregisterWebhookWithThirdPartyRequest
    {
        XAmzTarget = XAmzTargetDeregisterWebhookWithThirdParty.CodePipeline20150709DeregisterWebhookWithThirdParty,
    });
}
catch (ApiException<DeregisterWebhookWithThirdPartyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.DeregisterWebhookWithThirdPartyAsResult(
    new DeregisterWebhookWithThirdPartyRequest
    {
        XAmzTarget = XAmzTargetDeregisterWebhookWithThirdParty.CodePipeline20150709DeregisterWebhookWithThirdParty,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeregisterWebhookWithThirdPartyRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/DeregisterWebhookWithThirdPartyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[DeregisterWebhookWithThirdPartyError](src/AmazonCodepipeline/Errors/DeregisterWebhookWithThirdPartyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeregisterWebhookWithThirdPartyError&gt;&gt; DeregisterWebhookWithThirdPartyAsResult(DeregisterWebhookWithThirdPartyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableStageTransition(DisableStageTransitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Prevents artifacts in a pipeline from transitioning to the next stage in the pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.DisableStageTransition(new DisableStageTransitionRequest
    {
        XAmzTarget = XAmzTargetDisableStageTransition.CodePipeline20150709DisableStageTransition,
    });
}
catch (ApiException<DisableStageTransitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.DisableStageTransitionAsResult(new DisableStageTransitionRequest
{
    XAmzTarget = XAmzTargetDisableStageTransition.CodePipeline20150709DisableStageTransition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableStageTransitionRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/DisableStageTransitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[DisableStageTransitionError](src/AmazonCodepipeline/Errors/DisableStageTransitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisableStageTransitionError&gt;&gt; DisableStageTransitionAsResult(DisableStageTransitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableStageTransition(EnableStageTransitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables artifacts in a pipeline to transition to a stage in a pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.EnableStageTransition(new EnableStageTransitionRequest
    {
        XAmzTarget = XAmzTargetEnableStageTransition.CodePipeline20150709EnableStageTransition,
    });
}
catch (ApiException<EnableStageTransitionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.EnableStageTransitionAsResult(new EnableStageTransitionRequest
{
    XAmzTarget = XAmzTargetEnableStageTransition.CodePipeline20150709EnableStageTransition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableStageTransitionRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/EnableStageTransitionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[EnableStageTransitionError](src/AmazonCodepipeline/Errors/EnableStageTransitionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, EnableStageTransitionError&gt;&gt; EnableStageTransitionAsResult(EnableStageTransitionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetActionType(GetActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an action type created for an external provider, where the action is to be used by customers of the external provider. The action can be created with any supported integration model.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.GetActionType(new GetActionTypeRequest
    {
        XAmzTarget = XAmzTargetGetActionType.CodePipeline20150709GetActionType,
    });
}
catch (ApiException<GetActionTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.GetActionTypeAsResult(new GetActionTypeRequest
{
    XAmzTarget = XAmzTargetGetActionType.CodePipeline20150709GetActionType,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetActionTypeRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/GetActionTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[GetActionTypeError](src/AmazonCodepipeline/Errors/GetActionTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetActionTypeError&gt;&gt; GetActionTypeAsResult(GetActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetJobDetails(GetJobDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a job. Used for custom actions only. When this API is called, CodePipeline returns temporary credentials for the S3 bucket used to store artifacts for the pipeline, if the action requires access to that S3 bucket for input or output artifacts. This API also returns any secret values defined for the action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.GetJobDetails(new GetJobDetailsRequest
    {
        XAmzTarget = XAmzTargetGetJobDetails.CodePipeline20150709GetJobDetails,
    });
}
catch (ApiException<GetJobDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.GetJobDetailsAsResult(new GetJobDetailsRequest
{
    XAmzTarget = XAmzTargetGetJobDetails.CodePipeline20150709GetJobDetails,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetJobDetailsRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/GetJobDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[GetJobDetailsError](src/AmazonCodepipeline/Errors/GetJobDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetJobDetailsError&gt;&gt; GetJobDetailsAsResult(GetJobDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPipeline(GetPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the metadata, structure, stages, and actions of a pipeline. Can be used to return the entire structure of a pipeline in JSON format, which can then be modified and used to update the pipeline structure with UpdatePipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.GetPipeline(new GetPipelineRequest
    {
        XAmzTarget = XAmzTargetGetPipeline.CodePipeline20150709GetPipeline,
    });
}
catch (ApiException<GetPipelineError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.GetPipelineAsResult(new GetPipelineRequest
{
    XAmzTarget = XAmzTargetGetPipeline.CodePipeline20150709GetPipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipelineRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/GetPipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[GetPipelineError](src/AmazonCodepipeline/Errors/GetPipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPipelineError&gt;&gt; GetPipelineAsResult(GetPipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPipelineExecution(GetPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an execution of a pipeline, including details about artifacts, the pipeline execution ID, and the name, version, and status of the pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.GetPipelineExecution(new GetPipelineExecutionRequest
    {
        XAmzTarget = XAmzTargetGetPipelineExecution.CodePipeline20150709GetPipelineExecution,
    });
}
catch (ApiException<GetPipelineExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.GetPipelineExecutionAsResult(new GetPipelineExecutionRequest
{
    XAmzTarget = XAmzTargetGetPipelineExecution.CodePipeline20150709GetPipelineExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipelineExecutionRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/GetPipelineExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[GetPipelineExecutionError](src/AmazonCodepipeline/Errors/GetPipelineExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPipelineExecutionError&gt;&gt; GetPipelineExecutionAsResult(GetPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPipelineState(GetPipelineStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about the state of a pipeline, including the stages and actions. Values returned in the revisionId and revisionUrl fields indicate the source revision information, such as the commit ID, for the current state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.GetPipelineState(new GetPipelineStateRequest
    {
        XAmzTarget = XAmzTargetGetPipelineState.CodePipeline20150709GetPipelineState,
    });
}
catch (ApiException<GetPipelineStateError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.GetPipelineStateAsResult(new GetPipelineStateRequest
{
    XAmzTarget = XAmzTargetGetPipelineState.CodePipeline20150709GetPipelineState,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipelineStateRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/GetPipelineStateRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[GetPipelineStateError](src/AmazonCodepipeline/Errors/GetPipelineStateError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPipelineStateError&gt;&gt; GetPipelineStateAsResult(GetPipelineStateRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetThirdPartyJobDetails(GetThirdPartyJobDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Requests the details of a job for a third party action. Used for partner actions only. When this API is called, CodePipeline returns temporary credentials for the S3 bucket used to store artifacts for the pipeline, if the action requires access to that S3 bucket for input or output artifacts. This API also returns any secret values defined for the action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.GetThirdPartyJobDetails(new GetThirdPartyJobDetailsRequest
    {
        XAmzTarget = XAmzTargetGetThirdPartyJobDetails.CodePipeline20150709GetThirdPartyJobDetails,
    });
}
catch (ApiException<GetThirdPartyJobDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.GetThirdPartyJobDetailsAsResult(new GetThirdPartyJobDetailsRequest
{
    XAmzTarget = XAmzTargetGetThirdPartyJobDetails.CodePipeline20150709GetThirdPartyJobDetails,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetThirdPartyJobDetailsRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/GetThirdPartyJobDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[GetThirdPartyJobDetailsError](src/AmazonCodepipeline/Errors/GetThirdPartyJobDetailsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetThirdPartyJobDetailsError&gt;&gt; GetThirdPartyJobDetailsAsResult(GetThirdPartyJobDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListActionExecutions(ListActionExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the action executions that have occurred in a pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.ListActionExecutions(new ListActionExecutionsRequest
    {
        XAmzTarget = XAmzTargetListActionExecutions.CodePipeline20150709ListActionExecutions,
    });
}
catch (ApiException<ListActionExecutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.ListActionExecutionsAsResult(new ListActionExecutionsRequest
{
    XAmzTarget = XAmzTargetListActionExecutions.CodePipeline20150709ListActionExecutions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListActionExecutionsRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/ListActionExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListActionExecutionsError](src/AmazonCodepipeline/Errors/ListActionExecutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListActionExecutionsError&gt;&gt; ListActionExecutionsAsResult(ListActionExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListActionTypes(ListActionTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a summary of all CodePipeline action types associated with your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.ListActionTypes(new ListActionTypesRequest
    {
        XAmzTarget = XAmzTargetListActionTypes.CodePipeline20150709ListActionTypes,
    });
}
catch (ApiException<ListActionTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.ListActionTypesAsResult(new ListActionTypesRequest
{
    XAmzTarget = XAmzTargetListActionTypes.CodePipeline20150709ListActionTypes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListActionTypesRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/ListActionTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListActionTypesError](src/AmazonCodepipeline/Errors/ListActionTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListActionTypesError&gt;&gt; ListActionTypesAsResult(ListActionTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPipelineExecutions(ListPipelineExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a summary of the most recent executions for a pipeline. When applying the filter for pipeline executions that have succeeded in the stage, the operation returns all executions in the current pipeline version beginning on February 1, 2024.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.ListPipelineExecutions(new ListPipelineExecutionsRequest
    {
        XAmzTarget = XAmzTargetListPipelineExecutions.CodePipeline20150709ListPipelineExecutions,
    });
}
catch (ApiException<ListPipelineExecutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.ListPipelineExecutionsAsResult(new ListPipelineExecutionsRequest
{
    XAmzTarget = XAmzTargetListPipelineExecutions.CodePipeline20150709ListPipelineExecutions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelineExecutionsRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/ListPipelineExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListPipelineExecutionsError](src/AmazonCodepipeline/Errors/ListPipelineExecutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPipelineExecutionsError&gt;&gt; ListPipelineExecutionsAsResult(ListPipelineExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPipelines(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a summary of all of the pipelines associated with your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.ListPipelines(new ListPipelinesRequest
    {
        XAmzTarget = XAmzTargetListPipelines.CodePipeline20150709ListPipelines,
    });
}
catch (ApiException<ListPipelinesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.ListPipelinesAsResult(new ListPipelinesRequest
{
    XAmzTarget = XAmzTargetListPipelines.CodePipeline20150709ListPipelines,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelinesRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/ListPipelinesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListPipelinesError](src/AmazonCodepipeline/Errors/ListPipelinesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPipelinesError&gt;&gt; ListPipelinesAsResult(ListPipelinesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the set of key-value pairs (metadata) that are used to manage the resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.ListTagsForResource(new ListTagsForResourceRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.CodePipeline20150709ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    XAmzTarget = XAmzTargetListTagsForResource.CodePipeline20150709ListTagsForResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonCodepipeline/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListWebhooks(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a listing of all the webhooks in this Amazon Web Services Region for this account. The output lists all webhooks and includes the webhook URL and ARN and the configuration for each webhook. If a secret token was provided, it will be redacted in the response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.ListWebhooks(new ListWebhooksRequest
    {
        XAmzTarget = XAmzTargetListWebhooks.CodePipeline20150709ListWebhooks,
    });
}
catch (ApiException<ListWebhooksError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.ListWebhooksAsResult(new ListWebhooksRequest
{
    XAmzTarget = XAmzTargetListWebhooks.CodePipeline20150709ListWebhooks,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListWebhooksRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/ListWebhooksRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListWebhooksError](src/AmazonCodepipeline/Errors/ListWebhooksError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListWebhooksError&gt;&gt; ListWebhooksAsResult(ListWebhooksRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PollForJobs(PollForJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about any jobs for CodePipeline to act on. PollForJobs is valid only for action types with "Custom" in the owner field. If the action type contains AWS or ThirdParty in the owner field, the PollForJobs action returns an error. When this API is called, CodePipeline returns temporary credentials for the S3 bucket used to store artifacts for the pipeline, if the action requires access to that S3 bucket for input or output artifacts. This API also returns any secret values defined for the action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PollForJobs(new PollForJobsRequest
    {
        XAmzTarget = XAmzTargetPollForJobs.CodePipeline20150709PollForJobs,
    });
}
catch (ApiException<PollForJobsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PollForJobsAsResult(new PollForJobsRequest
{
    XAmzTarget = XAmzTargetPollForJobs.CodePipeline20150709PollForJobs,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PollForJobsRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PollForJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PollForJobsError](src/AmazonCodepipeline/Errors/PollForJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PollForJobsError&gt;&gt; PollForJobsAsResult(PollForJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PollForThirdPartyJobs(PollForThirdPartyJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Determines whether there are any third party jobs for a job worker to act on. Used for partner actions only. When this API is called, CodePipeline returns temporary credentials for the S3 bucket used to store artifacts for the pipeline, if the action requires access to that S3 bucket for input or output artifacts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PollForThirdPartyJobs(new PollForThirdPartyJobsRequest
    {
        XAmzTarget = XAmzTargetPollForThirdPartyJobs.CodePipeline20150709PollForThirdPartyJobs,
    });
}
catch (ApiException<PollForThirdPartyJobsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PollForThirdPartyJobsAsResult(new PollForThirdPartyJobsRequest
{
    XAmzTarget = XAmzTargetPollForThirdPartyJobs.CodePipeline20150709PollForThirdPartyJobs,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PollForThirdPartyJobsRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PollForThirdPartyJobsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PollForThirdPartyJobsError](src/AmazonCodepipeline/Errors/PollForThirdPartyJobsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PollForThirdPartyJobsError&gt;&gt; PollForThirdPartyJobsAsResult(PollForThirdPartyJobsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutActionRevision(PutActionRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides information to CodePipeline about new revisions to a source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PutActionRevision(new PutActionRevisionRequest
    {
        XAmzTarget = XAmzTargetPutActionRevision.CodePipeline20150709PutActionRevision,
    });
}
catch (ApiException<PutActionRevisionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PutActionRevisionAsResult(new PutActionRevisionRequest
{
    XAmzTarget = XAmzTargetPutActionRevision.CodePipeline20150709PutActionRevision,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutActionRevisionRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PutActionRevisionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PutActionRevisionError](src/AmazonCodepipeline/Errors/PutActionRevisionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutActionRevisionError&gt;&gt; PutActionRevisionAsResult(PutActionRevisionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutApprovalResult(PutApprovalResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the response to a manual approval request to CodePipeline. Valid responses include Approved and Rejected.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PutApprovalResult(new PutApprovalResultRequest
    {
        XAmzTarget = XAmzTargetPutApprovalResult.CodePipeline20150709PutApprovalResult,
    });
}
catch (ApiException<PutApprovalResultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PutApprovalResultAsResult(new PutApprovalResultRequest
{
    XAmzTarget = XAmzTargetPutApprovalResult.CodePipeline20150709PutApprovalResult,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutApprovalResultRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PutApprovalResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PutApprovalResultError](src/AmazonCodepipeline/Errors/PutApprovalResultError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutApprovalResultError&gt;&gt; PutApprovalResultAsResult(PutApprovalResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutJobFailureResult(PutJobFailureResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Represents the failure of a job as returned to the pipeline by a job worker. Used for custom actions only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PutJobFailureResult(new PutJobFailureResultRequest
    {
        XAmzTarget = XAmzTargetPutJobFailureResult.CodePipeline20150709PutJobFailureResult,
    });
}
catch (ApiException<PutJobFailureResultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PutJobFailureResultAsResult(new PutJobFailureResultRequest
{
    XAmzTarget = XAmzTargetPutJobFailureResult.CodePipeline20150709PutJobFailureResult,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutJobFailureResultRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PutJobFailureResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PutJobFailureResultError](src/AmazonCodepipeline/Errors/PutJobFailureResultError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutJobFailureResultError&gt;&gt; PutJobFailureResultAsResult(PutJobFailureResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutJobSuccessResult(PutJobSuccessResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Represents the success of a job as returned to the pipeline by a job worker. Used for custom actions only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PutJobSuccessResult(new PutJobSuccessResultRequest
    {
        XAmzTarget = XAmzTargetPutJobSuccessResult.CodePipeline20150709PutJobSuccessResult,
    });
}
catch (ApiException<PutJobSuccessResultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PutJobSuccessResultAsResult(new PutJobSuccessResultRequest
{
    XAmzTarget = XAmzTargetPutJobSuccessResult.CodePipeline20150709PutJobSuccessResult,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutJobSuccessResultRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PutJobSuccessResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PutJobSuccessResultError](src/AmazonCodepipeline/Errors/PutJobSuccessResultError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutJobSuccessResultError&gt;&gt; PutJobSuccessResultAsResult(PutJobSuccessResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutThirdPartyJobFailureResult(PutThirdPartyJobFailureResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Represents the failure of a third party job as returned to the pipeline by a job worker. Used for partner actions only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PutThirdPartyJobFailureResult(new PutThirdPartyJobFailureResultRequest
    {
        XAmzTarget = XAmzTargetPutThirdPartyJobFailureResult.CodePipeline20150709PutThirdPartyJobFailureResult,
    });
}
catch (ApiException<PutThirdPartyJobFailureResultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PutThirdPartyJobFailureResultAsResult(new PutThirdPartyJobFailureResultRequest
{
    XAmzTarget = XAmzTargetPutThirdPartyJobFailureResult.CodePipeline20150709PutThirdPartyJobFailureResult,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutThirdPartyJobFailureResultRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PutThirdPartyJobFailureResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PutThirdPartyJobFailureResultError](src/AmazonCodepipeline/Errors/PutThirdPartyJobFailureResultError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutThirdPartyJobFailureResultError&gt;&gt; PutThirdPartyJobFailureResultAsResult(PutThirdPartyJobFailureResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutThirdPartyJobSuccessResult(PutThirdPartyJobSuccessResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Represents the success of a third party job as returned to the pipeline by a job worker. Used for partner actions only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PutThirdPartyJobSuccessResult(new PutThirdPartyJobSuccessResultRequest
    {
        XAmzTarget = XAmzTargetPutThirdPartyJobSuccessResult.CodePipeline20150709PutThirdPartyJobSuccessResult,
    });
}
catch (ApiException<PutThirdPartyJobSuccessResultError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PutThirdPartyJobSuccessResultAsResult(new PutThirdPartyJobSuccessResultRequest
{
    XAmzTarget = XAmzTargetPutThirdPartyJobSuccessResult.CodePipeline20150709PutThirdPartyJobSuccessResult,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutThirdPartyJobSuccessResultRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PutThirdPartyJobSuccessResultRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PutThirdPartyJobSuccessResultError](src/AmazonCodepipeline/Errors/PutThirdPartyJobSuccessResultError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutThirdPartyJobSuccessResultError&gt;&gt; PutThirdPartyJobSuccessResultAsResult(PutThirdPartyJobSuccessResultRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutWebhook(PutWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Defines a webhook and returns a unique webhook URL generated by CodePipeline. This URL can be supplied to third party source hosting providers to call every time there's a code change. When CodePipeline receives a POST request on this URL, the pipeline defined in the webhook is started as long as the POST request satisfied the authentication and filtering requirements supplied when defining the webhook. RegisterWebhookWithThirdParty and DeregisterWebhookWithThirdParty APIs can be used to automatically configure supported third parties to call the generated webhook URL. When creating CodePipeline webhooks, do not use your own credentials or reuse the same secret token across multiple webhooks. For optimal security, generate a unique secret token for each webhook you create. The secret token is an arbitrary string that you provide, which GitHub uses to compute and sign the webhook payloads sent to CodePipeline, for protecting the integrity and authenticity of the webhook payloads. Using your own credentials or reusing the same token across multiple webhooks can lead to security vulnerabilities. If a secret token was provided, it will be redacted in the response.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.PutWebhook(new PutWebhookRequest
    {
        XAmzTarget = XAmzTargetPutWebhook.CodePipeline20150709PutWebhook,
    });
}
catch (ApiException<PutWebhookError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.PutWebhookAsResult(new PutWebhookRequest
{
    XAmzTarget = XAmzTargetPutWebhook.CodePipeline20150709PutWebhook,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutWebhookRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/PutWebhookRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PutWebhookError](src/AmazonCodepipeline/Errors/PutWebhookError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PutWebhookError&gt;&gt; PutWebhookAsResult(PutWebhookRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RegisterWebhookWithThirdParty(RegisterWebhookWithThirdPartyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures a connection between the webhook that was created and the external tool with events to be detected.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.RegisterWebhookWithThirdParty(new RegisterWebhookWithThirdPartyRequest
    {
        XAmzTarget = XAmzTargetRegisterWebhookWithThirdParty.CodePipeline20150709RegisterWebhookWithThirdParty,
    });
}
catch (ApiException<RegisterWebhookWithThirdPartyError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.RegisterWebhookWithThirdPartyAsResult(new RegisterWebhookWithThirdPartyRequest
{
    XAmzTarget = XAmzTargetRegisterWebhookWithThirdParty.CodePipeline20150709RegisterWebhookWithThirdParty,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterWebhookWithThirdPartyRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/RegisterWebhookWithThirdPartyRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[RegisterWebhookWithThirdPartyError](src/AmazonCodepipeline/Errors/RegisterWebhookWithThirdPartyError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RegisterWebhookWithThirdPartyError&gt;&gt; RegisterWebhookWithThirdPartyAsResult(RegisterWebhookWithThirdPartyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RetryStageExecution(RetryStageExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can retry a stage that has failed without having to run a pipeline again from the beginning. You do this by either retrying the failed actions in a stage or by retrying all actions in the stage starting from the first action in the stage. When you retry the failed actions in a stage, all actions that are still in progress continue working, and failed actions are triggered again. When you retry a failed stage from the first action in the stage, the stage cannot have any actions in progress. Before a stage can be retried, it must either have all actions failed or some actions failed and some succeeded.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.RetryStageExecution(new RetryStageExecutionRequest
    {
        XAmzTarget = XAmzTargetRetryStageExecution.CodePipeline20150709RetryStageExecution,
    });
}
catch (ApiException<RetryStageExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.RetryStageExecutionAsResult(new RetryStageExecutionRequest
{
    XAmzTarget = XAmzTargetRetryStageExecution.CodePipeline20150709RetryStageExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetryStageExecutionRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/RetryStageExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[RetryStageExecutionError](src/AmazonCodepipeline/Errors/RetryStageExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RetryStageExecutionError&gt;&gt; RetryStageExecutionAsResult(RetryStageExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartPipelineExecution(StartPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the specified pipeline. Specifically, it begins processing the latest commit to the source location specified as part of the pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.StartPipelineExecution(new StartPipelineExecutionRequest
    {
        XAmzTarget = XAmzTargetStartPipelineExecution.CodePipeline20150709StartPipelineExecution,
    });
}
catch (ApiException<StartPipelineExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.StartPipelineExecutionAsResult(new StartPipelineExecutionRequest
{
    XAmzTarget = XAmzTargetStartPipelineExecution.CodePipeline20150709StartPipelineExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartPipelineExecutionRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/StartPipelineExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[StartPipelineExecutionError](src/AmazonCodepipeline/Errors/StartPipelineExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartPipelineExecutionError&gt;&gt; StartPipelineExecutionAsResult(StartPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopPipelineExecution(StopPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops the specified pipeline execution. You choose to either stop the pipeline execution by completing in-progress actions without starting subsequent actions, or by abandoning in-progress actions. While completing or abandoning in-progress actions, the pipeline execution is in a Stopping state. After all in-progress actions are completed or abandoned, the pipeline execution is in a Stopped state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.StopPipelineExecution(new StopPipelineExecutionRequest
    {
        XAmzTarget = XAmzTargetStopPipelineExecution.CodePipeline20150709StopPipelineExecution,
    });
}
catch (ApiException<StopPipelineExecutionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.StopPipelineExecutionAsResult(new StopPipelineExecutionRequest
{
    XAmzTarget = XAmzTargetStopPipelineExecution.CodePipeline20150709StopPipelineExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopPipelineExecutionRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/StopPipelineExecutionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[StopPipelineExecutionError](src/AmazonCodepipeline/Errors/StopPipelineExecutionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopPipelineExecutionError&gt;&gt; StopPipelineExecutionAsResult(StopPipelineExecutionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds to or modifies the tags of the given resource. Tags are metadata that can be used to manage a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.TagResource(new TagResourceRequest
    {
        XAmzTarget = XAmzTargetTagResource.CodePipeline20150709TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.TagResourceAsResult(new TagResourceRequest
{
    XAmzTarget = XAmzTargetTagResource.CodePipeline20150709TagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonCodepipeline/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes tags from an Amazon Web Services resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.UntagResource(new UntagResourceRequest
    {
        XAmzTarget = XAmzTargetUntagResource.CodePipeline20150709UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.UntagResourceAsResult(new UntagResourceRequest
{
    XAmzTarget = XAmzTargetUntagResource.CodePipeline20150709UntagResource,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonCodepipeline/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateActionType(UpdateActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an action type that was created with any supported integration model, where the action type is to be used by customers of the action type provider. Use a JSON file with the action definition and UpdateActionType to provide the full structure.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.UpdateActionType(new UpdateActionTypeRequest
    {
        XAmzTarget = XAmzTargetUpdateActionType.CodePipeline20150709UpdateActionType,
    });
}
catch (ApiException<UpdateActionTypeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.UpdateActionTypeAsResult(new UpdateActionTypeRequest
{
    XAmzTarget = XAmzTargetUpdateActionType.CodePipeline20150709UpdateActionType,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateActionTypeRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/UpdateActionTypeRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[UpdateActionTypeError](src/AmazonCodepipeline/Errors/UpdateActionTypeError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdateActionTypeError&gt;&gt; UpdateActionTypeAsResult(UpdateActionTypeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePipeline(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified pipeline with edits or changes to its structure. Use a JSON file with the pipeline structure and UpdatePipeline to provide the full structure of the pipeline. Updating the pipeline increases the version number of the pipeline by 1.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsCodepipeline.UpdatePipeline(new UpdatePipelineRequest
    {
        XAmzTarget = XAmzTargetUpdatePipeline.CodePipeline20150709UpdatePipeline,
    });
}
catch (ApiException<UpdatePipelineError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AwsCodepipeline.UpdatePipelineAsResult(new UpdatePipelineRequest
{
    XAmzTarget = XAmzTargetUpdatePipeline.CodePipeline20150709UpdatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePipelineRequest](src/AmazonCodepipeline/Requests/AwsCodepipeline/UpdatePipelineRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[UpdatePipelineError](src/AmazonCodepipeline/Errors/UpdatePipelineError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdatePipelineError&gt;&gt; UpdatePipelineAsResult(UpdatePipelineRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Executions

> Source: [Executions](src/AmazonCodepipeline/Api/Executions.cs)

<details>
<summary><code>Task GetPipelineExecution2(GetPipelineExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about an execution of a pipeline, including details about artifacts, the pipeline execution ID, and the name, version, and status of the pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Executions.GetPipelineExecution2(new GetPipelineExecution2Request
    {
        XAmzTarget = XAmzTargetGetPipelineExecution.CodePipeline20150709GetPipelineExecution,
    });
}
catch (ApiException<GetPipelineExecution2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Executions.GetPipelineExecution2AsResult(new GetPipelineExecution2Request
{
    XAmzTarget = XAmzTargetGetPipelineExecution.CodePipeline20150709GetPipelineExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipelineExecution2Request](src/AmazonCodepipeline/Requests/Executions/GetPipelineExecution2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[GetPipelineExecution2Error](src/AmazonCodepipeline/Errors/GetPipelineExecution2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPipelineExecution2Error&gt;&gt; GetPipelineExecution2AsResult(GetPipelineExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartPipelineExecution2(StartPipelineExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the specified pipeline. Specifically, it begins processing the latest commit to the source location specified as part of the pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Executions.StartPipelineExecution2(new StartPipelineExecution2Request
    {
        XAmzTarget = XAmzTargetStartPipelineExecution.CodePipeline20150709StartPipelineExecution,
    });
}
catch (ApiException<StartPipelineExecution2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Executions.StartPipelineExecution2AsResult(new StartPipelineExecution2Request
{
    XAmzTarget = XAmzTargetStartPipelineExecution.CodePipeline20150709StartPipelineExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartPipelineExecution2Request](src/AmazonCodepipeline/Requests/Executions/StartPipelineExecution2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[StartPipelineExecution2Error](src/AmazonCodepipeline/Errors/StartPipelineExecution2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartPipelineExecution2Error&gt;&gt; StartPipelineExecution2AsResult(StartPipelineExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCodepipeline/Api/Operations.cs)

<details>
<summary><code>Task AcknowledgeJob2(AcknowledgeJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specified job and whether that job has been received by the job worker. Used for custom actions only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AcknowledgeJob2(new AcknowledgeJob2Request
    {
        XAmzTarget = XAmzTarget.CodePipeline20150709AcknowledgeJob,
    });
}
catch (ApiException<AcknowledgeJob2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AcknowledgeJob2AsResult(new AcknowledgeJob2Request
{
    XAmzTarget = XAmzTarget.CodePipeline20150709AcknowledgeJob,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcknowledgeJob2Request](src/AmazonCodepipeline/Requests/Operations/AcknowledgeJob2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[AcknowledgeJob2Error](src/AmazonCodepipeline/Errors/AcknowledgeJob2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AcknowledgeJob2Error&gt;&gt; AcknowledgeJob2AsResult(AcknowledgeJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AcknowledgeThirdPartyJob2(AcknowledgeThirdPartyJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Confirms a job worker has received the specified job. Used for partner actions only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AcknowledgeThirdPartyJob2(new AcknowledgeThirdPartyJob2Request
    {
        XAmzTarget = XAmzTargetAcknowledgeThirdPartyJob.CodePipeline20150709AcknowledgeThirdPartyJob,
    });
}
catch (ApiException<AcknowledgeThirdPartyJob2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AcknowledgeThirdPartyJob2AsResult(new AcknowledgeThirdPartyJob2Request
{
    XAmzTarget = XAmzTargetAcknowledgeThirdPartyJob.CodePipeline20150709AcknowledgeThirdPartyJob,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AcknowledgeThirdPartyJob2Request](src/AmazonCodepipeline/Requests/Operations/AcknowledgeThirdPartyJob2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[AcknowledgeThirdPartyJob2Error](src/AmazonCodepipeline/Errors/AcknowledgeThirdPartyJob2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AcknowledgeThirdPartyJob2Error&gt;&gt; AcknowledgeThirdPartyJob2AsResult(AcknowledgeThirdPartyJob2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDeployActionExecutionTargets(ListDeployActionExecutionTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the targets for the deploy action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListDeployActionExecutionTargets(new ListDeployActionExecutionTargetsRequest
    {
        XAmzTarget = XAmzTargetListDeployActionExecutionTargets.CodePipeline20150709ListDeployActionExecutionTargets,
    });
}
catch (ApiException<ListDeployActionExecutionTargetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListDeployActionExecutionTargetsAsResult(
    new ListDeployActionExecutionTargetsRequest
    {
        XAmzTarget = XAmzTargetListDeployActionExecutionTargets.CodePipeline20150709ListDeployActionExecutionTargets,
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDeployActionExecutionTargetsRequest](src/AmazonCodepipeline/Requests/Operations/ListDeployActionExecutionTargetsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListDeployActionExecutionTargetsError](src/AmazonCodepipeline/Errors/ListDeployActionExecutionTargetsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListDeployActionExecutionTargetsError&gt;&gt; ListDeployActionExecutionTargetsAsResult(ListDeployActionExecutionTargetsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRuleExecutions(ListRuleExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the rule executions that have occurred in a pipeline configured for conditions with rules.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListRuleExecutions(new ListRuleExecutionsRequest
    {
        XAmzTarget = XAmzTargetListRuleExecutions.CodePipeline20150709ListRuleExecutions,
    });
}
catch (ApiException<ListRuleExecutionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListRuleExecutionsAsResult(new ListRuleExecutionsRequest
{
    XAmzTarget = XAmzTargetListRuleExecutions.CodePipeline20150709ListRuleExecutions,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRuleExecutionsRequest](src/AmazonCodepipeline/Requests/Operations/ListRuleExecutionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListRuleExecutionsError](src/AmazonCodepipeline/Errors/ListRuleExecutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListRuleExecutionsError&gt;&gt; ListRuleExecutionsAsResult(ListRuleExecutionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRuleTypes(ListRuleTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the rules for the condition. For more information about conditions, see Stage conditions and How do stage conditions work?.For more information about rules, see the CodePipeline rule reference.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListRuleTypes(new ListRuleTypesRequest
    {
        XAmzTarget = XAmzTargetListRuleTypes.CodePipeline20150709ListRuleTypes,
    });
}
catch (ApiException<ListRuleTypesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListRuleTypesAsResult(new ListRuleTypesRequest
{
    XAmzTarget = XAmzTargetListRuleTypes.CodePipeline20150709ListRuleTypes,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRuleTypesRequest](src/AmazonCodepipeline/Requests/Operations/ListRuleTypesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListRuleTypesError](src/AmazonCodepipeline/Errors/ListRuleTypesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListRuleTypesError&gt;&gt; ListRuleTypesAsResult(ListRuleTypesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task OverrideStageCondition(OverrideStageConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Used to override a stage condition. For more information about conditions, see Stage conditions and How do stage conditions work?.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.OverrideStageCondition(new OverrideStageConditionRequest
    {
        XAmzTarget = XAmzTargetOverrideStageCondition.CodePipeline20150709OverrideStageCondition,
    });
}
catch (ApiException<OverrideStageConditionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.OverrideStageConditionAsResult(new OverrideStageConditionRequest
{
    XAmzTarget = XAmzTargetOverrideStageCondition.CodePipeline20150709OverrideStageCondition,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[OverrideStageConditionRequest](src/AmazonCodepipeline/Requests/Operations/OverrideStageConditionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[OverrideStageConditionError](src/AmazonCodepipeline/Errors/OverrideStageConditionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, OverrideStageConditionError&gt;&gt; OverrideStageConditionAsResult(OverrideStageConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PollForJobs2(PollForJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about any jobs for CodePipeline to act on. PollForJobs is valid only for action types with "Custom" in the owner field. If the action type contains AWS or ThirdParty in the owner field, the PollForJobs action returns an error. When this API is called, CodePipeline returns temporary credentials for the S3 bucket used to store artifacts for the pipeline, if the action requires access to that S3 bucket for input or output artifacts. This API also returns any secret values defined for the action.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PollForJobs2(new PollForJobs2Request
    {
        XAmzTarget = XAmzTargetPollForJobs.CodePipeline20150709PollForJobs,
    });
}
catch (ApiException<PollForJobs2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PollForJobs2AsResult(new PollForJobs2Request
{
    XAmzTarget = XAmzTargetPollForJobs.CodePipeline20150709PollForJobs,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PollForJobs2Request](src/AmazonCodepipeline/Requests/Operations/PollForJobs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PollForJobs2Error](src/AmazonCodepipeline/Errors/PollForJobs2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PollForJobs2Error&gt;&gt; PollForJobs2AsResult(PollForJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PollForThirdPartyJobs2(PollForThirdPartyJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Determines whether there are any third party jobs for a job worker to act on. Used for partner actions only. When this API is called, CodePipeline returns temporary credentials for the S3 bucket used to store artifacts for the pipeline, if the action requires access to that S3 bucket for input or output artifacts.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PollForThirdPartyJobs2(new PollForThirdPartyJobs2Request
    {
        XAmzTarget = XAmzTargetPollForThirdPartyJobs.CodePipeline20150709PollForThirdPartyJobs,
    });
}
catch (ApiException<PollForThirdPartyJobs2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PollForThirdPartyJobs2AsResult(new PollForThirdPartyJobs2Request
{
    XAmzTarget = XAmzTargetPollForThirdPartyJobs.CodePipeline20150709PollForThirdPartyJobs,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PollForThirdPartyJobs2Request](src/AmazonCodepipeline/Requests/Operations/PollForThirdPartyJobs2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[PollForThirdPartyJobs2Error](src/AmazonCodepipeline/Errors/PollForThirdPartyJobs2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PollForThirdPartyJobs2Error&gt;&gt; PollForThirdPartyJobs2AsResult(PollForThirdPartyJobs2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RetryStageExecution2(RetryStageExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can retry a stage that has failed without having to run a pipeline again from the beginning. You do this by either retrying the failed actions in a stage or by retrying all actions in the stage starting from the first action in the stage. When you retry the failed actions in a stage, all actions that are still in progress continue working, and failed actions are triggered again. When you retry a failed stage from the first action in the stage, the stage cannot have any actions in progress. Before a stage can be retried, it must either have all actions failed or some actions failed and some succeeded.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RetryStageExecution2(new RetryStageExecution2Request
    {
        XAmzTarget = XAmzTargetRetryStageExecution.CodePipeline20150709RetryStageExecution,
    });
}
catch (ApiException<RetryStageExecution2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RetryStageExecution2AsResult(new RetryStageExecution2Request
{
    XAmzTarget = XAmzTargetRetryStageExecution.CodePipeline20150709RetryStageExecution,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RetryStageExecution2Request](src/AmazonCodepipeline/Requests/Operations/RetryStageExecution2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[RetryStageExecution2Error](src/AmazonCodepipeline/Errors/RetryStageExecution2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RetryStageExecution2Error&gt;&gt; RetryStageExecution2AsResult(RetryStageExecution2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RollbackStage(RollbackStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Rolls back a stage execution.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RollbackStage(new RollbackStageRequest
    {
        XAmzTarget = XAmzTargetRollbackStage.CodePipeline20150709RollbackStage,
    });
}
catch (ApiException<RollbackStageError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RollbackStageAsResult(new RollbackStageRequest
{
    XAmzTarget = XAmzTargetRollbackStage.CodePipeline20150709RollbackStage,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RollbackStageRequest](src/AmazonCodepipeline/Requests/Operations/RollbackStageRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[RollbackStageError](src/AmazonCodepipeline/Errors/RollbackStageError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RollbackStageError&gt;&gt; RollbackStageAsResult(RollbackStageRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Pipelines

> Source: [Pipelines](src/AmazonCodepipeline/Api/Pipelines.cs)

<details>
<summary><code>Task CreatePipeline2(CreatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a pipeline. In the pipeline structure, you must include either artifactStore or artifactStores in your pipeline, but you cannot use both. If you create a cross-region action in your pipeline, you must use artifactStores.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.CreatePipeline2(new CreatePipeline2Request
    {
        XAmzTarget = XAmzTargetCreatePipeline.CodePipeline20150709CreatePipeline,
    });
}
catch (ApiException<CreatePipeline2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.CreatePipeline2AsResult(new CreatePipeline2Request
{
    XAmzTarget = XAmzTargetCreatePipeline.CodePipeline20150709CreatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePipeline2Request](src/AmazonCodepipeline/Requests/Pipelines/CreatePipeline2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[CreatePipeline2Error](src/AmazonCodepipeline/Errors/CreatePipeline2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreatePipeline2Error&gt;&gt; CreatePipeline2AsResult(CreatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePipeline2(DeletePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified pipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.DeletePipeline2(new DeletePipeline2Request
    {
        XAmzTarget = XAmzTargetDeletePipeline.CodePipeline20150709DeletePipeline,
    });
}
catch (ApiException<DeletePipeline2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.DeletePipeline2AsResult(new DeletePipeline2Request
{
    XAmzTarget = XAmzTargetDeletePipeline.CodePipeline20150709DeletePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePipeline2Request](src/AmazonCodepipeline/Requests/Pipelines/DeletePipeline2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[DeletePipeline2Error](src/AmazonCodepipeline/Errors/DeletePipeline2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeletePipeline2Error&gt;&gt; DeletePipeline2AsResult(DeletePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task GetPipeline2(GetPipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the metadata, structure, stages, and actions of a pipeline. Can be used to return the entire structure of a pipeline in JSON format, which can then be modified and used to update the pipeline structure with UpdatePipeline.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.GetPipeline2(new GetPipeline2Request
    {
        XAmzTarget = XAmzTargetGetPipeline.CodePipeline20150709GetPipeline,
    });
}
catch (ApiException<GetPipeline2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.GetPipeline2AsResult(new GetPipeline2Request
{
    XAmzTarget = XAmzTargetGetPipeline.CodePipeline20150709GetPipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetPipeline2Request](src/AmazonCodepipeline/Requests/Pipelines/GetPipeline2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[GetPipeline2Error](src/AmazonCodepipeline/Errors/GetPipeline2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, GetPipeline2Error&gt;&gt; GetPipeline2AsResult(GetPipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPipelines2(ListPipelines2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets a summary of all of the pipelines associated with your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.ListPipelines2(new ListPipelines2Request
    {
        XAmzTarget = XAmzTargetListPipelines.CodePipeline20150709ListPipelines,
    });
}
catch (ApiException<ListPipelines2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.ListPipelines2AsResult(new ListPipelines2Request
{
    XAmzTarget = XAmzTargetListPipelines.CodePipeline20150709ListPipelines,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPipelines2Request](src/AmazonCodepipeline/Requests/Pipelines/ListPipelines2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[ListPipelines2Error](src/AmazonCodepipeline/Errors/ListPipelines2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListPipelines2Error&gt;&gt; ListPipelines2AsResult(ListPipelines2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdatePipeline2(UpdatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a specified pipeline with edits or changes to its structure. Use a JSON file with the pipeline structure and UpdatePipeline to provide the full structure of the pipeline. Updating the pipeline increases the version number of the pipeline by 1.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Pipelines.UpdatePipeline2(new UpdatePipeline2Request
    {
        XAmzTarget = XAmzTargetUpdatePipeline.CodePipeline20150709UpdatePipeline,
    });
}
catch (ApiException<UpdatePipeline2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Pipelines.UpdatePipeline2AsResult(new UpdatePipeline2Request
{
    XAmzTarget = XAmzTargetUpdatePipeline.CodePipeline20150709UpdatePipeline,
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdatePipeline2Request](src/AmazonCodepipeline/Requests/Pipelines/UpdatePipeline2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCodepipeline/Core/Exceptions/ApiException.cs)&lt;[UpdatePipeline2Error](src/AmazonCodepipeline/Errors/UpdatePipeline2Error.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, UpdatePipeline2Error&gt;&gt; UpdatePipeline2AsResult(UpdatePipeline2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>


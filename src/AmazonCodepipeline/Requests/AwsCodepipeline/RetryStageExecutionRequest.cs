using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the RetryStageExecution operation.
/// </summary>
public sealed record RetryStageExecutionRequest
{
    public required XAmzTargetRetryStageExecution XAmzTarget { get; init; }
}

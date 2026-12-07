using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the RetryStageExecution2 operation.
/// </summary>
public sealed record RetryStageExecution2Request
{
    public required XAmzTargetRetryStageExecution XAmzTarget { get; init; }
}

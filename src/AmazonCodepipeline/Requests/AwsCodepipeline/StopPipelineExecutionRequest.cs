using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the StopPipelineExecution operation.
/// </summary>
public sealed record StopPipelineExecutionRequest
{
    public required XAmzTargetStopPipelineExecution XAmzTarget { get; init; }
}

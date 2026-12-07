using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the StartPipelineExecution operation.
/// </summary>
public sealed record StartPipelineExecutionRequest
{
    public required XAmzTargetStartPipelineExecution XAmzTarget { get; init; }
}

using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the GetPipelineExecution operation.
/// </summary>
public sealed record GetPipelineExecutionRequest
{
    public required XAmzTargetGetPipelineExecution XAmzTarget { get; init; }
}

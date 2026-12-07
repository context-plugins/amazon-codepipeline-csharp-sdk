using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Executions;

/// <summary>
/// The inputs of the GetPipelineExecution2 operation.
/// </summary>
public sealed record GetPipelineExecution2Request
{
    public required XAmzTargetGetPipelineExecution XAmzTarget { get; init; }
}

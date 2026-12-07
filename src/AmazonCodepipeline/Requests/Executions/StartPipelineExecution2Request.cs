using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Executions;

/// <summary>
/// The inputs of the StartPipelineExecution2 operation.
/// </summary>
public sealed record StartPipelineExecution2Request
{
    public required XAmzTargetStartPipelineExecution XAmzTarget { get; init; }
}

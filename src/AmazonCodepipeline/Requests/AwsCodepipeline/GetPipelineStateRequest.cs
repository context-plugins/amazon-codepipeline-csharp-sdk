using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the GetPipelineState operation.
/// </summary>
public sealed record GetPipelineStateRequest
{
    public required XAmzTargetGetPipelineState XAmzTarget { get; init; }
}

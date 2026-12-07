using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the GetPipeline operation.
/// </summary>
public sealed record GetPipelineRequest
{
    public required XAmzTargetGetPipeline XAmzTarget { get; init; }
}

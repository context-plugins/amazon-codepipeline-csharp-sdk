using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the UpdatePipeline operation.
/// </summary>
public sealed record UpdatePipelineRequest
{
    public required XAmzTargetUpdatePipeline XAmzTarget { get; init; }
}

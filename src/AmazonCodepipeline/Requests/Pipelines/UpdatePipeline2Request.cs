using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the UpdatePipeline2 operation.
/// </summary>
public sealed record UpdatePipeline2Request
{
    public required XAmzTargetUpdatePipeline XAmzTarget { get; init; }
}

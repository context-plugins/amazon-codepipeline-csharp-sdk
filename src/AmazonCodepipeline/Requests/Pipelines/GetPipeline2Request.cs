using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the GetPipeline2 operation.
/// </summary>
public sealed record GetPipeline2Request
{
    public required XAmzTargetGetPipeline XAmzTarget { get; init; }
}

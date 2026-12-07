using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the DeletePipeline2 operation.
/// </summary>
public sealed record DeletePipeline2Request
{
    public required XAmzTargetDeletePipeline XAmzTarget { get; init; }
}

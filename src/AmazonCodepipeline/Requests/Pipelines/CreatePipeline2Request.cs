using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the CreatePipeline2 operation.
/// </summary>
public sealed record CreatePipeline2Request
{
    public required XAmzTargetCreatePipeline XAmzTarget { get; init; }
}

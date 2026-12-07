using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Pipelines;

/// <summary>
/// The inputs of the ListPipelines2 operation.
/// </summary>
public sealed record ListPipelines2Request
{
    public required XAmzTargetListPipelines XAmzTarget { get; init; }
}

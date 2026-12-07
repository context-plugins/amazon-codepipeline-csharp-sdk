using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PutActionRevision operation.
/// </summary>
public sealed record PutActionRevisionRequest
{
    public required XAmzTargetPutActionRevision XAmzTarget { get; init; }
}

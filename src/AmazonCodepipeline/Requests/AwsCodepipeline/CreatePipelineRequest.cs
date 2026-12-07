using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the CreatePipeline operation.
/// </summary>
public sealed record CreatePipelineRequest
{
    public required XAmzTargetCreatePipeline XAmzTarget { get; init; }
}

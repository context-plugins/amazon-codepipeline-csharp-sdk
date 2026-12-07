using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the EnableStageTransition operation.
/// </summary>
public sealed record EnableStageTransitionRequest
{
    public required XAmzTargetEnableStageTransition XAmzTarget { get; init; }
}

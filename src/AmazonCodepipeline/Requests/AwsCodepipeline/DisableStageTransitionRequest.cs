using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the DisableStageTransition operation.
/// </summary>
public sealed record DisableStageTransitionRequest
{
    public required XAmzTargetDisableStageTransition XAmzTarget { get; init; }
}

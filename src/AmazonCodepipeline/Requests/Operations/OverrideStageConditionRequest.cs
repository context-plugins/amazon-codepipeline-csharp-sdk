using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the OverrideStageCondition operation.
/// </summary>
public sealed record OverrideStageConditionRequest
{
    public required XAmzTargetOverrideStageCondition XAmzTarget { get; init; }
}

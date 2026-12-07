using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the UpdateActionType operation.
/// </summary>
public sealed record UpdateActionTypeRequest
{
    public required XAmzTargetUpdateActionType XAmzTarget { get; init; }
}

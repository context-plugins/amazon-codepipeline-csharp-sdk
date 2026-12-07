using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the GetActionType operation.
/// </summary>
public sealed record GetActionTypeRequest
{
    public required XAmzTargetGetActionType XAmzTarget { get; init; }
}

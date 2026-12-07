using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the DeleteCustomActionType operation.
/// </summary>
public sealed record DeleteCustomActionTypeRequest
{
    public required XAmzTargetDeleteCustomActionType XAmzTarget { get; init; }
}

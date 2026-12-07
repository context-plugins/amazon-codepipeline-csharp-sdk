using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the CreateCustomActionType operation.
/// </summary>
public sealed record CreateCustomActionTypeRequest
{
    public required XAmzTargetCreateCustomActionType XAmzTarget { get; init; }
}

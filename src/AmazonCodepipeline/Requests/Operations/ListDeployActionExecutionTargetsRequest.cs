using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the ListDeployActionExecutionTargets operation.
/// </summary>
public sealed record ListDeployActionExecutionTargetsRequest
{
    public required XAmzTargetListDeployActionExecutionTargets XAmzTarget { get; init; }
}

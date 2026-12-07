using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the RollbackStage operation.
/// </summary>
public sealed record RollbackStageRequest
{
    public required XAmzTargetRollbackStage XAmzTarget { get; init; }
}

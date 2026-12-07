using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the ListRuleExecutions operation.
/// </summary>
public sealed record ListRuleExecutionsRequest
{
    public required XAmzTargetListRuleExecutions XAmzTarget { get; init; }
}

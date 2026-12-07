using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the ListRuleTypes operation.
/// </summary>
public sealed record ListRuleTypesRequest
{
    public required XAmzTargetListRuleTypes XAmzTarget { get; init; }
}

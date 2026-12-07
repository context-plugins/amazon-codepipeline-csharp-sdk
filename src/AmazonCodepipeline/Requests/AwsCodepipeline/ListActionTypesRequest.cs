using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the ListActionTypes operation.
/// </summary>
public sealed record ListActionTypesRequest
{
    public required XAmzTargetListActionTypes XAmzTarget { get; init; }
}

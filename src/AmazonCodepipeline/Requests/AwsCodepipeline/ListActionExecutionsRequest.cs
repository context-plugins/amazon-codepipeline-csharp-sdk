using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the ListActionExecutions operation.
/// </summary>
public sealed record ListActionExecutionsRequest
{
    public required XAmzTargetListActionExecutions XAmzTarget { get; init; }
}

using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the ListWebhooks operation.
/// </summary>
public sealed record ListWebhooksRequest
{
    public required XAmzTargetListWebhooks XAmzTarget { get; init; }
}

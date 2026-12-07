using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PutWebhook operation.
/// </summary>
public sealed record PutWebhookRequest
{
    public required XAmzTargetPutWebhook XAmzTarget { get; init; }
}

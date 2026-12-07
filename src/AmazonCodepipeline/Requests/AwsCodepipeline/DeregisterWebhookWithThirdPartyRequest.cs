using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the DeregisterWebhookWithThirdParty operation.
/// </summary>
public sealed record DeregisterWebhookWithThirdPartyRequest
{
    public required XAmzTargetDeregisterWebhookWithThirdParty XAmzTarget { get; init; }
}

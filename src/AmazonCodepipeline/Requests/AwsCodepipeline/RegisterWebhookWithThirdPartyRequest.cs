using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the RegisterWebhookWithThirdParty operation.
/// </summary>
public sealed record RegisterWebhookWithThirdPartyRequest
{
    public required XAmzTargetRegisterWebhookWithThirdParty XAmzTarget { get; init; }
}

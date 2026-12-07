using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the AcknowledgeThirdPartyJob operation.
/// </summary>
public sealed record AcknowledgeThirdPartyJobRequest
{
    public required XAmzTargetAcknowledgeThirdPartyJob XAmzTarget { get; init; }
}

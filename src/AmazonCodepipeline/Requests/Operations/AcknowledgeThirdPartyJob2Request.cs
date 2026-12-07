using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the AcknowledgeThirdPartyJob2 operation.
/// </summary>
public sealed record AcknowledgeThirdPartyJob2Request
{
    public required XAmzTargetAcknowledgeThirdPartyJob XAmzTarget { get; init; }
}

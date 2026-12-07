using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the GetThirdPartyJobDetails operation.
/// </summary>
public sealed record GetThirdPartyJobDetailsRequest
{
    public required XAmzTargetGetThirdPartyJobDetails XAmzTarget { get; init; }
}

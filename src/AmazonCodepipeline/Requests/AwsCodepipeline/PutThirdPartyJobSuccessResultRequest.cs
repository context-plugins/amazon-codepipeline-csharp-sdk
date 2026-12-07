using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PutThirdPartyJobSuccessResult operation.
/// </summary>
public sealed record PutThirdPartyJobSuccessResultRequest
{
    public required XAmzTargetPutThirdPartyJobSuccessResult XAmzTarget { get; init; }
}

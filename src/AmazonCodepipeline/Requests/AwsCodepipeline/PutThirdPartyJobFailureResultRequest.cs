using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PutThirdPartyJobFailureResult operation.
/// </summary>
public sealed record PutThirdPartyJobFailureResultRequest
{
    public required XAmzTargetPutThirdPartyJobFailureResult XAmzTarget { get; init; }
}

using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the PollForThirdPartyJobs2 operation.
/// </summary>
public sealed record PollForThirdPartyJobs2Request
{
    public required XAmzTargetPollForThirdPartyJobs XAmzTarget { get; init; }
}

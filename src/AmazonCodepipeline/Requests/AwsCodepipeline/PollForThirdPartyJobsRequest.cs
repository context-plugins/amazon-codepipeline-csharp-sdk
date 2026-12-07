using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PollForThirdPartyJobs operation.
/// </summary>
public sealed record PollForThirdPartyJobsRequest
{
    public required XAmzTargetPollForThirdPartyJobs XAmzTarget { get; init; }
}

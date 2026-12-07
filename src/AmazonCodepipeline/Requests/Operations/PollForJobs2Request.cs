using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the PollForJobs2 operation.
/// </summary>
public sealed record PollForJobs2Request
{
    public required XAmzTargetPollForJobs XAmzTarget { get; init; }
}

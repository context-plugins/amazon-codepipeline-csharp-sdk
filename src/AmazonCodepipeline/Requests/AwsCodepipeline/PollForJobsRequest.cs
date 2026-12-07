using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PollForJobs operation.
/// </summary>
public sealed record PollForJobsRequest
{
    public required XAmzTargetPollForJobs XAmzTarget { get; init; }
}

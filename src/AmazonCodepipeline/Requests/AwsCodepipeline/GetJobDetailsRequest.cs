using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the GetJobDetails operation.
/// </summary>
public sealed record GetJobDetailsRequest
{
    public required XAmzTargetGetJobDetails XAmzTarget { get; init; }
}

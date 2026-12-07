using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the AcknowledgeJob operation.
/// </summary>
public sealed record AcknowledgeJobRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}

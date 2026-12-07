using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.Operations;

/// <summary>
/// The inputs of the AcknowledgeJob2 operation.
/// </summary>
public sealed record AcknowledgeJob2Request
{
    public required XAmzTarget XAmzTarget { get; init; }
}

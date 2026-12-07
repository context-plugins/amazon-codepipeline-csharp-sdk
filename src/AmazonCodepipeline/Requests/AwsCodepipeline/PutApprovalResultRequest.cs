using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PutApprovalResult operation.
/// </summary>
public sealed record PutApprovalResultRequest
{
    public required XAmzTargetPutApprovalResult XAmzTarget { get; init; }
}

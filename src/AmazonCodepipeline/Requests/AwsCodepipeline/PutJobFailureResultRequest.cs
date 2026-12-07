using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PutJobFailureResult operation.
/// </summary>
public sealed record PutJobFailureResultRequest
{
    public required XAmzTargetPutJobFailureResult XAmzTarget { get; init; }
}

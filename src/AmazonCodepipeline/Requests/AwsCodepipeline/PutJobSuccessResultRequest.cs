using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the PutJobSuccessResult operation.
/// </summary>
public sealed record PutJobSuccessResultRequest
{
    public required XAmzTargetPutJobSuccessResult XAmzTarget { get; init; }
}

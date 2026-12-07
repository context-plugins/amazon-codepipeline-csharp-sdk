using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Requests.AwsCodepipeline;

/// <summary>
/// The inputs of the ListPipelineExecutions operation.
/// </summary>
public sealed record ListPipelineExecutionsRequest
{
    public required XAmzTargetListPipelineExecutions XAmzTarget { get; init; }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record GetPipelineExecutionInput
{
    /// <summary>
    /// The name of the pipeline about which you want to get execution details.
    /// </summary>
    [JsonPropertyName("pipelineName")]
    public required string PipelineName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the pipeline execution about which you want to get execution details.
    /// </summary>
    [JsonPropertyName("pipelineExecutionId")]
    public required string PipelineExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

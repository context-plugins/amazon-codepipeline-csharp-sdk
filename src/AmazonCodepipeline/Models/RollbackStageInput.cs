using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record RollbackStageInput
{
    /// <summary>
    /// The name of the pipeline for which the stage will be rolled back.
    /// </summary>
    [JsonPropertyName("pipelineName")]
    public required string PipelineName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the stage in the pipeline to be rolled back.
    /// </summary>
    [JsonPropertyName("stageName")]
    public required string StageName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The pipeline execution ID for the stage to be rolled back to.
    /// </summary>
    [JsonPropertyName("targetPipelineExecutionId")]
    public required string TargetPipelineExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

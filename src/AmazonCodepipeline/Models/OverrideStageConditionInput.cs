using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record OverrideStageConditionInput
{
    /// <summary>
    /// The name of the pipeline with the stage that will override the condition.
    /// </summary>
    [JsonPropertyName("pipelineName")]
    public required string PipelineName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the stage for the override.
    /// </summary>
    [JsonPropertyName("stageName")]
    public required string StageName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the pipeline execution for the override.
    /// </summary>
    [JsonPropertyName("pipelineExecutionId")]
    public required string PipelineExecutionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of condition to override for the stage, such as entry conditions, failure conditions, or success conditions.
    /// </summary>
    [JsonPropertyName("conditionType")]
    public required ConditionType ConditionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record ActionExecutionDetail
{
    /// <summary>
    /// The pipeline execution ID for the action execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineExecutionId")]
    public string? PipelineExecutionId { get; init; }

    /// <summary>
    /// The action execution ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionExecutionId")]
    public string? ActionExecutionId { get; init; }

    /// <summary>
    /// The version of the pipeline where the action was run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineVersion")]
    public int? PipelineVersion { get; init; }

    /// <summary>
    /// The name of the stage that contains the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stageName")]
    public string? StageName { get; init; }

    /// <summary>
    /// The name of the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionName")]
    public string? ActionName { get; init; }

    /// <summary>
    /// The start time of the action execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The last update time of the action execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdateTime")]
    public DateTimeOffset? LastUpdateTime { get; init; }

    /// <summary>
    /// The ARN of the user who changed the pipeline execution details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updatedBy")]
    public string? UpdatedBy { get; init; }

    /// <summary>
    /// The status of the action execution. Status categories are InProgress, Succeeded, and Failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusActionExecutionDetail? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("input")]
    public ActionExecutionInput? Input { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("output")]
    public ActionExecutionOutput? Output { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record PipelineExecutionSummary
{
    /// <summary>
    /// The ID of the pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineExecutionId")]
    public string? PipelineExecutionId { get; init; }

    /// <summary>
    /// The status of the pipeline execution. InProgress: The pipeline execution is currently running. Stopped: The pipeline execution was manually stopped. For more information, see Stopped Executions. Stopping: The pipeline execution received a request to be manually stopped. Depending on the selected stop mode, the execution is either completing or abandoning in-progress actions. For more information, see Stopped Executions. Succeeded: The pipeline execution was completed successfully. Superseded: While this pipeline execution was waiting for the next stage to be completed, a newer pipeline executi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusPipelineExecutionSummary? Status { get; init; }

    /// <summary>
    /// Status summary for the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusSummary")]
    public string? StatusSummary { get; init; }

    /// <summary>
    /// The date and time when the pipeline execution began, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The date and time of the last change to the pipeline execution, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdateTime")]
    public DateTimeOffset? LastUpdateTime { get; init; }

    /// <summary>
    /// A list of the source artifact revisions that initiated a pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceRevisions")]
    public IReadOnlyList<SourceRevision>? SourceRevisions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger")]
    public ExecutionTrigger? Trigger { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stopTrigger")]
    public StopExecutionTrigger? StopTrigger { get; init; }

    /// <summary>
    /// The method that the pipeline will use to handle multiple executions. The default mode is SUPERSEDED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionMode")]
    public ExecutionMode? ExecutionMode { get; init; }

    /// <summary>
    /// Type of the pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionType")]
    public ExecutionTypePipelineExecutionSummary? ExecutionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollbackMetadata")]
    public PipelineRollbackMetadata? RollbackMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipelineExecutionSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineExecutionId.ValueEquals(other.PipelineExecutionId)
            && Status.ValueEquals(other.Status)
            && StatusSummary.ValueEquals(other.StatusSummary)
            && StartTime.ValueEquals(other.StartTime)
            && LastUpdateTime.ValueEquals(other.LastUpdateTime)
            && SourceRevisions.ValueEquals(other.SourceRevisions)
            && Trigger.ValueEquals(other.Trigger)
            && StopTrigger.ValueEquals(other.StopTrigger)
            && ExecutionMode.ValueEquals(other.ExecutionMode)
            && ExecutionType.ValueEquals(other.ExecutionType)
            && RollbackMetadata.ValueEquals(other.RollbackMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineExecutionId);
        hash.AddValue(Status);
        hash.AddValue(StatusSummary);
        hash.AddValue(StartTime);
        hash.AddValue(LastUpdateTime);
        hash.AddValue(SourceRevisions);
        hash.AddValue(Trigger);
        hash.AddValue(StopTrigger);
        hash.AddValue(ExecutionMode);
        hash.AddValue(ExecutionType);
        hash.AddValue(RollbackMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

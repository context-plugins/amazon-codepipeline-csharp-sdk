using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record PipelineExecution
{
    /// <summary>
    /// The name of the pipeline with the specified pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineName")]
    public string? PipelineName { get; init; }

    /// <summary>
    /// The version number of the pipeline with the specified pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineVersion")]
    public int? PipelineVersion { get; init; }

    /// <summary>
    /// The ID of the pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineExecutionId")]
    public string? PipelineExecutionId { get; init; }

    /// <summary>
    /// The status of the pipeline execution. Cancelled: The pipeline’s definition was updated before the pipeline execution could be completed. InProgress: The pipeline execution is currently running. Stopped: The pipeline execution was manually stopped. For more information, see Stopped Executions. Stopping: The pipeline execution received a request to be manually stopped. Depending on the selected stop mode, the execution is either completing or abandoning in-progress actions. For more information, see Stopped Executions. Succeeded: The pipeline execution was completed successfully. Superseded: Whi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusPipelineExecution? Status { get; init; }

    /// <summary>
    /// A summary that contains a description of the pipeline execution status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusSummary")]
    public string? StatusSummary { get; init; }

    /// <summary>
    /// A list of ArtifactRevision objects included in a pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artifactRevisions")]
    public IReadOnlyList<ArtifactRevision>? ArtifactRevisions { get; init; }

    /// <summary>
    /// A list of pipeline variables used for the pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variables")]
    public IReadOnlyList<ResolvedPipelineVariable>? Variables { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger")]
    public ExecutionTrigger? Trigger { get; init; }

    /// <summary>
    /// The method that the pipeline will use to handle multiple executions. The default mode is SUPERSEDED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionMode")]
    public ExecutionMode? ExecutionMode { get; init; }

    /// <summary>
    /// The type of the pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionType")]
    public ExecutionType? ExecutionType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollbackMetadata")]
    public PipelineRollbackMetadata? RollbackMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipelineExecution? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineName.ValueEquals(other.PipelineName)
            && PipelineVersion.ValueEquals(other.PipelineVersion)
            && PipelineExecutionId.ValueEquals(other.PipelineExecutionId)
            && Status.ValueEquals(other.Status)
            && StatusSummary.ValueEquals(other.StatusSummary)
            && ArtifactRevisions.ValueEquals(other.ArtifactRevisions)
            && Variables.ValueEquals(other.Variables)
            && Trigger.ValueEquals(other.Trigger)
            && ExecutionMode.ValueEquals(other.ExecutionMode)
            && ExecutionType.ValueEquals(other.ExecutionType)
            && RollbackMetadata.ValueEquals(other.RollbackMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineName);
        hash.AddValue(PipelineVersion);
        hash.AddValue(PipelineExecutionId);
        hash.AddValue(Status);
        hash.AddValue(StatusSummary);
        hash.AddValue(ArtifactRevisions);
        hash.AddValue(Variables);
        hash.AddValue(Trigger);
        hash.AddValue(ExecutionMode);
        hash.AddValue(ExecutionType);
        hash.AddValue(RollbackMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

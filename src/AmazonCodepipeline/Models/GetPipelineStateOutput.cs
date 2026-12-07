using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record GetPipelineStateOutput
{
    /// <summary>
    /// The name of the pipeline for which you want to get the state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineName")]
    public string? PipelineName { get; init; }

    /// <summary>
    /// The version number of the pipeline. A newly created pipeline is always assigned a version number of 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineVersion")]
    public int? PipelineVersion { get; init; }

    /// <summary>
    /// A list of the pipeline stage output information, including stage name, state, most recent run details, whether the stage is disabled, and other data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stageStates")]
    public IReadOnlyList<StageState>? StageStates { get; init; }

    /// <summary>
    /// The date and time the pipeline was created, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created")]
    public DateTimeOffset? Created { get; init; }

    /// <summary>
    /// The date and time the pipeline was last updated, in timestamp format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("updated")]
    public DateTimeOffset? Updated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetPipelineStateOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PipelineName.ValueEquals(other.PipelineName)
            && PipelineVersion.ValueEquals(other.PipelineVersion)
            && StageStates.ValueEquals(other.StageStates)
            && Created.ValueEquals(other.Created)
            && Updated.ValueEquals(other.Updated)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PipelineName);
        hash.AddValue(PipelineVersion);
        hash.AddValue(StageStates);
        hash.AddValue(Created);
        hash.AddValue(Updated);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

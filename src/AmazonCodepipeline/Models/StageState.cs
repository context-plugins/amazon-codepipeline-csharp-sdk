using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record StageState
{
    /// <summary>
    /// The name of the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stageName")]
    public string? StageName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboundExecution")]
    public StageExecution? InboundExecution { get; init; }

    /// <summary>
    /// The inbound executions for a stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboundExecutions")]
    public IReadOnlyList<StageExecution>? InboundExecutions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inboundTransitionState")]
    public TransitionState? InboundTransitionState { get; init; }

    /// <summary>
    /// The state of the stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionStates")]
    public IReadOnlyList<ActionState>? ActionStates { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestExecution")]
    public StageExecution? LatestExecution { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeEntryConditionState")]
    public StageConditionState? BeforeEntryConditionState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onSuccessConditionState")]
    public StageConditionState? OnSuccessConditionState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onFailureConditionState")]
    public StageConditionState? OnFailureConditionState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("retryStageMetadata")]
    public RetryStageMetadata? RetryStageMetadata { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StageState? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StageName.ValueEquals(other.StageName)
            && InboundExecution.ValueEquals(other.InboundExecution)
            && InboundExecutions.ValueEquals(other.InboundExecutions)
            && InboundTransitionState.ValueEquals(other.InboundTransitionState)
            && ActionStates.ValueEquals(other.ActionStates)
            && LatestExecution.ValueEquals(other.LatestExecution)
            && BeforeEntryConditionState.ValueEquals(other.BeforeEntryConditionState)
            && OnSuccessConditionState.ValueEquals(other.OnSuccessConditionState)
            && OnFailureConditionState.ValueEquals(other.OnFailureConditionState)
            && RetryStageMetadata.ValueEquals(other.RetryStageMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StageName);
        hash.AddValue(InboundExecution);
        hash.AddValue(InboundExecutions);
        hash.AddValue(InboundTransitionState);
        hash.AddValue(ActionStates);
        hash.AddValue(LatestExecution);
        hash.AddValue(BeforeEntryConditionState);
        hash.AddValue(OnSuccessConditionState);
        hash.AddValue(OnFailureConditionState);
        hash.AddValue(RetryStageMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

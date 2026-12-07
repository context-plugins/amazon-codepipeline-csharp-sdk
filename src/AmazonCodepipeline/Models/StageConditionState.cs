using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record StageConditionState
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestExecution")]
    public StageConditionsExecution? LatestExecution { get; init; }

    /// <summary>
    /// The states of the conditions for a run of a condition for a stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditionStates")]
    public IReadOnlyList<ConditionState>? ConditionStates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StageConditionState? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LatestExecution.ValueEquals(other.LatestExecution)
            && ConditionStates.ValueEquals(other.ConditionStates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LatestExecution);
        hash.AddValue(ConditionStates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

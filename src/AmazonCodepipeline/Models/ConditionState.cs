using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ConditionState
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestExecution")]
    public ConditionExecution? LatestExecution { get; init; }

    /// <summary>
    /// The state of the rules for the condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleStates")]
    public IReadOnlyList<RuleState>? RuleStates { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConditionState? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LatestExecution.ValueEquals(other.LatestExecution)
            && RuleStates.ValueEquals(other.RuleStates)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LatestExecution);
        hash.AddValue(RuleStates);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

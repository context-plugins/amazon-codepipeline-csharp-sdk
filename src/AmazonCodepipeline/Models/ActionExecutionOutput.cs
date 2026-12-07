using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionExecutionOutput
{
    /// <summary>
    /// Details of output artifacts of the action that correspond to the action execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputArtifacts")]
    public IReadOnlyList<ArtifactDetail>? OutputArtifacts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionResult")]
    public ActionExecutionResult? ExecutionResult { get; init; }

    /// <summary>
    /// The outputVariables field shows the key-value pairs that were output as part of that execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputVariables")]
    public IReadOnlyDictionary<string, string>? OutputVariables
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionExecutionOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutputArtifacts.ValueEquals(other.OutputArtifacts)
            && ExecutionResult.ValueEquals(other.ExecutionResult)
            && OutputVariables.ValueEquals(other.OutputVariables)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutputArtifacts);
        hash.AddValue(ExecutionResult);
        hash.AddValue(OutputVariables);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

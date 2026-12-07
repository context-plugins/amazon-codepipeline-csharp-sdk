using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record RuleExecutionInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleTypeId")]
    public RuleTypeId? RuleTypeId { get; init; }

    /// <summary>
    /// Configuration data for a rule execution, such as the resolved values for that run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public IReadOnlyDictionary<string, string>? Configuration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Configuration data for a rule execution with all variable references replaced with their real values for the execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolvedConfiguration")]
    public IReadOnlyDictionary<string, string>? ResolvedConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The ARN of the IAM service role that performs the declared rule. This is assumed through the roleArn for the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region for the rule, such as us-east-1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// Details of input artifacts of the rule that correspond to the rule execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputArtifacts")]
    public IReadOnlyList<ArtifactDetail>? InputArtifacts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleExecutionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleTypeId.ValueEquals(other.RuleTypeId)
            && Configuration.ValueEquals(other.Configuration)
            && ResolvedConfiguration.ValueEquals(other.ResolvedConfiguration)
            && RoleArn.ValueEquals(other.RoleArn)
            && Region.ValueEquals(other.Region)
            && InputArtifacts.ValueEquals(other.InputArtifacts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleTypeId);
        hash.AddValue(Configuration);
        hash.AddValue(ResolvedConfiguration);
        hash.AddValue(RoleArn);
        hash.AddValue(Region);
        hash.AddValue(InputArtifacts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

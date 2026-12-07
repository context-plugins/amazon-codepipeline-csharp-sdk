using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionExecutionInput
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionTypeId")]
    public ActionTypeId? ActionTypeId { get; init; }

    /// <summary>
    /// Configuration data for an action execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public IReadOnlyDictionary<string, string>? Configuration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Configuration data for an action execution with all variable references replaced with their real values for the execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resolvedConfiguration")]
    public IReadOnlyDictionary<string, string>? ResolvedConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The ARN of the IAM service role that performs the declared action. This is assumed through the roleArn for the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region for the action, such as us-east-1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// Details of input artifacts of the action that correspond to the action execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputArtifacts")]
    public IReadOnlyList<ArtifactDetail>? InputArtifacts { get; init; }

    /// <summary>
    /// The variable namespace associated with the action. All variables produced as output by this action fall under this namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionExecutionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionTypeId.ValueEquals(other.ActionTypeId)
            && Configuration.ValueEquals(other.Configuration)
            && ResolvedConfiguration.ValueEquals(other.ResolvedConfiguration)
            && RoleArn.ValueEquals(other.RoleArn)
            && Region.ValueEquals(other.Region)
            && InputArtifacts.ValueEquals(other.InputArtifacts)
            && Namespace.ValueEquals(other.Namespace)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionTypeId);
        hash.AddValue(Configuration);
        hash.AddValue(ResolvedConfiguration);
        hash.AddValue(RoleArn);
        hash.AddValue(Region);
        hash.AddValue(InputArtifacts);
        hash.AddValue(Namespace);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

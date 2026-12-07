using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record RuleDeclaration
{
    /// <summary>
    /// The name of the rule that is created for the condition, such as VariableCheck.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ruleTypeId")]
    public required RuleTypeId RuleTypeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The action configuration fields for the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public IReadOnlyDictionary<string, string>? Configuration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The shell commands to run with your commands rule in CodePipeline. All commands are supported except multi-line formats. While CodeBuild logs and permissions are used, you do not need to create any resources in CodeBuild. Using compute time for this action will incur separate charges in CodeBuild.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commands")]
    public IReadOnlyList<string>? Commands { get; init; }

    /// <summary>
    /// The input artifacts fields for the rule, such as specifying an input file for the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputArtifacts")]
    public IReadOnlyList<InputArtifact>? InputArtifacts { get; init; }

    /// <summary>
    /// The pipeline role ARN associated with the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The Region for the condition associated with the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// The action timeout for the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutInMinutes")]
    public int? TimeoutInMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleDeclaration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && RuleTypeId.ValueEquals(other.RuleTypeId)
            && Configuration.ValueEquals(other.Configuration)
            && Commands.ValueEquals(other.Commands)
            && InputArtifacts.ValueEquals(other.InputArtifacts)
            && RoleArn.ValueEquals(other.RoleArn)
            && Region.ValueEquals(other.Region)
            && TimeoutInMinutes.ValueEquals(other.TimeoutInMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(RuleTypeId);
        hash.AddValue(Configuration);
        hash.AddValue(Commands);
        hash.AddValue(InputArtifacts);
        hash.AddValue(RoleArn);
        hash.AddValue(Region);
        hash.AddValue(TimeoutInMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

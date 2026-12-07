using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record RuleType
{
    [JsonPropertyName("id")]
    public required RuleTypeId Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settings")]
    public RuleTypeSettings? Settings { get; init; }

    /// <summary>
    /// The configuration properties for the rule type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleConfigurationProperties")]
    public IReadOnlyList<RuleConfigurationProperty>? RuleConfigurationProperties { get; init; }

    [JsonPropertyName("inputArtifactDetails")]
    public required ArtifactDetails InputArtifactDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RuleType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Settings.ValueEquals(other.Settings)
            && RuleConfigurationProperties.ValueEquals(other.RuleConfigurationProperties)
            && InputArtifactDetails.ValueEquals(other.InputArtifactDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Settings);
        hash.AddValue(RuleConfigurationProperties);
        hash.AddValue(InputArtifactDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

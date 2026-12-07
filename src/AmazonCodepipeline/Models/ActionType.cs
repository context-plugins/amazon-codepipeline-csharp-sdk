using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionType
{
    [JsonPropertyName("id")]
    public required ActionTypeId Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settings")]
    public ActionTypeSettings? Settings { get; init; }

    /// <summary>
    /// The configuration properties for the action type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionConfigurationProperties")]
    public IReadOnlyList<ActionConfigurationProperty>? ActionConfigurationProperties { get; init; }

    [JsonPropertyName("inputArtifactDetails")]
    public required ArtifactDetails InputArtifactDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputArtifactDetails")]
    public required ArtifactDetails OutputArtifactDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Settings.ValueEquals(other.Settings)
            && ActionConfigurationProperties.ValueEquals(other.ActionConfigurationProperties)
            && InputArtifactDetails.ValueEquals(other.InputArtifactDetails)
            && OutputArtifactDetails.ValueEquals(other.OutputArtifactDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Settings);
        hash.AddValue(ActionConfigurationProperties);
        hash.AddValue(InputArtifactDetails);
        hash.AddValue(OutputArtifactDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

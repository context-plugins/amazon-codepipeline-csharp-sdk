using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record StageDeclaration
{
    /// <summary>
    /// The name of the stage.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reserved for future use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("blockers")]
    public IReadOnlyList<BlockerDeclaration>? Blockers { get; init; }

    /// <summary>
    /// The actions included in a stage.
    /// </summary>
    [JsonPropertyName("actions")]
    public required IReadOnlyList<ActionDeclaration> Actions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onFailure")]
    public FailureConditions? OnFailure { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("onSuccess")]
    public SuccessConditions? OnSuccess { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("beforeEntry")]
    public BeforeEntryConditions? BeforeEntry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StageDeclaration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Blockers.ValueEquals(other.Blockers)
            && Actions.ValueEquals(other.Actions)
            && OnFailure.ValueEquals(other.OnFailure)
            && OnSuccess.ValueEquals(other.OnSuccess)
            && BeforeEntry.ValueEquals(other.BeforeEntry)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Blockers);
        hash.AddValue(Actions);
        hash.AddValue(OnFailure);
        hash.AddValue(OnSuccess);
        hash.AddValue(BeforeEntry);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

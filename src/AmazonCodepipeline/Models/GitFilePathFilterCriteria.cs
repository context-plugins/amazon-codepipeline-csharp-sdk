using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record GitFilePathFilterCriteria
{
    /// <summary>
    /// The list of patterns of Git repository file paths that, when a commit is pushed, are to be included as criteria that starts the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includes")]
    public IReadOnlyList<string>? Includes { get; init; }

    /// <summary>
    /// The list of patterns of Git repository file paths that, when a commit is pushed, are to be excluded from starting the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludes")]
    public IReadOnlyList<string>? Excludes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GitFilePathFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Includes.ValueEquals(other.Includes)
            && Excludes.ValueEquals(other.Excludes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Includes);
        hash.AddValue(Excludes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record GitConfiguration
{
    /// <summary>
    /// The name of the pipeline source action where the trigger configuration, such as Git tags, is specified. The trigger configuration will start the pipeline upon the specified change only. You can only specify one trigger configuration per source action.
    /// </summary>
    [JsonPropertyName("sourceActionName")]
    public required string SourceActionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The field where the repository event that will start the pipeline, such as pushing Git tags, is specified with details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("push")]
    public IReadOnlyList<GitPushFilter>? Push { get; init; }

    /// <summary>
    /// The field where the repository event that will start the pipeline is specified as pull requests.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pullRequest")]
    public IReadOnlyList<GitPullRequestFilter>? PullRequest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GitConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceActionName.ValueEquals(other.SourceActionName)
            && Push.ValueEquals(other.Push)
            && PullRequest.ValueEquals(other.PullRequest)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceActionName);
        hash.AddValue(Push);
        hash.AddValue(PullRequest);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

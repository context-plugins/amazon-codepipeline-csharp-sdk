using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record StartPipelineExecutionInput
{
    /// <summary>
    /// The name of the pipeline to start.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list that overrides pipeline variables for a pipeline execution that's being started. Variable names must match [A-Za-z0-9@\-_]+, and the values can be anything except an empty string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variables")]
    public IReadOnlyList<PipelineVariable>? Variables { get; init; }

    /// <summary>
    /// The system-generated unique ID used to identify a unique execution request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientRequestToken")]
    public string? ClientRequestToken { get; init; }

    /// <summary>
    /// A list that allows you to specify, or override, the source revision for a pipeline execution that's being started. A source revision is the version with all the changes to your application code, or source artifact, for the pipeline execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceRevisions")]
    public IReadOnlyList<SourceRevisionOverride>? SourceRevisions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StartPipelineExecutionInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Variables.ValueEquals(other.Variables)
            && ClientRequestToken.ValueEquals(other.ClientRequestToken)
            && SourceRevisions.ValueEquals(other.SourceRevisions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Variables);
        hash.AddValue(ClientRequestToken);
        hash.AddValue(SourceRevisions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record JobData
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionTypeId")]
    public ActionTypeId? ActionTypeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("actionConfiguration")]
    public ActionConfiguration? ActionConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineContext")]
    public PipelineContext? PipelineContext { get; init; }

    /// <summary>
    /// The artifact supplied to the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputArtifacts")]
    public IReadOnlyList<Artifact>? InputArtifacts { get; init; }

    /// <summary>
    /// The output of the job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputArtifacts")]
    public IReadOnlyList<Artifact>? OutputArtifacts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artifactCredentials")]
    public AwsSessionCredentials? ArtifactCredentials { get; init; }

    /// <summary>
    /// A system-generated token, such as a deployment ID, required by a job to continue the job asynchronously.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("continuationToken")]
    public string? ContinuationToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("encryptionKey")]
    public EncryptionKey? EncryptionKey { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActionTypeId.ValueEquals(other.ActionTypeId)
            && ActionConfiguration.ValueEquals(other.ActionConfiguration)
            && PipelineContext.ValueEquals(other.PipelineContext)
            && InputArtifacts.ValueEquals(other.InputArtifacts)
            && OutputArtifacts.ValueEquals(other.OutputArtifacts)
            && ArtifactCredentials.ValueEquals(other.ArtifactCredentials)
            && ContinuationToken.ValueEquals(other.ContinuationToken)
            && EncryptionKey.ValueEquals(other.EncryptionKey)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActionTypeId);
        hash.AddValue(ActionConfiguration);
        hash.AddValue(PipelineContext);
        hash.AddValue(InputArtifacts);
        hash.AddValue(OutputArtifacts);
        hash.AddValue(ArtifactCredentials);
        hash.AddValue(ContinuationToken);
        hash.AddValue(EncryptionKey);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

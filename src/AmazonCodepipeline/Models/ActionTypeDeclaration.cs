using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionTypeDeclaration
{
    /// <summary>
    /// The description for the action type to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("executor")]
    public required ActionTypeExecutor Executor
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("id")]
    public required ActionTypeIdentifier Id
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("inputArtifactDetails")]
    public required ActionTypeArtifactDetails InputArtifactDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("outputArtifactDetails")]
    public required ActionTypeArtifactDetails OutputArtifactDetails
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("permissions")]
    public ActionTypePermissions? Permissions { get; init; }

    /// <summary>
    /// The properties of the action type to be updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("properties")]
    public IReadOnlyList<ActionTypeProperty>? Properties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("urls")]
    public ActionTypeUrls? Urls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionTypeDeclaration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && Executor.ValueEquals(other.Executor)
            && Id.ValueEquals(other.Id)
            && InputArtifactDetails.ValueEquals(other.InputArtifactDetails)
            && OutputArtifactDetails.ValueEquals(other.OutputArtifactDetails)
            && Permissions.ValueEquals(other.Permissions)
            && Properties.ValueEquals(other.Properties)
            && Urls.ValueEquals(other.Urls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(Executor);
        hash.AddValue(Id);
        hash.AddValue(InputArtifactDetails);
        hash.AddValue(OutputArtifactDetails);
        hash.AddValue(Permissions);
        hash.AddValue(Properties);
        hash.AddValue(Urls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

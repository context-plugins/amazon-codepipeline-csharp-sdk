using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record CreateCustomActionTypeInput
{
    /// <summary>
    /// The category of the custom action, such as a build action or a test action.
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryCreateCustomActionTypeInput Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provider of the service used in the custom action, such as CodeDeploy.
    /// </summary>
    [JsonPropertyName("provider")]
    public required string Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version identifier of the custom action.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("settings")]
    public ActionTypeSettings? Settings { get; init; }

    /// <summary>
    /// The configuration properties for the custom action. You can refer to a name in the configuration properties of the custom action within the URL templates by following the format of {Config:name}, as long as the configuration property is both required and not secret. For more information, see Create a Custom Action for a Pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationProperties")]
    public IReadOnlyList<ActionConfigurationProperty>? ConfigurationProperties { get; init; }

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

    /// <summary>
    /// The tags for the custom action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCustomActionTypeInput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Category.ValueEquals(other.Category)
            && Provider.ValueEquals(other.Provider)
            && Version.ValueEquals(other.Version)
            && Settings.ValueEquals(other.Settings)
            && ConfigurationProperties.ValueEquals(other.ConfigurationProperties)
            && InputArtifactDetails.ValueEquals(other.InputArtifactDetails)
            && OutputArtifactDetails.ValueEquals(other.OutputArtifactDetails)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Category);
        hash.AddValue(Provider);
        hash.AddValue(Version);
        hash.AddValue(Settings);
        hash.AddValue(ConfigurationProperties);
        hash.AddValue(InputArtifactDetails);
        hash.AddValue(OutputArtifactDetails);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

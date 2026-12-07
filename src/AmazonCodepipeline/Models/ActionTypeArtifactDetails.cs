using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionTypeArtifactDetails
{
    /// <summary>
    /// The minimum number of artifacts that can be used with the action type. For example, you should specify a minimum and maximum of zero input artifacts for an action type with a category of source.
    /// </summary>
    [JsonPropertyName("minimumCount")]
    public required int MinimumCount { get; init; }

    /// <summary>
    /// The maximum number of artifacts that can be used with the actiontype. For example, you should specify a minimum and maximum of zero input artifacts for an action type with a category of source.
    /// </summary>
    [JsonPropertyName("maximumCount")]
    public required int MaximumCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

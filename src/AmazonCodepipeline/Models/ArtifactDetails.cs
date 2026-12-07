using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ArtifactDetails
{
    /// <summary>
    /// The minimum number of artifacts allowed for the action type.
    /// </summary>
    [JsonPropertyName("minimumCount")]
    public required int MinimumCount { get; init; }

    /// <summary>
    /// The maximum number of artifacts allowed for the action type.
    /// </summary>
    [JsonPropertyName("maximumCount")]
    public required int MaximumCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

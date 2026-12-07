using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record BlockerDeclaration
{
    /// <summary>
    /// Reserved for future use.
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
    [JsonPropertyName("type")]
    public string Type { get; } = "Schedule";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

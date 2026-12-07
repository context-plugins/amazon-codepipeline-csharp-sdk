using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record PipelineVariable
{
    /// <summary>
    /// The name of a pipeline-level variable.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of a pipeline-level variable.
    /// </summary>
    [JsonPropertyName("value")]
    public required string Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

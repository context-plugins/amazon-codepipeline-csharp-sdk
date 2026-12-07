using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record TransitionState
{
    /// <summary>
    /// Whether the transition between stages is enabled (true) or disabled (false).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; init; }

    /// <summary>
    /// The ID of the user who last changed the transition state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastChangedBy")]
    public string? LastChangedBy { get; init; }

    /// <summary>
    /// The timestamp when the transition state was last changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastChangedAt")]
    public DateTimeOffset? LastChangedAt { get; init; }

    /// <summary>
    /// The user-specified reason why the transition between two stages of a pipeline was disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disabledReason")]
    public string? DisabledReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

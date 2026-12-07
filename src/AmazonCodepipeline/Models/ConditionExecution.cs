using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record ConditionExecution
{
    /// <summary>
    /// The status of the run for a condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusConditionExecution? Status { get; init; }

    /// <summary>
    /// The summary of information about a run for a condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    /// <summary>
    /// The last status change of the condition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastStatusChange")]
    public DateTimeOffset? LastStatusChange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

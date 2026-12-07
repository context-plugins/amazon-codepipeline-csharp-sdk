using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record RetryStageMetadata
{
    /// <summary>
    /// The number of attempts for a specific stage with automatic retry on stage failure. One attempt is allowed for automatic stage retry on failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoStageRetryAttempt")]
    public int? AutoStageRetryAttempt { get; init; }

    /// <summary>
    /// The number of attempts for a specific stage where manual retries have been made upon stage failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("manualStageRetryAttempt")]
    public int? ManualStageRetryAttempt { get; init; }

    /// <summary>
    /// The latest trigger for a specific stage where manual or automatic retries have been made upon stage failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestRetryTrigger")]
    public LatestRetryTrigger? LatestRetryTrigger { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

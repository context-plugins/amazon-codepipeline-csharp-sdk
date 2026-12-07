using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record RuleExecutionResult
{
    /// <summary>
    /// The external ID for the rule execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalExecutionId")]
    public string? ExternalExecutionId { get; init; }

    /// <summary>
    /// The external provider summary for the rule execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalExecutionSummary")]
    public string? ExternalExecutionSummary { get; init; }

    /// <summary>
    /// The deepest external link to the external resource (for example, a repository URL or deployment endpoint) that is used when running the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalExecutionUrl")]
    public string? ExternalExecutionUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorDetails")]
    public ErrorDetails? ErrorDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionExecutionFilter
{
    /// <summary>
    /// The pipeline execution ID used to filter action execution history.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineExecutionId")]
    public string? PipelineExecutionId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("latestInPipelineExecution")]
    public LatestInPipelineExecutionFilter? LatestInPipelineExecution { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

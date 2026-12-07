using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record RetryStageExecutionOutput
{
    /// <summary>
    /// The ID of the current workflow execution in the failed stage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineExecutionId")]
    public string? PipelineExecutionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

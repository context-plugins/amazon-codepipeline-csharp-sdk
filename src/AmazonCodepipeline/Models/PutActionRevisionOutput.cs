using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record PutActionRevisionOutput
{
    /// <summary>
    /// Indicates whether the artifact revision was previously used in an execution of the specified pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("newRevision")]
    public bool? NewRevision { get; init; }

    /// <summary>
    /// The ID of the current workflow state of the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineExecutionId")]
    public string? PipelineExecutionId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

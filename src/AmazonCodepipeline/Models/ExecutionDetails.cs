using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ExecutionDetails
{
    /// <summary>
    /// The summary of the current status of the actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summary")]
    public string? Summary { get; init; }

    /// <summary>
    /// The system-generated unique ID of this action used to identify this job worker in any external systems, such as CodeDeploy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalExecutionId")]
    public string? ExternalExecutionId { get; init; }

    /// <summary>
    /// The percentage of work completed on the action, represented on a scale of 0 to 100 percent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("percentComplete")]
    public int? PercentComplete { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

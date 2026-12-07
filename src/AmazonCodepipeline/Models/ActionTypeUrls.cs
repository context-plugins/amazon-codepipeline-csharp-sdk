using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionTypeUrls
{
    /// <summary>
    /// The URL returned to the CodePipeline console that contains a link to the page where customers can configure the external action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configurationUrl")]
    public string? ConfigurationUrl { get; init; }

    /// <summary>
    /// The URL returned to the CodePipeline console that provides a deep link to the resources of the external system, such as a status page. This link is provided as part of the action display in the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityUrlTemplate")]
    public string? EntityUrlTemplate { get; init; }

    /// <summary>
    /// The link to an execution page for the action type in progress. For example, for a CodeDeploy action, this link is shown on the pipeline view page in the CodePipeline console, and it links to a CodeDeploy status page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionUrlTemplate")]
    public string? ExecutionUrlTemplate { get; init; }

    /// <summary>
    /// The URL returned to the CodePipeline console that contains a link to the page where customers can update or change the configuration of the external action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revisionUrlTemplate")]
    public string? RevisionUrlTemplate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

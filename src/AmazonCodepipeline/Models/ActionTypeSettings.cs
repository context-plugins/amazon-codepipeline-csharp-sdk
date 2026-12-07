using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionTypeSettings
{
    /// <summary>
    /// The URL of a sign-up page where users can sign up for an external service and perform initial configuration of the action provided by that service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("thirdPartyConfigurationUrl")]
    public string? ThirdPartyConfigurationUrl { get; init; }

    /// <summary>
    /// The URL returned to the CodePipeline console that provides a deep link to the resources of the external system, such as the configuration page for a CodeDeploy deployment group. This link is provided as part of the action display in the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entityUrlTemplate")]
    public string? EntityUrlTemplate { get; init; }

    /// <summary>
    /// The URL returned to the CodePipeline console that contains a link to the top-level landing page for the external system, such as the console page for CodeDeploy. This link is shown on the pipeline view page in the CodePipeline console and provides a link to the execution entity of the external action.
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

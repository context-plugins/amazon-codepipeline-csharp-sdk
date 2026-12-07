using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record EnableStageTransitionInput
{
    /// <summary>
    /// The name of the pipeline in which you want to enable the flow of artifacts from one stage to another.
    /// </summary>
    [JsonPropertyName("pipelineName")]
    public required string PipelineName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the stage where you want to enable the transition of artifacts, either into the stage (inbound) or from that stage to the next stage (outbound).
    /// </summary>
    [JsonPropertyName("stageName")]
    public required string StageName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether artifacts are allowed to enter the stage and be processed by the actions in that stage (inbound) or whether already processed artifacts are allowed to transition to the next stage (outbound).
    /// </summary>
    [JsonPropertyName("transitionType")]
    public required TransitionTypeEnableStageTransitionInput TransitionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

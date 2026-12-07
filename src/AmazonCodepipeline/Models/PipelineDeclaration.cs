using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record PipelineDeclaration
{
    /// <summary>
    /// The name of the pipeline.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) for CodePipeline to use to either perform actions with no actionRoleArn, or to use to assume roles for actions with an actionRoleArn.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artifactStore")]
    public ArtifactStore? ArtifactStore { get; init; }

    /// <summary>
    /// A mapping of artifactStore objects and their corresponding Amazon Web Services Regions. There must be an artifact store for the pipeline Region and for each cross-region action in the pipeline. You must include either artifactStore or artifactStores in your pipeline, but you cannot use both. If you create a cross-region action in your pipeline, you must use artifactStores.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("artifactStores")]
    public IReadOnlyDictionary<string, ArtifactStore>? ArtifactStores
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The stage in which to perform the action.
    /// </summary>
    [JsonPropertyName("stages")]
    public required IReadOnlyList<StageDeclaration> Stages
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The version number of the pipeline. A new pipeline always has a version number of 1. This number is incremented when a pipeline is updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public int? Version { get; init; }

    /// <summary>
    /// The method that the pipeline will use to handle multiple executions. The default mode is SUPERSEDED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionMode")]
    public ExecutionMode? ExecutionMode { get; init; }

    /// <summary>
    /// CodePipeline provides the following pipeline types, which differ in characteristics and price, so that you can tailor your pipeline features and cost to the needs of your applications. V1 type pipelines have a JSON structure that contains standard pipeline, stage, and action-level parameters. V2 type pipelines have the same structure as a V1 type, along with additional parameters for release safety and trigger configuration. Including V2 parameters, such as triggers on Git tags, in the pipeline JSON when creating or updating a pipeline will result in the pipeline having the V2 type of pipeline
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pipelineType")]
    public PipelineType? PipelineType { get; init; }

    /// <summary>
    /// A list that defines the pipeline variables for a pipeline resource. Variable names can have alphanumeric and underscore characters, and the values must match [A-Za-z0-9@\-_]+.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variables")]
    public IReadOnlyList<PipelineVariableDeclaration>? Variables { get; init; }

    /// <summary>
    /// The trigger configuration specifying a type of event, such as Git tags, that starts the pipeline. When a trigger configuration is specified, default change detection for repository and branch commits is disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggers")]
    public IReadOnlyList<PipelineTriggerDeclaration>? Triggers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PipelineDeclaration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && RoleArn.ValueEquals(other.RoleArn)
            && ArtifactStore.ValueEquals(other.ArtifactStore)
            && ArtifactStores.ValueEquals(other.ArtifactStores)
            && Stages.ValueEquals(other.Stages)
            && Version.ValueEquals(other.Version)
            && ExecutionMode.ValueEquals(other.ExecutionMode)
            && PipelineType.ValueEquals(other.PipelineType)
            && Variables.ValueEquals(other.Variables)
            && Triggers.ValueEquals(other.Triggers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(RoleArn);
        hash.AddValue(ArtifactStore);
        hash.AddValue(ArtifactStores);
        hash.AddValue(Stages);
        hash.AddValue(Version);
        hash.AddValue(ExecutionMode);
        hash.AddValue(PipelineType);
        hash.AddValue(Variables);
        hash.AddValue(Triggers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

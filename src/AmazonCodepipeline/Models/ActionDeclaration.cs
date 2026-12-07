using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionDeclaration
{
    /// <summary>
    /// The action declaration's name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("actionTypeId")]
    public required ActionTypeId ActionTypeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The order in which actions are run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runOrder")]
    public int? RunOrder { get; init; }

    /// <summary>
    /// The action's configuration. These are key-value pairs that specify input values for an action. For more information, see Action Structure Requirements in CodePipeline . For the list of configuration properties for the CloudFormation action type in CodePipeline, see Configuration Properties Reference in the CloudFormation User Guide. For template snippets with examples, see Using Parameter Override Functions with CodePipeline Pipelines in the CloudFormation User Guide. The values can be represented in either JSON or YAML format. For example, the JSON configuration item format is as follows: JSO
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configuration")]
    public IReadOnlyDictionary<string, string>? Configuration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The shell commands to run with your compute action in CodePipeline. All commands are supported except multi-line formats. While CodeBuild logs and permissions are used, you do not need to create any resources in CodeBuild. Using compute time for this action will incur separate charges in CodeBuild.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("commands")]
    public IReadOnlyList<string>? Commands { get; init; }

    /// <summary>
    /// The name or ID of the result of the action declaration, such as a test or build artifact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputArtifacts")]
    public IReadOnlyList<OutputArtifact>? OutputArtifacts { get; init; }

    /// <summary>
    /// The name or ID of the artifact consumed by the action, such as a test or build artifact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inputArtifacts")]
    public IReadOnlyList<InputArtifact>? InputArtifacts { get; init; }

    /// <summary>
    /// The list of variables that are to be exported from the compute action. This is specifically CodeBuild environment variables as used for that action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("outputVariables")]
    public IReadOnlyList<string>? OutputVariables { get; init; }

    /// <summary>
    /// The ARN of the IAM service role that performs the declared action. This is assumed through the roleArn for the pipeline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("roleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The action declaration's Amazon Web Services Region, such as us-east-1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// The variable namespace associated with the action. All variables produced as output by this action fall under this namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// A timeout duration in minutes that can be applied against the ActionType’s default timeout value specified in Quotas for CodePipeline . This attribute is available only to the manual approval ActionType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutInMinutes")]
    public int? TimeoutInMinutes { get; init; }

    /// <summary>
    /// The environment variables for the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("environmentVariables")]
    public IReadOnlyList<EnvironmentVariable>? EnvironmentVariables { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDeclaration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && ActionTypeId.ValueEquals(other.ActionTypeId)
            && RunOrder.ValueEquals(other.RunOrder)
            && Configuration.ValueEquals(other.Configuration)
            && Commands.ValueEquals(other.Commands)
            && OutputArtifacts.ValueEquals(other.OutputArtifacts)
            && InputArtifacts.ValueEquals(other.InputArtifacts)
            && OutputVariables.ValueEquals(other.OutputVariables)
            && RoleArn.ValueEquals(other.RoleArn)
            && Region.ValueEquals(other.Region)
            && Namespace.ValueEquals(other.Namespace)
            && TimeoutInMinutes.ValueEquals(other.TimeoutInMinutes)
            && EnvironmentVariables.ValueEquals(other.EnvironmentVariables)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(ActionTypeId);
        hash.AddValue(RunOrder);
        hash.AddValue(Configuration);
        hash.AddValue(Commands);
        hash.AddValue(OutputArtifacts);
        hash.AddValue(InputArtifacts);
        hash.AddValue(OutputVariables);
        hash.AddValue(RoleArn);
        hash.AddValue(Region);
        hash.AddValue(Namespace);
        hash.AddValue(TimeoutInMinutes);
        hash.AddValue(EnvironmentVariables);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

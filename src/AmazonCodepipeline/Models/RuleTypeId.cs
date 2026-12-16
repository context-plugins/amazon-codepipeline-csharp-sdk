using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record RuleTypeId
{
    /// <summary>
    /// A category defines what kind of rule can be run in the stage, and constrains the provider type for the rule. The valid category is Rule.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("category")]
    public string Category { get; private init; } = "Rule";

    /// <summary>
    /// The creator of the rule being called. The valid value for the Owner field in the rule category is AWS.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("owner")]
    public OwnerRuleTypeId? Owner { get; init; }

    /// <summary>
    /// The rule provider, such as the DeploymentWindow rule. For a list of rule provider names, see the rules listed in the CodePipeline rule reference.
    /// </summary>
    [JsonPropertyName("provider")]
    public required string Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A string that describes the rule version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("version")]
    public string? Version { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

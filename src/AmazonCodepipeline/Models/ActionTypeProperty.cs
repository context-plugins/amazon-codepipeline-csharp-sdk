using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionTypeProperty
{
    /// <summary>
    /// The property name that is displayed to users.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the configuration property is an optional value.
    /// </summary>
    [JsonPropertyName("optional")]
    public required bool Optional { get; init; }

    /// <summary>
    /// Whether the configuration property is a key.
    /// </summary>
    [JsonPropertyName("key")]
    public required bool Key { get; init; }

    /// <summary>
    /// Whether to omit the field value entered by the customer in the log. If true, the value is not saved in CloudTrail logs for the action execution.
    /// </summary>
    [JsonPropertyName("noEcho")]
    public required bool NoEcho { get; init; }

    /// <summary>
    /// Indicates that the property is used with polling. An action type can have up to one queryable property. If it has one, that property must be both required and not secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queryable")]
    public bool? Queryable { get; init; }

    /// <summary>
    /// The description of the property that is displayed to users.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

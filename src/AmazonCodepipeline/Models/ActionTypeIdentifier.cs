using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record ActionTypeIdentifier
{
    /// <summary>
    /// Defines what kind of action can be taken in the stage, one of the following: Source Build Test Deploy Approval Invoke
    /// </summary>
    [JsonPropertyName("category")]
    public required CategoryActionTypeIdentifier Category
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The creator of the action type being called: AWS or ThirdParty.
    /// </summary>
    [JsonPropertyName("owner")]
    public required string Owner
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The provider of the action type being called. The provider name is supplied when the action type is created.
    /// </summary>
    [JsonPropertyName("provider")]
    public required string Provider
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A string that describes the action type version.
    /// </summary>
    [JsonPropertyName("version")]
    public required string Version
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

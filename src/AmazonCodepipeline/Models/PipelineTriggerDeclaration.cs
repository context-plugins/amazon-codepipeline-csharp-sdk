using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record PipelineTriggerDeclaration
{
    /// <summary>
    /// The source provider for the event, such as connections configured for a repository with Git tags, for the specified trigger configuration.
    /// </summary>
    [JsonPropertyName("providerType")]
    public string ProviderType { get; } = "CodeStarSourceConnection";

    [JsonPropertyName("gitConfiguration")]
    public required GitConfiguration GitConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

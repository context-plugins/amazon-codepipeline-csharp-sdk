using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record SourceRevisionOverride
{
    /// <summary>
    /// The name of the action where the override will be applied.
    /// </summary>
    [JsonPropertyName("actionName")]
    public required string ActionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The type of source revision, based on the source provider. For example, the revision type for the CodeCommit action provider is the commit ID.
    /// </summary>
    [JsonPropertyName("revisionType")]
    public required RevisionType RevisionType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The source revision, or version of your source artifact, with the changes that you want to run in the pipeline execution.
    /// </summary>
    [JsonPropertyName("revisionValue")]
    public required string RevisionValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

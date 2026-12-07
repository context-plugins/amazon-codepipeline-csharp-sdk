using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionRevision
{
    /// <summary>
    /// The system-generated unique ID that identifies the revision number of the action.
    /// </summary>
    [JsonPropertyName("revisionId")]
    public required string RevisionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the change that set the state to this revision (for example, a deployment ID or timestamp).
    /// </summary>
    [JsonPropertyName("revisionChangeId")]
    public required string RevisionChangeId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The date and time when the most recent version of the action was created, in timestamp format.
    /// </summary>
    [JsonPropertyName("created")]
    public required DateTimeOffset Created { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

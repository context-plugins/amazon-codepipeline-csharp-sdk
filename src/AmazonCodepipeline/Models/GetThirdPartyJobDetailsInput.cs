using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record GetThirdPartyJobDetailsInput
{
    /// <summary>
    /// The unique system-generated ID used for identifying the job.
    /// </summary>
    [JsonPropertyName("jobId")]
    public required string JobId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The clientToken portion of the clientId and clientToken pair used to verify that the calling entity is allowed access to the job and its details.
    /// </summary>
    [JsonPropertyName("clientToken")]
    public required string ClientToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record AwsSessionCredentials
{
    /// <summary>
    /// The access key for the session.
    /// </summary>
    [JsonPropertyName("accessKeyId")]
    public required string AccessKeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The secret access key for the session.
    /// </summary>
    [JsonPropertyName("secretAccessKey")]
    public required string SecretAccessKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The token for the session.
    /// </summary>
    [JsonPropertyName("sessionToken")]
    public required string SessionToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record LambdaExecutorConfiguration
{
    /// <summary>
    /// The ARN of the Lambda function used by the action engine.
    /// </summary>
    [JsonPropertyName("lambdaFunctionArn")]
    public required string LambdaFunctionArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

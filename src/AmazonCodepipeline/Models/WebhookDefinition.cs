using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;
using AmazonCodepipeline.Models.Enums;

namespace AmazonCodepipeline.Models;

public record WebhookDefinition
{
    /// <summary>
    /// The name of the webhook.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the pipeline you want to connect to the webhook.
    /// </summary>
    [JsonPropertyName("targetPipeline")]
    public required string TargetPipeline
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the action in a pipeline you want to connect to the webhook. The action must be from the source (first) stage of the pipeline.
    /// </summary>
    [JsonPropertyName("targetAction")]
    public required string TargetAction
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of rules applied to the body/payload sent in the POST request to a webhook URL. All defined rules must pass for the request to be accepted and the pipeline started.
    /// </summary>
    [JsonPropertyName("filters")]
    public required IReadOnlyList<WebhookFilterRule> Filters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Supported options are GITHUB_HMAC, IP, and UNAUTHENTICATED. When creating CodePipeline webhooks, do not use your own credentials or reuse the same secret token across multiple webhooks. For optimal security, generate a unique secret token for each webhook you create. The secret token is an arbitrary string that you provide, which GitHub uses to compute and sign the webhook payloads sent to CodePipeline, for protecting the integrity and authenticity of the webhook payloads. Using your own credentials or reusing the same token across multiple webhooks can lead to security vulnerabilities. If a s
    /// </summary>
    [JsonPropertyName("authentication")]
    public required AuthenticationEnum Authentication
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("authenticationConfiguration")]
    public required WebhookAuthConfiguration AuthenticationConfiguration
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebhookDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && TargetPipeline.ValueEquals(other.TargetPipeline)
            && TargetAction.ValueEquals(other.TargetAction)
            && Filters.ValueEquals(other.Filters)
            && Authentication.ValueEquals(other.Authentication)
            && AuthenticationConfiguration.ValueEquals(other.AuthenticationConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(TargetPipeline);
        hash.AddValue(TargetAction);
        hash.AddValue(Filters);
        hash.AddValue(Authentication);
        hash.AddValue(AuthenticationConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

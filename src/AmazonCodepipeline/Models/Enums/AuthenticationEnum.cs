using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// Supported options are GITHUB_HMAC, IP, and UNAUTHENTICATED. When creating CodePipeline webhooks, do not use your own credentials or reuse the same secret token across multiple webhooks. For optimal security, generate a unique secret token for each webhook you create. The secret token is an arbitrary string that you provide, which GitHub uses to compute and sign the webhook payloads sent to CodePipeline, for protecting the integrity and authenticity of the webhook payloads. Using your own credentials or reusing the same token across multiple webhooks can lead to security vulnerabilities. If a s
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationEnum>))]
public sealed class AuthenticationEnum : OpenStringEnum<AuthenticationEnum>
{
    private AuthenticationEnum(string value) : base(value)
    {
    }

    public static readonly AuthenticationEnum GithubHmac = new("GITHUB_HMAC");

    public static readonly AuthenticationEnum Ip = new("IP");

    public static readonly AuthenticationEnum Unauthenticated = new("UNAUTHENTICATED");

    public TResult Match<TResult>(Func<TResult> onGithubHmac,
        Func<TResult> onIp,
        Func<TResult> onUnauthenticated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GithubHmac => onGithubHmac(),
            _ when this == Ip => onIp(),
            _ when this == Unauthenticated => onUnauthenticated(),
            _ => otherwise(Value)
        };

    public void Match(Action onGithubHmac, Action onIp, Action onUnauthenticated, Action<string> otherwise)
    {
        if (this == GithubHmac) onGithubHmac();
        else if (this == Ip) onIp();
        else if (this == Unauthenticated) onUnauthenticated();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// Specifies the type of use for the environment variable value. The value can be either PLAINTEXT or SECRETS_MANAGER. If the value is SECRETS_MANAGER, provide the Secrets reference in the EnvironmentVariable value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnvironmentVariable>))]
public sealed class TypeEnvironmentVariable : OpenStringEnum<TypeEnvironmentVariable>
{
    private TypeEnvironmentVariable(string value) : base(value)
    {
    }

    public static readonly TypeEnvironmentVariable Plaintext = new("PLAINTEXT");

    public static readonly TypeEnvironmentVariable SecretsManager = new("SECRETS_MANAGER");

    public TResult Match<TResult>(Func<TResult> onPlaintext,
        Func<TResult> onSecretsManager,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Plaintext => onPlaintext(),
            _ when this == SecretsManager => onSecretsManager(),
            _ => otherwise(Value)
        };

    public void Match(Action onPlaintext, Action onSecretsManager, Action<string> otherwise)
    {
        if (this == Plaintext) onPlaintext();
        else if (this == SecretsManager) onSecretsManager();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The type of the failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFailureDetails>))]
public sealed class TypeFailureDetails : OpenStringEnum<TypeFailureDetails>
{
    private TypeFailureDetails(string value) : base(value)
    {
    }

    public static readonly TypeFailureDetails JobFailed = new("JobFailed");

    public static readonly TypeFailureDetails ConfigurationError = new("ConfigurationError");

    public static readonly TypeFailureDetails PermissionError = new("PermissionError");

    public static readonly TypeFailureDetails RevisionOutOfSync = new("RevisionOutOfSync");

    public static readonly TypeFailureDetails RevisionUnavailable = new("RevisionUnavailable");

    public static readonly TypeFailureDetails SystemUnavailable = new("SystemUnavailable");

    public TResult Match<TResult>(Func<TResult> onJobFailed,
        Func<TResult> onConfigurationError,
        Func<TResult> onPermissionError,
        Func<TResult> onRevisionOutOfSync,
        Func<TResult> onRevisionUnavailable,
        Func<TResult> onSystemUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == JobFailed => onJobFailed(),
            _ when this == ConfigurationError => onConfigurationError(),
            _ when this == PermissionError => onPermissionError(),
            _ when this == RevisionOutOfSync => onRevisionOutOfSync(),
            _ when this == RevisionUnavailable => onRevisionUnavailable(),
            _ when this == SystemUnavailable => onSystemUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onJobFailed,
        Action onConfigurationError,
        Action onPermissionError,
        Action onRevisionOutOfSync,
        Action onRevisionUnavailable,
        Action onSystemUnavailable,
        Action<string> otherwise)
    {
        if (this == JobFailed) onJobFailed();
        else if (this == ConfigurationError) onConfigurationError();
        else if (this == PermissionError) onPermissionError();
        else if (this == RevisionOutOfSync) onRevisionOutOfSync();
        else if (this == RevisionUnavailable) onRevisionUnavailable();
        else if (this == SystemUnavailable) onSystemUnavailable();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The status of the action, or for a completed action, the last status of the action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusActionExecution>))]
public sealed class StatusActionExecution : OpenStringEnum<StatusActionExecution>
{
    private StatusActionExecution(string value) : base(value)
    {
    }

    public static readonly StatusActionExecution InProgress = new("InProgress");

    public static readonly StatusActionExecution Abandoned = new("Abandoned");

    public static readonly StatusActionExecution Succeeded = new("Succeeded");

    public static readonly StatusActionExecution Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onAbandoned,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Abandoned => onAbandoned(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onAbandoned,
        Action onSucceeded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Abandoned) onAbandoned();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

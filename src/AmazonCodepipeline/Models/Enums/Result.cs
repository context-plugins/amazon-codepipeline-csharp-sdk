using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The action to be done when the condition is met. For example, rolling back an execution for a failure condition.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Result>))]
public sealed class Result : OpenStringEnum<Result>
{
    private Result(string value) : base(value)
    {
    }

    public static readonly Result Rollback = new("ROLLBACK");

    public static readonly Result Fail = new("FAIL");

    public static readonly Result Retry = new("RETRY");

    public static readonly Result Skip = new("SKIP");

    public TResult Match<TResult>(Func<TResult> onRollback,
        Func<TResult> onFail,
        Func<TResult> onRetry,
        Func<TResult> onSkip,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rollback => onRollback(),
            _ when this == Fail => onFail(),
            _ when this == Retry => onRetry(),
            _ when this == Skip => onSkip(),
            _ => otherwise(Value)
        };

    public void Match(Action onRollback, Action onFail, Action onRetry, Action onSkip, Action<string> otherwise)
    {
        if (this == Rollback) onRollback();
        else if (this == Fail) onFail();
        else if (this == Retry) onRetry();
        else if (this == Skip) onSkip();
        else otherwise(Value);
    }
}

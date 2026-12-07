using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The specified result for when the failure conditions are met, such as rolling back the stage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResultFailureConditions>))]
public sealed class ResultFailureConditions : OpenStringEnum<ResultFailureConditions>
{
    private ResultFailureConditions(string value) : base(value)
    {
    }

    public static readonly ResultFailureConditions Rollback = new("ROLLBACK");

    public static readonly ResultFailureConditions Fail = new("FAIL");

    public static readonly ResultFailureConditions Retry = new("RETRY");

    public static readonly ResultFailureConditions Skip = new("SKIP");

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

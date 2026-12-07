using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The status of the rule execution. Status categories are InProgress, Succeeded, and Failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRuleExecutionDetail>))]
public sealed class StatusRuleExecutionDetail : OpenStringEnum<StatusRuleExecutionDetail>
{
    private StatusRuleExecutionDetail(string value) : base(value)
    {
    }

    public static readonly StatusRuleExecutionDetail InProgress = new("InProgress");

    public static readonly StatusRuleExecutionDetail Abandoned = new("Abandoned");

    public static readonly StatusRuleExecutionDetail Succeeded = new("Succeeded");

    public static readonly StatusRuleExecutionDetail Failed = new("Failed");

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

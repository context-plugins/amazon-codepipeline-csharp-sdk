using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The scope of the retry attempt.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RetryModeRetryStageExecutionInput>))]
public sealed class RetryModeRetryStageExecutionInput : OpenStringEnum<RetryModeRetryStageExecutionInput>
{
    private RetryModeRetryStageExecutionInput(string value) : base(value)
    {
    }

    public static readonly RetryModeRetryStageExecutionInput FailedActions = new("FAILED_ACTIONS");

    public static readonly RetryModeRetryStageExecutionInput AllActions = new("ALL_ACTIONS");

    public TResult Match<TResult>(Func<TResult> onFailedActions,
        Func<TResult> onAllActions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FailedActions => onFailedActions(),
            _ when this == AllActions => onAllActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailedActions, Action onAllActions, Action<string> otherwise)
    {
        if (this == FailedActions) onFailedActions();
        else if (this == AllActions) onAllActions();
        else otherwise(Value);
    }
}

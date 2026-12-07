using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The method that you want to configure for automatic stage retry on stage failure. You can specify to retry only failed action in the stage or all actions in the stage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RetryMode>))]
public sealed class RetryMode : OpenStringEnum<RetryMode>
{
    private RetryMode(string value) : base(value)
    {
    }

    public static readonly RetryMode FailedActions = new("FAILED_ACTIONS");

    public static readonly RetryMode AllActions = new("ALL_ACTIONS");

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

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The status of a run of a condition for a stage.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStageConditionsExecution>))]
public sealed class StatusStageConditionsExecution : OpenStringEnum<StatusStageConditionsExecution>
{
    private StatusStageConditionsExecution(string value) : base(value)
    {
    }

    public static readonly StatusStageConditionsExecution InProgress = new("InProgress");

    public static readonly StatusStageConditionsExecution Failed = new("Failed");

    public static readonly StatusStageConditionsExecution Errored = new("Errored");

    public static readonly StatusStageConditionsExecution Succeeded = new("Succeeded");

    public static readonly StatusStageConditionsExecution Cancelled = new("Cancelled");

    public static readonly StatusStageConditionsExecution Abandoned = new("Abandoned");

    public static readonly StatusStageConditionsExecution Overridden = new("Overridden");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onErrored,
        Func<TResult> onSucceeded,
        Func<TResult> onCancelled,
        Func<TResult> onAbandoned,
        Func<TResult> onOverridden,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Errored => onErrored(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Abandoned => onAbandoned(),
            _ when this == Overridden => onOverridden(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onFailed,
        Action onErrored,
        Action onSucceeded,
        Action onCancelled,
        Action onAbandoned,
        Action onOverridden,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Errored) onErrored();
        else if (this == Succeeded) onSucceeded();
        else if (this == Cancelled) onCancelled();
        else if (this == Abandoned) onAbandoned();
        else if (this == Overridden) onOverridden();
        else otherwise(Value);
    }
}

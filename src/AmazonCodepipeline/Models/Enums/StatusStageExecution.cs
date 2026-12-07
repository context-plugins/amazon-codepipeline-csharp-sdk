using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The status of the stage, or for a completed stage, the last status of the stage. A status of cancelled means that the pipeline’s definition was updated before the stage execution could be completed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStageExecution>))]
public sealed class StatusStageExecution : OpenStringEnum<StatusStageExecution>
{
    private StatusStageExecution(string value) : base(value)
    {
    }

    public static readonly StatusStageExecution Cancelled = new("Cancelled");

    public static readonly StatusStageExecution InProgress = new("InProgress");

    public static readonly StatusStageExecution Failed = new("Failed");

    public static readonly StatusStageExecution Stopped = new("Stopped");

    public static readonly StatusStageExecution Stopping = new("Stopping");

    public static readonly StatusStageExecution Succeeded = new("Succeeded");

    public static readonly StatusStageExecution Skipped = new("Skipped");

    public TResult Match<TResult>(Func<TResult> onCancelled,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onStopped,
        Func<TResult> onStopping,
        Func<TResult> onSucceeded,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cancelled => onCancelled(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Stopped => onStopped(),
            _ when this == Stopping => onStopping(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onCancelled,
        Action onInProgress,
        Action onFailed,
        Action onStopped,
        Action onStopping,
        Action onSucceeded,
        Action onSkipped,
        Action<string> otherwise)
    {
        if (this == Cancelled) onCancelled();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Stopped) onStopped();
        else if (this == Stopping) onStopping();
        else if (this == Succeeded) onSucceeded();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}

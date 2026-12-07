using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The status of the pipeline execution. Cancelled: The pipeline’s definition was updated before the pipeline execution could be completed. InProgress: The pipeline execution is currently running. Stopped: The pipeline execution was manually stopped. For more information, see Stopped Executions. Stopping: The pipeline execution received a request to be manually stopped. Depending on the selected stop mode, the execution is either completing or abandoning in-progress actions. For more information, see Stopped Executions. Succeeded: The pipeline execution was completed successfully. Superseded: Whi
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusPipelineExecution>))]
public sealed class StatusPipelineExecution : OpenStringEnum<StatusPipelineExecution>
{
    private StatusPipelineExecution(string value) : base(value)
    {
    }

    public static readonly StatusPipelineExecution Cancelled = new("Cancelled");

    public static readonly StatusPipelineExecution InProgress = new("InProgress");

    public static readonly StatusPipelineExecution Stopped = new("Stopped");

    public static readonly StatusPipelineExecution Stopping = new("Stopping");

    public static readonly StatusPipelineExecution Succeeded = new("Succeeded");

    public static readonly StatusPipelineExecution Superseded = new("Superseded");

    public static readonly StatusPipelineExecution Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onCancelled,
        Func<TResult> onInProgress,
        Func<TResult> onStopped,
        Func<TResult> onStopping,
        Func<TResult> onSucceeded,
        Func<TResult> onSuperseded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cancelled => onCancelled(),
            _ when this == InProgress => onInProgress(),
            _ when this == Stopped => onStopped(),
            _ when this == Stopping => onStopping(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Superseded => onSuperseded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCancelled,
        Action onInProgress,
        Action onStopped,
        Action onStopping,
        Action onSucceeded,
        Action onSuperseded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Cancelled) onCancelled();
        else if (this == InProgress) onInProgress();
        else if (this == Stopped) onStopped();
        else if (this == Stopping) onStopping();
        else if (this == Succeeded) onSucceeded();
        else if (this == Superseded) onSuperseded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// Whether the job worker has received the specified job.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Created = new("Created");

    public static readonly Status Queued = new("Queued");

    public static readonly Status Dispatched = new("Dispatched");

    public static readonly Status InProgress = new("InProgress");

    public static readonly Status TimedOut = new("TimedOut");

    public static readonly Status Succeeded = new("Succeeded");

    public static readonly Status Failed = new("Failed");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onQueued,
        Func<TResult> onDispatched,
        Func<TResult> onInProgress,
        Func<TResult> onTimedOut,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == Queued => onQueued(),
            _ when this == Dispatched => onDispatched(),
            _ when this == InProgress => onInProgress(),
            _ when this == TimedOut => onTimedOut(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onQueued,
        Action onDispatched,
        Action onInProgress,
        Action onTimedOut,
        Action onSucceeded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == Queued) onQueued();
        else if (this == Dispatched) onDispatched();
        else if (this == InProgress) onInProgress();
        else if (this == TimedOut) onTimedOut();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}

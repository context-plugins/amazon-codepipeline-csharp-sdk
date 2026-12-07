using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The status information for the third party job, if any.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAcknowledgeThirdPartyJobOutput>))]
public sealed class StatusAcknowledgeThirdPartyJobOutput : OpenStringEnum<StatusAcknowledgeThirdPartyJobOutput>
{
    private StatusAcknowledgeThirdPartyJobOutput(string value) : base(value)
    {
    }

    public static readonly StatusAcknowledgeThirdPartyJobOutput Created = new("Created");

    public static readonly StatusAcknowledgeThirdPartyJobOutput Queued = new("Queued");

    public static readonly StatusAcknowledgeThirdPartyJobOutput Dispatched = new("Dispatched");

    public static readonly StatusAcknowledgeThirdPartyJobOutput InProgress = new("InProgress");

    public static readonly StatusAcknowledgeThirdPartyJobOutput TimedOut = new("TimedOut");

    public static readonly StatusAcknowledgeThirdPartyJobOutput Succeeded = new("Succeeded");

    public static readonly StatusAcknowledgeThirdPartyJobOutput Failed = new("Failed");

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

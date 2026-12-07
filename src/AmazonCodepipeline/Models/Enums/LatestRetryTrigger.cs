using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The latest trigger for a specific stage where manual or automatic retries have been made upon stage failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LatestRetryTrigger>))]
public sealed class LatestRetryTrigger : OpenStringEnum<LatestRetryTrigger>
{
    private LatestRetryTrigger(string value) : base(value)
    {
    }

    public static readonly LatestRetryTrigger AutomatedStageRetry = new("AutomatedStageRetry");

    public static readonly LatestRetryTrigger ManualStageRetry = new("ManualStageRetry");

    public TResult Match<TResult>(Func<TResult> onAutomatedStageRetry,
        Func<TResult> onManualStageRetry,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AutomatedStageRetry => onAutomatedStageRetry(),
            _ when this == ManualStageRetry => onManualStageRetry(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatedStageRetry, Action onManualStageRetry, Action<string> otherwise)
    {
        if (this == AutomatedStageRetry) onAutomatedStageRetry();
        else if (this == ManualStageRetry) onManualStageRetry();
        else otherwise(Value);
    }
}

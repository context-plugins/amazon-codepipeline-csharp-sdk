using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The type of change-detection method, command, or user interaction that started a pipeline execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TriggerType>))]
public sealed class TriggerType : OpenStringEnum<TriggerType>
{
    private TriggerType(string value) : base(value)
    {
    }

    public static readonly TriggerType CreatePipeline = new("CreatePipeline");

    public static readonly TriggerType StartPipelineExecution = new("StartPipelineExecution");

    public static readonly TriggerType PollForSourceChanges = new("PollForSourceChanges");

    public static readonly TriggerType Webhook = new("Webhook");

    public static readonly TriggerType CloudWatchEvent = new("CloudWatchEvent");

    public static readonly TriggerType PutActionRevision = new("PutActionRevision");

    public static readonly TriggerType WebhookV2 = new("WebhookV2");

    public static readonly TriggerType ManualRollback = new("ManualRollback");

    public static readonly TriggerType AutomatedRollback = new("AutomatedRollback");

    public TResult Match<TResult>(Func<TResult> onCreatePipeline,
        Func<TResult> onStartPipelineExecution,
        Func<TResult> onPollForSourceChanges,
        Func<TResult> onWebhook,
        Func<TResult> onCloudWatchEvent,
        Func<TResult> onPutActionRevision,
        Func<TResult> onWebhookV2,
        Func<TResult> onManualRollback,
        Func<TResult> onAutomatedRollback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatePipeline => onCreatePipeline(),
            _ when this == StartPipelineExecution => onStartPipelineExecution(),
            _ when this == PollForSourceChanges => onPollForSourceChanges(),
            _ when this == Webhook => onWebhook(),
            _ when this == CloudWatchEvent => onCloudWatchEvent(),
            _ when this == PutActionRevision => onPutActionRevision(),
            _ when this == WebhookV2 => onWebhookV2(),
            _ when this == ManualRollback => onManualRollback(),
            _ when this == AutomatedRollback => onAutomatedRollback(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatePipeline,
        Action onStartPipelineExecution,
        Action onPollForSourceChanges,
        Action onWebhook,
        Action onCloudWatchEvent,
        Action onPutActionRevision,
        Action onWebhookV2,
        Action onManualRollback,
        Action onAutomatedRollback,
        Action<string> otherwise)
    {
        if (this == CreatePipeline) onCreatePipeline();
        else if (this == StartPipelineExecution) onStartPipelineExecution();
        else if (this == PollForSourceChanges) onPollForSourceChanges();
        else if (this == Webhook) onWebhook();
        else if (this == CloudWatchEvent) onCloudWatchEvent();
        else if (this == PutActionRevision) onPutActionRevision();
        else if (this == WebhookV2) onWebhookV2();
        else if (this == ManualRollback) onManualRollback();
        else if (this == AutomatedRollback) onAutomatedRollback();
        else otherwise(Value);
    }
}

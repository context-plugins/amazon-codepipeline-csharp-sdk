using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteWebhook>))]
public sealed class XAmzTargetDeleteWebhook : OpenStringEnum<XAmzTargetDeleteWebhook>
{
    private XAmzTargetDeleteWebhook(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteWebhook CodePipeline20150709DeleteWebhook = new(
        "CodePipeline_20150709.DeleteWebhook");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709DeleteWebhook, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709DeleteWebhook => onCodePipeline20150709DeleteWebhook(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709DeleteWebhook, Action<string> otherwise)
    {
        if (this == CodePipeline20150709DeleteWebhook) onCodePipeline20150709DeleteWebhook();
        else otherwise(Value);
    }
}

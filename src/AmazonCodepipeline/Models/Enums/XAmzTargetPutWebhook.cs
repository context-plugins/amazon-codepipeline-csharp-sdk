using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutWebhook>))]
public sealed class XAmzTargetPutWebhook : OpenStringEnum<XAmzTargetPutWebhook>
{
    private XAmzTargetPutWebhook(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutWebhook CodePipeline20150709PutWebhook = new(
        "CodePipeline_20150709.PutWebhook");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PutWebhook, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709PutWebhook => onCodePipeline20150709PutWebhook(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PutWebhook, Action<string> otherwise)
    {
        if (this == CodePipeline20150709PutWebhook) onCodePipeline20150709PutWebhook();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListWebhooks>))]
public sealed class XAmzTargetListWebhooks : OpenStringEnum<XAmzTargetListWebhooks>
{
    private XAmzTargetListWebhooks(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListWebhooks CodePipeline20150709ListWebhooks = new(
        "CodePipeline_20150709.ListWebhooks");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListWebhooks, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709ListWebhooks => onCodePipeline20150709ListWebhooks(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListWebhooks, Action<string> otherwise)
    {
        if (this == CodePipeline20150709ListWebhooks) onCodePipeline20150709ListWebhooks();
        else otherwise(Value);
    }
}

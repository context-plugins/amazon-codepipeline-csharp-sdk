using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeregisterWebhookWithThirdParty>))]
public sealed class XAmzTargetDeregisterWebhookWithThirdParty : OpenStringEnum<XAmzTargetDeregisterWebhookWithThirdParty>
{
    private XAmzTargetDeregisterWebhookWithThirdParty(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeregisterWebhookWithThirdParty CodePipeline20150709DeregisterWebhookWithThirdParty = new(
        "CodePipeline_20150709.DeregisterWebhookWithThirdParty");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709DeregisterWebhookWithThirdParty,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodePipeline20150709DeregisterWebhookWithThirdParty => onCodePipeline20150709DeregisterWebhookWithThirdParty(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709DeregisterWebhookWithThirdParty, Action<string> otherwise)
    {
        if (this ==
            CodePipeline20150709DeregisterWebhookWithThirdParty) onCodePipeline20150709DeregisterWebhookWithThirdParty();
        else otherwise(Value);
    }
}

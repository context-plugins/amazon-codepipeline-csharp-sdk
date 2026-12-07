using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRegisterWebhookWithThirdParty>))]
public sealed class XAmzTargetRegisterWebhookWithThirdParty : OpenStringEnum<XAmzTargetRegisterWebhookWithThirdParty>
{
    private XAmzTargetRegisterWebhookWithThirdParty(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRegisterWebhookWithThirdParty CodePipeline20150709RegisterWebhookWithThirdParty = new(
        "CodePipeline_20150709.RegisterWebhookWithThirdParty");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709RegisterWebhookWithThirdParty,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodePipeline20150709RegisterWebhookWithThirdParty => onCodePipeline20150709RegisterWebhookWithThirdParty(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709RegisterWebhookWithThirdParty, Action<string> otherwise)
    {
        if (this ==
            CodePipeline20150709RegisterWebhookWithThirdParty) onCodePipeline20150709RegisterWebhookWithThirdParty();
        else otherwise(Value);
    }
}

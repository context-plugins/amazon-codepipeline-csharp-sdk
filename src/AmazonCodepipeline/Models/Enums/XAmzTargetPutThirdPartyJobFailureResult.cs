using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutThirdPartyJobFailureResult>))]
public sealed class XAmzTargetPutThirdPartyJobFailureResult : OpenStringEnum<XAmzTargetPutThirdPartyJobFailureResult>
{
    private XAmzTargetPutThirdPartyJobFailureResult(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutThirdPartyJobFailureResult CodePipeline20150709PutThirdPartyJobFailureResult = new(
        "CodePipeline_20150709.PutThirdPartyJobFailureResult");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PutThirdPartyJobFailureResult,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodePipeline20150709PutThirdPartyJobFailureResult => onCodePipeline20150709PutThirdPartyJobFailureResult(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PutThirdPartyJobFailureResult, Action<string> otherwise)
    {
        if (this ==
            CodePipeline20150709PutThirdPartyJobFailureResult) onCodePipeline20150709PutThirdPartyJobFailureResult();
        else otherwise(Value);
    }
}

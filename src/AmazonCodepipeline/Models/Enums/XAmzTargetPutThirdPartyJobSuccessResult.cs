using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutThirdPartyJobSuccessResult>))]
public sealed class XAmzTargetPutThirdPartyJobSuccessResult : OpenStringEnum<XAmzTargetPutThirdPartyJobSuccessResult>
{
    private XAmzTargetPutThirdPartyJobSuccessResult(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutThirdPartyJobSuccessResult CodePipeline20150709PutThirdPartyJobSuccessResult = new(
        "CodePipeline_20150709.PutThirdPartyJobSuccessResult");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PutThirdPartyJobSuccessResult,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodePipeline20150709PutThirdPartyJobSuccessResult => onCodePipeline20150709PutThirdPartyJobSuccessResult(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PutThirdPartyJobSuccessResult, Action<string> otherwise)
    {
        if (this ==
            CodePipeline20150709PutThirdPartyJobSuccessResult) onCodePipeline20150709PutThirdPartyJobSuccessResult();
        else otherwise(Value);
    }
}

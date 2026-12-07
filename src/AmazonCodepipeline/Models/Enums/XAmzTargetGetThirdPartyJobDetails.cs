using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetThirdPartyJobDetails>))]
public sealed class XAmzTargetGetThirdPartyJobDetails : OpenStringEnum<XAmzTargetGetThirdPartyJobDetails>
{
    private XAmzTargetGetThirdPartyJobDetails(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetThirdPartyJobDetails CodePipeline20150709GetThirdPartyJobDetails = new(
        "CodePipeline_20150709.GetThirdPartyJobDetails");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709GetThirdPartyJobDetails,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodePipeline20150709GetThirdPartyJobDetails => onCodePipeline20150709GetThirdPartyJobDetails(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709GetThirdPartyJobDetails, Action<string> otherwise)
    {
        if (this == CodePipeline20150709GetThirdPartyJobDetails) onCodePipeline20150709GetThirdPartyJobDetails();
        else otherwise(Value);
    }
}

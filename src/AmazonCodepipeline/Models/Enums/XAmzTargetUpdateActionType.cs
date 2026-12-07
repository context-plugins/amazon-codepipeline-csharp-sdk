using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateActionType>))]
public sealed class XAmzTargetUpdateActionType : OpenStringEnum<XAmzTargetUpdateActionType>
{
    private XAmzTargetUpdateActionType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateActionType CodePipeline20150709UpdateActionType = new(
        "CodePipeline_20150709.UpdateActionType");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709UpdateActionType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709UpdateActionType => onCodePipeline20150709UpdateActionType(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709UpdateActionType, Action<string> otherwise)
    {
        if (this == CodePipeline20150709UpdateActionType) onCodePipeline20150709UpdateActionType();
        else otherwise(Value);
    }
}

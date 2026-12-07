using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetActionType>))]
public sealed class XAmzTargetGetActionType : OpenStringEnum<XAmzTargetGetActionType>
{
    private XAmzTargetGetActionType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetActionType CodePipeline20150709GetActionType = new(
        "CodePipeline_20150709.GetActionType");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709GetActionType, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709GetActionType => onCodePipeline20150709GetActionType(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709GetActionType, Action<string> otherwise)
    {
        if (this == CodePipeline20150709GetActionType) onCodePipeline20150709GetActionType();
        else otherwise(Value);
    }
}

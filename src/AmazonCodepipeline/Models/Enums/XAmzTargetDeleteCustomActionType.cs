using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteCustomActionType>))]
public sealed class XAmzTargetDeleteCustomActionType : OpenStringEnum<XAmzTargetDeleteCustomActionType>
{
    private XAmzTargetDeleteCustomActionType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteCustomActionType CodePipeline20150709DeleteCustomActionType = new(
        "CodePipeline_20150709.DeleteCustomActionType");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709DeleteCustomActionType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709DeleteCustomActionType => onCodePipeline20150709DeleteCustomActionType(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709DeleteCustomActionType, Action<string> otherwise)
    {
        if (this == CodePipeline20150709DeleteCustomActionType) onCodePipeline20150709DeleteCustomActionType();
        else otherwise(Value);
    }
}

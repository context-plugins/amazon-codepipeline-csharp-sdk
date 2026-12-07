using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateCustomActionType>))]
public sealed class XAmzTargetCreateCustomActionType : OpenStringEnum<XAmzTargetCreateCustomActionType>
{
    private XAmzTargetCreateCustomActionType(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateCustomActionType CodePipeline20150709CreateCustomActionType = new(
        "CodePipeline_20150709.CreateCustomActionType");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709CreateCustomActionType,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709CreateCustomActionType => onCodePipeline20150709CreateCustomActionType(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709CreateCustomActionType, Action<string> otherwise)
    {
        if (this == CodePipeline20150709CreateCustomActionType) onCodePipeline20150709CreateCustomActionType();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPipeline>))]
public sealed class XAmzTargetGetPipeline : OpenStringEnum<XAmzTargetGetPipeline>
{
    private XAmzTargetGetPipeline(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPipeline CodePipeline20150709GetPipeline = new(
        "CodePipeline_20150709.GetPipeline");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709GetPipeline, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709GetPipeline => onCodePipeline20150709GetPipeline(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709GetPipeline, Action<string> otherwise)
    {
        if (this == CodePipeline20150709GetPipeline) onCodePipeline20150709GetPipeline();
        else otherwise(Value);
    }
}

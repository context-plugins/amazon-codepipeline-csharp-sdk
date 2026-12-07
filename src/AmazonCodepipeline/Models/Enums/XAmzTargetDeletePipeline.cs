using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeletePipeline>))]
public sealed class XAmzTargetDeletePipeline : OpenStringEnum<XAmzTargetDeletePipeline>
{
    private XAmzTargetDeletePipeline(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeletePipeline CodePipeline20150709DeletePipeline = new(
        "CodePipeline_20150709.DeletePipeline");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709DeletePipeline,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709DeletePipeline => onCodePipeline20150709DeletePipeline(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709DeletePipeline, Action<string> otherwise)
    {
        if (this == CodePipeline20150709DeletePipeline) onCodePipeline20150709DeletePipeline();
        else otherwise(Value);
    }
}

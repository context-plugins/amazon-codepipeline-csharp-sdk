using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreatePipeline>))]
public sealed class XAmzTargetCreatePipeline : OpenStringEnum<XAmzTargetCreatePipeline>
{
    private XAmzTargetCreatePipeline(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreatePipeline CodePipeline20150709CreatePipeline = new(
        "CodePipeline_20150709.CreatePipeline");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709CreatePipeline,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709CreatePipeline => onCodePipeline20150709CreatePipeline(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709CreatePipeline, Action<string> otherwise)
    {
        if (this == CodePipeline20150709CreatePipeline) onCodePipeline20150709CreatePipeline();
        else otherwise(Value);
    }
}

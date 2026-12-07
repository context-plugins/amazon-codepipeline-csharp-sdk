using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdatePipeline>))]
public sealed class XAmzTargetUpdatePipeline : OpenStringEnum<XAmzTargetUpdatePipeline>
{
    private XAmzTargetUpdatePipeline(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdatePipeline CodePipeline20150709UpdatePipeline = new(
        "CodePipeline_20150709.UpdatePipeline");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709UpdatePipeline,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709UpdatePipeline => onCodePipeline20150709UpdatePipeline(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709UpdatePipeline, Action<string> otherwise)
    {
        if (this == CodePipeline20150709UpdatePipeline) onCodePipeline20150709UpdatePipeline();
        else otherwise(Value);
    }
}

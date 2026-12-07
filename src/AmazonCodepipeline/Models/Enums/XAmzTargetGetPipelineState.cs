using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPipelineState>))]
public sealed class XAmzTargetGetPipelineState : OpenStringEnum<XAmzTargetGetPipelineState>
{
    private XAmzTargetGetPipelineState(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPipelineState CodePipeline20150709GetPipelineState = new(
        "CodePipeline_20150709.GetPipelineState");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709GetPipelineState,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709GetPipelineState => onCodePipeline20150709GetPipelineState(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709GetPipelineState, Action<string> otherwise)
    {
        if (this == CodePipeline20150709GetPipelineState) onCodePipeline20150709GetPipelineState();
        else otherwise(Value);
    }
}
